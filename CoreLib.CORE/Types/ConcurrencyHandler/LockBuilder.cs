#region

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CoreLib.CORE.Helpers.ObjectHelpers;
using CoreLib.CORE.Helpers.StringHelpers;
using CoreLib.CORE.Resources;

#endregion

namespace CoreLib.CORE.Types.ConcurrencyHandler
{
    /// <summary>
    /// A builder of composite asynchronous locks that guarantees no overlap in the execution of dependent operations
    /// </summary>
    /// <remarks>
    /// All specified keys and groups are acquired and held until <see cref="Dispose"/> is called.
    /// By default, to prevent deadlocks, resources are acquired in a single global order:
    /// first all keys (<see cref="StringComparer.Ordinal"/>), then all groups (<see cref="StringComparer.Ordinal"/>).
    /// To acquire resources strictly in the order of the calls, use <see cref="PreserveOrder"/>.
    /// Resources are always released in the reverse order (LIFO)
    /// </remarks>
    public class LockBuilder: IDisposable
    {
        private readonly ConcurrentStack<IDisposable> _acquiredLocks = new();
        private readonly List<LockStep> _steps = new(1);

        private readonly string _targetKey;
        private readonly int _timeout;

        private readonly object _cancellationSyncLock = new();
        private CancellationTokenSource _acquireCancellationTokenSource;

        private bool _preserveOrder;
        private int _state = (int)LockState.Created;

        private LockBuilder(string targetKey, TimeSpan? timeout)
        {
            _targetKey = targetKey;
            _timeout = GetTimeoutInMilliseconds(timeout);

            _steps.Add(new LockStep(LockStepType.Key, _targetKey, _timeout));
        }

        private LockState CurrentState => (LockState)Volatile.Read(ref _state);

        /// <summary>
        /// Creates an instance of <see cref="LockBuilder"/> for the specified key
        /// </summary>
        /// <param name="key">Target operation key</param>
        /// <param name="timeout">Maximum time to wait for the target key to become available</param>
        /// <returns>A new instance of <see cref="LockBuilder"/> for further configuration and use</returns>
        /// <exception cref="ArgumentNullException"><paramref name="key"/> is null or empty or whitespace</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="timeout"/> is less than <see cref="TimeSpan.Zero"/> (but may be equal to <see cref="Timeout.InfiniteTimeSpan"/>) or greater than <see cref="int.MaxValue"/> milliseconds
        /// </exception>
        public static LockBuilder For(string key, TimeSpan? timeout = null)
        {
            if (key.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(key));
            }

            return new LockBuilder(key, timeout);
        }

        /// <summary>
        /// Includes the current operation in the specified group (Readers (Shared) group)
        /// </summary>
        /// <param name="groupName">Group name. Null or empty or whitespace values are ignored</param>
        /// <param name="timeout">
        /// Wait time for entering a group, if the group is locked by an Exclusive operation.
        /// If not specified, the timeout from <see cref="For"/> is used
        /// </param>
        /// <returns>The current instance of <see cref="LockBuilder"/></returns>
        /// <exception cref="InvalidOperationException">
        /// The <see cref="LockBuilder"/> has already been started/released, or the group is already specified
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="timeout"/> is less than <see cref="TimeSpan.Zero"/> (but may be equal to <see cref="Timeout.InfiniteTimeSpan"/>) or greater than <see cref="int.MaxValue"/> milliseconds
        /// </exception>
        /// <remarks>
        /// Multiple operations with different keys within the same group can be executed in parallel;
        /// however, any operation with <see cref="DependsOnGroup"/> for that group will wait for these operations to complete
        /// and will not allow any new participants to join until it has finished
        /// </remarks>
        public LockBuilder AddToGroup(string groupName, TimeSpan? timeout = null)
        {
            ThrowIfNotConfigurable();

            if (groupName.IsNullOrEmptyOrWhiteSpace())
            {
                return this;
            }

            var timeoutInMilliseconds = timeout != null ? GetTimeoutInMilliseconds(timeout) : _timeout;

            for (var i = 0; i < _steps.Count; i++)
            {
                var step = _steps[i];

                if (step.Type == LockStepType.GroupExclusive &&
                    string.Equals(step.Name, groupName, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        $"The key '{_targetKey}' cannot be added to group '{groupName}', because it already depends on this group.");
                }

                if (step.Type == LockStepType.GroupShared &&
                    string.Equals(step.Name, groupName, StringComparison.Ordinal))
                {
                    _steps[i] = new LockStep(LockStepType.GroupShared, groupName, timeoutInMilliseconds);

                    return this;
                }
            }

            _steps.Add(new LockStep(LockStepType.GroupShared, groupName, timeoutInMilliseconds));

            return this;
        }

