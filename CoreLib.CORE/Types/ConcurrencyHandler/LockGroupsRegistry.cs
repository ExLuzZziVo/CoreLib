#region

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

#endregion

namespace CoreLib.CORE.Types.ConcurrencyHandler
{
    /// <summary>
    /// A thread-safe registry of asynchronous Reader-Writer lock groups
    /// </summary>
    /// <remarks>
    /// For each group, two independent internal keys <see cref="GroupSemaphoreKey"/> are used:
    /// <list type="bullet">
    ///   <item>
    ///     <description>
    ///       The Turnstile key (<see cref="GroupSemaphoreKey.Turnstile"/>) — held by Writers (DependsOnGroup),
    ///       blocking the entry of new Readers (AddToGroup) and preventing Writer starvation
    ///     </description>
    ///   </item>
    ///   <item>
    ///     <description>
    ///       The Exclusive key (<see cref="GroupSemaphoreKey.Exclusive"/>) — is held either by a group of active Readers
    ///       (acquired by the first to enter and released by the last to leave) or by a single active Writer
    ///     </description>
    ///   </item>
    /// </list>
    /// Unused groups are automatically removed from the dictionary
    /// </remarks>
    internal static class LockGroupsRegistry
    {
        private static readonly Dictionary<string, GroupState> Groups = new(StringComparer.Ordinal);
        private static readonly object SyncLock = new();

        /// <summary>
        /// Checks if the group is busy, for the purpose of immediate entry in the specified mode
        /// </summary>
        /// <param name="groupName">Group name</param>
        /// <param name="isExclusive">
        ///     <list type="bullet">
        ///         <item>True for exclusive entry (Writer - DependsOnGroup)</item>
        ///         <item>False for shared entry (Reader - AddToGroup)</item>
        ///     </list>
        /// </param>
        /// <returns>True if the immediate entry in the specified mode is impossible</returns>
        internal static bool IsBusy(string groupName, bool isExclusive)
        {
            lock (SyncLock)
            {
                if (!Groups.TryGetValue(groupName, out var state))
                {
                    return false;
                }

                return isExclusive
                    ? state.Writers > 0 || state.Readers > 0
                    : state.Writers > 0;
            }
        }

        /// <summary>
        /// Asynchronously acquires a group lock in the specified mode
        /// </summary>
        /// <param name="groupName">Group name</param>
        /// <param name="isExclusive">
        ///     <list type="bullet">
        ///         <item>True for exclusive entry (Writer - DependsOnGroup)</item>
        ///         <item>False for shared entry (Reader - AddToGroup)</item>
        ///     </list>
        /// </param>
        /// <param name="timeout">Wait timeout in milliseconds</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>An <see cref="IDisposable"/> handle that releases a group lock when <see cref="IDisposable.Dispose"/> is called</returns>
        /// <exception cref="TimeoutException">Failed to capture the group within the provided <paramref name="timeout"/></exception>
        /// <exception cref="OperationCanceledException">The token has had cancellation requested</exception>
        internal static Task<IDisposable> AcquireAsync(
            string groupName,
            bool isExclusive,
            int timeout,
            CancellationToken cancellationToken)
        {
            return isExclusive
                ? AcquireExclusiveAsync(groupName, timeout, cancellationToken)
                : AcquireSharedAsync(groupName, timeout, cancellationToken);
        }