        /// <summary>
        /// Adds a dependency on another key
        /// </summary>
        /// <param name="key">Dependent operation key. Matches with the target key, null or empty or whitespace values are ignored</param>
        /// <param name="timeout">Maximum time to wait for the dependent key to become available</param>
        /// <returns>The current instance of <see cref="LockBuilder"/></returns>
        /// <exception cref="InvalidOperationException">The <see cref="LockBuilder"/> has already been started/released</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="timeout"/> is less than <see cref="TimeSpan.Zero"/> (but may be equal to <see cref="Timeout.InfiniteTimeSpan"/>) or greater than <see cref="int.MaxValue"/> milliseconds
        /// </exception>
        /// <remarks>
        /// The dependent key will be acquired and held for the entire duration of the current operation
        /// </remarks>
        public LockBuilder DependsOn(string key, TimeSpan? timeout = null)
        {
            ThrowIfNotConfigurable();

            if (key.IsNullOrEmptyOrWhiteSpace() ||
                string.Equals(key, _targetKey, StringComparison.Ordinal))
            {
                return this;
            }

            var timeoutInMilliseconds = GetTimeoutInMilliseconds(timeout);

            for (var i = 1; i < _steps.Count; i++)
            {
                var step = _steps[i];

                if (step.Type == LockStepType.Key &&
                    string.Equals(step.Name, key, StringComparison.Ordinal))
                {
                    _steps[i] = new LockStep(LockStepType.Key, key, timeoutInMilliseconds);

                    return this;
                }
            }

            _steps.Add(new LockStep(LockStepType.Key, key, timeoutInMilliseconds));

            return this;
        }

        /// <summary>
        /// Adds a dependency on a specified group (an Exclusive (Writer) lock on the group)
        /// </summary>
        /// <param name="groupName">Name of the dependent group. Null or empty or whitespace values are ignored</param>
        /// <param name="timeout">Maximum time to wait for the group to become available</param>
        /// <returns>The current instance of <see cref="LockBuilder"/></returns>
        /// <exception cref="InvalidOperationException">
        /// The <see cref="LockBuilder"/> has already been started/released, or the key is in the specified group
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="timeout"/> is less than <see cref="TimeSpan.Zero"/> (but may be equal to <see cref="Timeout.InfiniteTimeSpan"/>) or greater than <see cref="int.MaxValue"/> milliseconds
        /// </exception>
        /// <remarks>
        /// The operation will wait for all current group members to finish
        /// and will block any new members from joining until <see cref="Dispose"/> is called
        /// </remarks>
        public LockBuilder DependsOnGroup(string groupName, TimeSpan? timeout = null)
        {
            ThrowIfNotConfigurable();

            if (groupName.IsNullOrEmptyOrWhiteSpace())
            {
                return this;
            }

            var timeoutInMilliseconds = GetTimeoutInMilliseconds(timeout);

            for (var i = 0; i < _steps.Count; i++)
            {
                var step = _steps[i];

                if (step.Type == LockStepType.GroupShared &&
                    string.Equals(step.Name, groupName, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        $"The key '{_targetKey}' cannot depend on group '{groupName}', because it is already a member of this group.");
                }

                if (step.Type == LockStepType.GroupExclusive &&
                    string.Equals(step.Name, groupName, StringComparison.Ordinal))
                {
                    _steps[i] = new LockStep(LockStepType.GroupExclusive, groupName, timeoutInMilliseconds);

                    return this;
                }
            }

            _steps.Add(new LockStep(LockStepType.GroupExclusive, groupName, timeoutInMilliseconds));

            return this;
        }