        private static async Task<IDisposable> AcquireSharedAsync(
            string groupName,
            int timeout,
            CancellationToken cancellationToken)
        {
            var startTimestamp = timeout > 0 ? Stopwatch.GetTimestamp() : 0;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                int remainingTimeout;

                lock (SyncLock)
                {
                    var state = GetOrCreateState(groupName);

                    // Fast track
                    if (state.Writers == 0)
                    {
                        if (state.Readers == 0)
                        {
                            // Invariant: Writers == 0 and Readers == 0 guarantees that the exclusive lock is free,
                            // since a writer releases it BEFORE decrementing the Writers counter
                            state.ReadersExclusiveHandle =
                                ConcurrentSemaphore.Wait(GroupSemaphoreKey.Exclusive(groupName));
                        }

                        state.Readers++;

                        return new SharedGroupHandle(groupName);
                    }

                    remainingTimeout = GetRemainingTimeout(startTimestamp, timeout);

                    if (remainingTimeout == 0)
                    {
                        CleanupIfUnused(groupName, state);

                        throw new TimeoutException($"The lock group '{groupName}' is busy.");
                    }
                }

                // There is an active or waiting Writer — we wait for the turnstile to open,
                // then immediately release it and repeat the entry process
                using (await ConcurrentSemaphore
                           .WaitAsync(GroupSemaphoreKey.Turnstile(groupName), remainingTimeout, cancellationToken)
                           .ConfigureAwait(false)) { }
            }
        }

        private static async Task<IDisposable> AcquireExclusiveAsync(
            string groupName,
            int timeout,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var startTimestamp = timeout > 0 ? Stopwatch.GetTimestamp() : 0;

            lock (SyncLock)
            {
                var state = GetOrCreateState(groupName);

                if (timeout == 0 && (state.Writers > 0 || state.Readers > 0))
                {
                    CleanupIfUnused(groupName, state);

                    throw new TimeoutException($"The lock group '{groupName}' is busy.");
                }

                // Increment the Writer counter while waiting for the turnstile,
                // to immediately block the fast track for new Readers
                state.Writers++;
            }

            IDisposable turnstileHandle = null;

            try
            {
                // Taking our place at the turnstile — new Readers and fellow Writers join the queue
                turnstileHandle = await ConcurrentSemaphore
                    .WaitAsync(GroupSemaphoreKey.Turnstile(groupName), timeout, cancellationToken)
                    .ConfigureAwait(false);

                // Waiting for all currently active Readers to finish
                var remainingTimeout = GetRemainingTimeout(startTimestamp, timeout);

                var exclusiveHandle = await ConcurrentSemaphore
                    .WaitAsync(GroupSemaphoreKey.Exclusive(groupName), remainingTimeout, cancellationToken)
                    .ConfigureAwait(false);

                return new ExclusiveGroupHandle(groupName, exclusiveHandle, turnstileHandle);
            }
            catch
            {
                DecrementWriters(groupName);
                turnstileHandle?.Dispose();

                throw;
            }
        }

        /// <summary>
        /// Releases a shared group lock
        /// </summary>
        /// <remarks>
        /// The last Reader to exit retrieves the exclusive key
        /// </remarks>
        private static void ExitShared(string groupName)
        {
            lock (SyncLock)
            {
                if (!Groups.TryGetValue(groupName, out var state))
                {
                    return;
                }

                state.Readers--;

                if (state.Readers == 0)
                {
                    state.ReadersExclusiveHandle?.Dispose();
                    state.ReadersExclusiveHandle = null;
                }

                CleanupIfUnused(groupName, state);
            }
        }

        /// <summary>
        /// Decrements the counter of active/waiting Writers and removes the group entry if it is no longer in use
        /// </summary>
        private static void DecrementWriters(string groupName)
        {
            lock (SyncLock)
            {
                if (!Groups.TryGetValue(groupName, out var state))
                {
                    return;
                }

                state.Writers--;

                CleanupIfUnused(groupName, state);
            }
        }

        private static GroupState GetOrCreateState(string groupName)
        {
            if (!Groups.TryGetValue(groupName, out var state))
            {
                state = new GroupState();

                Groups[groupName] = state;
            }

            return state;
        }

        private static void CleanupIfUnused(string groupName, GroupState state)
        {
            if (state.Readers == 0 && state.Writers == 0)
            {
                Groups.Remove(groupName);
            }
        }