        /// <summary>
        /// Disables automatic global lock ordering, while maintaining the strict invocation order of
        /// <see cref="For"/>, <see cref="AddToGroup"/>, <see cref="DependsOn"/> and <see cref="DependsOnGroup"/>.
        /// </summary>
        /// <param name="preserve">
        ///     <list type="bullet">
        ///         <item>True for acquiring locks strictly in the order of calls</item>
        ///         <item>False for using automatic sorting (default behavior)</item>
        ///     </list>
        /// </param>
        /// <returns>The current instance of <see cref="LockBuilder"/></returns>
        /// <exception cref="InvalidOperationException">The <see cref="LockBuilder"/> has already been started/released</exception>
        /// <remarks>
        /// By default, locks are sorted to prevent deadlocks.
        /// When <see cref="PreserveOrder"/> is enabled, the calling code is responsible for ensuring the absence of circular dependencies and deadlocks
        /// </remarks>
        public LockBuilder PreserveOrder(bool preserve = true)
        {
            ThrowIfNotConfigurable();

            _preserveOrder = preserve;

            return this;
        }

        /// <summary>
        /// Asynchronously acquires the target key, all direct dependencies, and all group locks
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>
        /// An <see cref="IDisposable"/> object, the disposal of which will release all acquired locks
        /// </returns>
        /// <exception cref="InvalidOperationException">The <see cref="AcquireAsync"/> method has already been called, or the object has been disposed</exception>
        /// <exception cref="TimeoutException">Failed to capture one of the keys or one of the groups within the specified timeout</exception>
        /// <exception cref="ObjectDisposedException"><see cref="Dispose"/> was called while waiting</exception>
        /// <exception cref="OperationCanceledException">The token has had cancellation requested</exception>
        /// <remarks>
        /// If any exception occurs, all partially acquired locks are automatically released
        /// </remarks>
        public async Task<IDisposable> AcquireAsync(CancellationToken cancellationToken = default)
        {
            // Guarantee that AcquireAsync is invoked only once for a builder instance
            if (!TryExchangeState(LockState.Created, LockState.Acquiring))
            {
                throw new InvalidOperationException(
                    "AcquireAsync can only be called once on an active LockBuilder instance.");
            }

            CancellationTokenSource linkedCancellationTokenSource = null;

            try
            {
                linkedCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

                lock (_cancellationSyncLock)
                {
                    if (CurrentState == LockState.Disposed)
                    {
                        throw new ObjectDisposedException(nameof(LockBuilder));
                    }

                    _acquireCancellationTokenSource = linkedCancellationTokenSource;
                }

                if (!_preserveOrder)
                {
                    if (_steps.Count > 1)
                    {
                        _steps.Sort(static (a, b) =>
                        {
                            var aBucket = a.Type == LockStepType.Key ? 0 : 1;
                            var bBucket = b.Type == LockStepType.Key ? 0 : 1;

                            var bucketCompare = aBucket.CompareTo(bBucket);

                            return bucketCompare != 0
                                ? bucketCompare
                                : StringComparer.Ordinal.Compare(a.Name, b.Name);
                        });
                    }

                    ValidateZeroTimeoutPreChecks(_steps);
                }

                foreach (var step in _steps)
                {
                    linkedCancellationTokenSource.Token.ThrowIfCancellationRequested();

                    var handle = step.Type == LockStepType.Key
                        ? await ConcurrentSemaphore
                            .WaitAsync(step.Name, step.Timeout, linkedCancellationTokenSource.Token)
                            .ConfigureAwait(false)
                        : await LockGroupsRegistry
                            .AcquireAsync(
                                step.Name,
                                step.Type == LockStepType.GroupExclusive,
                                step.Timeout,
                                linkedCancellationTokenSource.Token)
                            .ConfigureAwait(false);

                    TrackAcquiredLock(handle);
                }

                // If another thread has already called Dispose() while we are waiting, we immediately roll back all locks
                if (!TryExchangeState(LockState.Acquiring, LockState.Acquired))
                {
                    Release();

                    throw new ObjectDisposedException(nameof(LockBuilder));
                }

                return this;
            }
            catch (OperationCanceledException) when (CurrentState == LockState.Disposed &&
                                                     !cancellationToken.IsCancellationRequested)
            {
                throw new ObjectDisposedException(nameof(LockBuilder));
            }
            catch (TimeoutException) when (CurrentState == LockState.Disposed &&
                                           !cancellationToken.IsCancellationRequested)
            {
                throw new ObjectDisposedException(nameof(LockBuilder));
            }
            catch
            {
                Dispose();

                throw;
            }
            finally
            {
                lock (_cancellationSyncLock)
                {
                    if (ReferenceEquals(_acquireCancellationTokenSource, linkedCancellationTokenSource))
                    {
                        _acquireCancellationTokenSource = null;
                    }
                }

                linkedCancellationTokenSource?.Dispose();
            }
        }

        /// <summary>
        /// Releases all acquired keys and group locks in the reverse order of their acquisition
        /// </summary>
        public void Dispose()
        {
            if (ExchangeState(LockState.Disposed) == LockState.Disposed)
            {
                return;
            }

            try
            {
                lock (_cancellationSyncLock)
                {
                    _acquireCancellationTokenSource?.Cancel();
                }
            }
            finally
            {
                Release();
            }
        }

        /// <summary>
        /// Retains the acquired lock handle and checks if the object has been released concurrently
        /// </summary>
        private void TrackAcquiredLock(IDisposable handle)
        {
            _acquiredLocks.Push(handle);

            // Race condition protection: if Dispose() executes before Push(handle), Release() will free the added element
            if (CurrentState == LockState.Disposed)
            {
                Release();

                throw new ObjectDisposedException(nameof(LockBuilder));
            }
        }

        /// <summary>
        /// Releases all acquired locks in LIFO order
        /// </summary>
        private void Release()
        {
            while (_acquiredLocks.TryPop(out var handle))
            {
                handle.Dispose();
            }
        }

        /// <summary>
        /// Performs an immediate preliminary check of resource availability with zero timeout
        /// </summary>
        /// <remarks>
        /// Does not replace the actual acquisition of resources in the next step
        /// </remarks>
        private static void ValidateZeroTimeoutPreChecks(List<LockStep> steps)
        {
            foreach (var step in steps.Where(step => step.Timeout == 0))
            {
                if (step.Type == LockStepType.Key)
                {
                    if (ConcurrentSemaphore.IsBusy(step.Name))
                    {
                        throw new TimeoutException($"The semaphore with key '{step.Name}' is busy.");
                    }
                }
                else if (LockGroupsRegistry.IsBusy(step.Name, step.Type == LockStepType.GroupExclusive))
                {
                    throw new TimeoutException($"The lock group '{step.Name}' is busy.");
                }
            }
        }

        /// <summary>
        /// Converts a specified <see cref="TimeSpan"/> into milliseconds
        /// </summary>
        private static int GetTimeoutInMilliseconds(TimeSpan? timeout)
        {
            if (timeout == null || timeout == Timeout.InfiniteTimeSpan)
            {
                return Timeout.Infinite;
            }

            if (timeout.Value < TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(timeout), string.Format(
                    ValidationStrings.ValueGreaterThanOrEqualError,
                    nameof(timeout), 0));
            }

            var ms = Math.Ceiling(timeout.Value.TotalMilliseconds);

            if (!ms.IsInRange(0, int.MaxValue))
            {
                throw new ArgumentOutOfRangeException(nameof(timeout), string.Format(
                    ValidationStrings.ValueSmallerThanOrEqualError,
                    nameof(timeout), int.MaxValue));
            }

            return (int)ms;
        }

        private void ThrowIfNotConfigurable()
        {
            if (CurrentState != LockState.Created)
            {
                throw new InvalidOperationException(
                    $"LockBuilder has invalid state: '{CurrentState.ToString("G")}'.");
            }
        }

        private bool TryExchangeState(LockState expected, LockState target)
        {
            return Interlocked.CompareExchange(ref _state, (int)target, (int)expected) == (int)expected;
        }

        private LockState ExchangeState(LockState target)
        {
            return (LockState)Interlocked.Exchange(ref _state, (int)target);
        }

        private enum LockState
        {
            Created = 0,
            Acquiring = 1,
            Acquired = 2,
            Disposed = 3
        }

        private enum LockStepType: byte
        {
            Key = 0,
            GroupShared = 1,
            GroupExclusive = 2
        }

        private readonly struct LockStep
        {
            public LockStep(LockStepType type, string name, int timeout)
            {
                Type = type;
                Name = name;
                Timeout = timeout;
            }

            public LockStepType Type { get; }

            public string Name { get; }

            public int Timeout { get; }
        }
    }
}