        /// <summary>
        /// Calculates the remaining timeout in milliseconds relative to a <see cref="Stopwatch.GetTimestamp"/>.
        /// </summary>
        private static int GetRemainingTimeout(long startTimestamp, int timeout)
        {
            if (timeout == Timeout.Infinite)
            {
                return Timeout.Infinite;
            }

            if (timeout == 0)
            {
                return 0;
            }

            var elapsed = ((Stopwatch.GetTimestamp() - startTimestamp) * 1000L + Stopwatch.Frequency - 1) / Stopwatch.Frequency;
            var remaining = timeout - elapsed;

            return remaining > 0 ? (int)remaining : 0;
        }

        /// <summary>
        /// Current group state
        /// </summary>
        /// <remarks>
        /// Access strictly within a <see cref="SyncLock"/>
        /// </remarks>
        private sealed class GroupState
        {
            /// <summary>
            /// Number of active Readers (AddToGroup)
            /// </summary>
            public int Readers;

            /// <summary>
            /// An exclusive key handle owned by the Readers group as long as <see cref="Readers"/> is greater than 0
            /// </summary>
            public IDisposable ReadersExclusiveHandle;

            /// <summary>
            /// Number of active and pending Writers (DependsOnGroup)
            /// </summary>
            public int Writers;
        }

        /// <summary>
        /// Idempotent descriptor for a Shared group lock
        /// </summary>
        private sealed class SharedGroupHandle: IDisposable
        {
            private readonly string _groupName;
            private int _disposed;

            public SharedGroupHandle(string groupName)
            {
                _groupName = groupName;
            }

            public void Dispose()
            {
                if (Interlocked.Exchange(ref _disposed, 1) == 0)
                {
                    ExitShared(_groupName);
                }
            }
        }

        /// <summary>
        /// Idempotent descriptor for a Exclusive group lock
        /// </summary>
        private sealed class ExclusiveGroupHandle: IDisposable
        {
            private readonly IDisposable _exclusiveHandle;
            private readonly string _groupName;
            private readonly IDisposable _turnstileHandle;
            private int _disposed;

            public ExclusiveGroupHandle(
                string groupName,
                IDisposable exclusiveHandle,
                IDisposable turnstileHandle)
            {
                _groupName = groupName;
                _exclusiveHandle = exclusiveHandle;
                _turnstileHandle = turnstileHandle;
            }

            public void Dispose()
            {
                if (Interlocked.Exchange(ref _disposed, 1) != 0)
                {
                    return;
                }

                // A strict release order preserves the invariant of a fast path for Readers
                try
                {
                    // Releasing the Exclusive key
                    _exclusiveHandle.Dispose();

                    // Decrement the Writers counter,
                    // only after the Exclusive key has been released
                    DecrementWriters(_groupName);
                }
                finally
                {
                    // Open the turnstile for the Writers or Readers who are waiting
                    _turnstileHandle.Dispose();
                }
            }
        }

        /// <summary>
        /// Internal composite group key
        /// </summary>
        /// <remarks>
        /// Defined as a separate type to ensure it never conflicts with user-provided string keys in <see cref="ConcurrentSemaphore"/>
        /// </remarks>
        private readonly struct GroupSemaphoreKey: IEquatable<GroupSemaphoreKey>
        {
            private readonly string _groupName;
            private readonly bool _isTurnstile;

            private GroupSemaphoreKey(string groupName, bool isTurnstile)
            {
                _groupName = groupName;
                _isTurnstile = isTurnstile;
            }

            public static GroupSemaphoreKey Turnstile(string groupName)
            {
                return new GroupSemaphoreKey(groupName, true);
            }

            public static GroupSemaphoreKey Exclusive(string groupName)
            {
                return new GroupSemaphoreKey(groupName, false);
            }

            public bool Equals(GroupSemaphoreKey other)
            {
                return _isTurnstile == other._isTurnstile &&
                       string.Equals(_groupName, other._groupName, StringComparison.Ordinal);
            }

            public override bool Equals(object obj)
            {
                return obj is GroupSemaphoreKey other && Equals(other);
            }

            public override int GetHashCode()
            {
                return (StringComparer.Ordinal.GetHashCode(_groupName), _isTurnstile).GetHashCode();
            }
        }
    }
}
