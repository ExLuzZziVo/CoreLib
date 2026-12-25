#region

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CoreLib.CORE.Resources;

#endregion

namespace CoreLib.CORE.Types
{
    // https://stackoverflow.com/questions/31138179/asynchronous-locking-based-on-a-key/
    /// <summary>
    /// A helper class that provides methods for properly handling <see cref="SemaphoreSlim"/>s for concurrent operations
    /// </summary>
    public static class ConcurrentSemaphore
    {
        /// <summary>
        /// The global collection of semaphores currently in use
        /// </summary>
        private static readonly Dictionary<object, LockedSemaphore> Semaphores = new();

        /// <summary>
        /// Attempts to enter the <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/> without waiting if the semaphore is busy.
        /// Unlike <see cref="Wait(object)"/>, this method does not throw a <see cref="TimeoutException"/> when the semaphore is busy;
        /// instead it returns a result indicating failure
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <param name="semaphore">Contains <see cref="IDisposable"/> object that should be disposed after the concurrent operation completes if the corresponding semaphore is successfully entered; otherwise null</param>
        /// <returns>True if the semaphore with <paramref name="key"/> successfully entered</returns>
        public static bool TryWait(object key, out IDisposable semaphore)
        {
            return TryWait(key, 0, CancellationToken.None, out semaphore).IsAcquiringSuccessful;
        }

        /// <summary>
        /// Waits to enter the <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/>
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <returns>An <see cref="IDisposable"/> object that should be disposed after the concurrent operation completes</returns>
        /// <exception cref="TimeoutException">Timeout expired</exception>
        public static IDisposable Wait(object key)
        {
            return Wait(key, Timeout.Infinite, CancellationToken.None);
        }

        /// <summary>
        /// Waits to enter the <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/>, using the <see cref="TimeSpan"/>
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <param name="timeout">A <see cref="TimeSpan"/> that represents the number of milliseconds to wait, or a <see cref="TimeSpan"/> that represents -1 milliseconds to wait indefinitely</param>
        /// <returns>An <see cref="IDisposable"/> object that should be disposed after the concurrent operation completes</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeout"/> is less than <see cref="TimeSpan.Zero"/> or greater than <see cref="int.MaxValue"/> in milliseconds. For an infinite wait time, use <see cref="Timeout.InfiniteTimeSpan"/></exception>
        /// <exception cref="TimeoutException">Timeout expired</exception>
        public static IDisposable Wait(object key, TimeSpan timeout)
        {
            return Wait(key, timeout.ToMillisecondsTimeout(), CancellationToken.None);
        }

        /// <summary>
        /// Waits to enter the <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/>, using the <see cref="TimeSpan"/> and the <see cref="CancellationToken"/>
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <param name="timeout">A <see cref="TimeSpan"/> that represents the number of milliseconds to wait, or a <see cref="TimeSpan"/> that represents -1 milliseconds to wait indefinitely</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> to observe</param>
        /// <returns>An <see cref="IDisposable"/> object that should be disposed after the concurrent operation completes</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeout"/> is less than <see cref="TimeSpan.Zero"/> or greater than <see cref="int.MaxValue"/> in milliseconds. For an infinite wait time, use <see cref="Timeout.InfiniteTimeSpan"/></exception>
        /// <exception cref="TimeoutException">Timeout expired</exception>
        /// <exception cref="OperationCanceledException">The operation was canceled</exception>
        public static IDisposable Wait(object key, TimeSpan timeout, CancellationToken cancellationToken)
        {
            return Wait(key, timeout.ToMillisecondsTimeout(), cancellationToken);
        }

        /// <summary>
        /// Waits to enter the <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/>, using the time interval in milliseconds
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <param name="millisecondsTimeout">The number of milliseconds to wait, or <see cref="Timeout.Infinite"/>(-1) to wait indefinitely</param>
        /// <returns>An <see cref="IDisposable"/> object that should be disposed after the concurrent operation completes</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="millisecondsTimeout"/> is less than -1</exception>
        /// <exception cref="TimeoutException">Timeout expired</exception>
        public static IDisposable Wait(object key, int millisecondsTimeout)
        {
            return Wait(key, millisecondsTimeout, CancellationToken.None);
        }

        /// <summary>
        /// Waits to enter the <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/>, using the <see cref="CancellationToken"/>
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> to observe</param>
        /// <returns>An <see cref="IDisposable"/> object that should be disposed after the concurrent operation completes</returns>
        /// <exception cref="TimeoutException">Timeout expired</exception>
        /// <exception cref="OperationCanceledException">The operation was canceled</exception>
        public static IDisposable Wait(object key, CancellationToken cancellationToken)
        {
            return Wait(key, Timeout.Infinite, cancellationToken);
        }

        /// <summary>
        /// Waits to enter the <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/>, using the time interval milliseconds and the <see cref="CancellationToken"/>
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <param name="millisecondsTimeout">The number of milliseconds to wait, or <see cref="Timeout.Infinite"/>(-1) to wait indefinitely</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> to observe</param>
        /// <returns>An <see cref="IDisposable"/> object that should be disposed after the concurrent operation completes</returns>
        /// <exception cref="TimeoutException">Timeout expired</exception>
        /// <exception cref="OperationCanceledException">The operation was canceled</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="millisecondsTimeout"/> is less than -1</exception>
        public static IDisposable Wait(object key, int millisecondsTimeout, CancellationToken cancellationToken)
        {
            var (isAcquiringSuccessful, isCancellationRequested) = TryWait(key, millisecondsTimeout, cancellationToken, out var semaphore);

            if (!isAcquiringSuccessful)
            {
                if (isCancellationRequested)
                {
                    throw new OperationCanceledException(cancellationToken);
                }

                throw new TimeoutException("The specified semaphore is busy(timed out)");
            }

            return semaphore;
        }

        private static (bool IsAcquiringSuccessful, bool IsCancellationRequested) TryWait(object key, int millisecondsTimeout, CancellationToken cancellationToken, out IDisposable semaphore)
        {
            if (millisecondsTimeout < -1)
            {
                throw new ArgumentOutOfRangeException(nameof(millisecondsTimeout), string.Format(
                    ValidationStrings.ValueGreaterThanOrEqualError,
                    nameof(millisecondsTimeout), -1));
            }

            var tempSemaphore = LockedSemaphore.GetOrCreate(key);

            bool entered;
            var isCancellationRequested = false;

            try
            {
                entered = tempSemaphore.Semaphore.Wait(millisecondsTimeout, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                entered = false;
                isCancellationRequested = true;
            }
            catch
            {
                entered = false;
            }

            if (!entered)
            {
                tempSemaphore.ReleaseRef();

                semaphore = null;

                return (false, isCancellationRequested);
            }

            try
            {
                semaphore = new LockedSemaphoreWrapper(tempSemaphore);

                return (true, false);
            }
            catch
            {
                tempSemaphore.Release();

                throw;
            }
        }

        /// <summary>
        /// Asynchronously attempts to enter the <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/> without waiting if the semaphore is busy.
        /// Unlike <see cref="WaitAsync(object)"/>, this method does not throw a <see cref="TimeoutException"/> when the semaphore is busy;
        /// instead it returns a result indicating failure
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <returns>A task that results in an <see cref="ValueTuple"/>.
        /// If the semaphore was entered, the tuple is (true, <see cref="IDisposable"/>) and the
        /// <see cref="IDisposable"/> should be disposed after the concurrent operation completes.
        /// If the semaphore could not be entered, the tuple is (false, null).
        /// </returns>
        public static async Task<(bool IsAcquiringSuccessful, IDisposable Semaphore)> TryWaitAsync(object key)
        {
            var (isAcquiringSuccessful, _, semaphore) = await TryWaitAsync(key, 0, CancellationToken.None).ConfigureAwait(false);

            return (isAcquiringSuccessful, semaphore);
        }

        /// <summary>
        /// Asynchronously waits to enter the <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/>
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <returns>A task that results in an <see cref="IDisposable"/> object that should be disposed after the concurrent operation completes</returns>
        /// <exception cref="TimeoutException">Timeout expired</exception>
        public static Task<IDisposable> WaitAsync(object key)
        {
            return WaitAsync(key, Timeout.Infinite, CancellationToken.None);
        }

        /// <summary>
        /// Asynchronously waits to enter the <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/>, using the <see cref="TimeSpan"/>
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <param name="timeout">A <see cref="TimeSpan"/> that represents the number of milliseconds to wait, or a <see cref="TimeSpan"/> that represents -1 milliseconds to wait indefinitely</param>
        /// <returns>A task that results in an <see cref="IDisposable"/> object that should be disposed after the concurrent operation completes</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeout"/> is less than <see cref="TimeSpan.Zero"/> or greater than <see cref="int.MaxValue"/> in milliseconds. For an infinite wait time, use <see cref="Timeout.InfiniteTimeSpan"/></exception>
        /// <exception cref="TimeoutException">Timeout expired</exception>
        public static Task<IDisposable> WaitAsync(object key, TimeSpan timeout)
        {
            return WaitAsync(key, timeout.ToMillisecondsTimeout(), CancellationToken.None);
        }

        /// <summary>
        /// Asynchronously waits to enter the <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/>, using the <see cref="TimeSpan"/> and the <see cref="CancellationToken"/>
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <param name="timeout">A <see cref="TimeSpan"/> that represents the number of milliseconds to wait, or a <see cref="TimeSpan"/> that represents -1 milliseconds to wait indefinitely</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> to observe</param>
        /// <returns>A task that results in an <see cref="IDisposable"/> object that should be disposed after the concurrent operation completes</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeout"/> is less than <see cref="TimeSpan.Zero"/> or greater than <see cref="int.MaxValue"/> in milliseconds. For an infinite wait time, use <see cref="Timeout.InfiniteTimeSpan"/></exception>
        /// <exception cref="TimeoutException">Timeout expired</exception>
        /// <exception cref="OperationCanceledException">The operation was canceled</exception>
        public static Task<IDisposable> WaitAsync(object key, TimeSpan timeout, CancellationToken cancellationToken)
        {
            return WaitAsync(key, timeout.ToMillisecondsTimeout(), cancellationToken);
        }

        /// <summary>
        /// Asynchronously waits to enter the <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/>, using the time interval in milliseconds
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <param name="millisecondsTimeout">The number of milliseconds to wait, or <see cref="Timeout.Infinite"/>(-1) to wait indefinitely</param>
        /// <returns>A task that results in an <see cref="IDisposable"/> object that should be disposed after the concurrent operation completes</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="millisecondsTimeout"/> is less than -1</exception>
        /// <exception cref="TimeoutException">Timeout expired</exception>
        public static Task<IDisposable> WaitAsync(object key, int millisecondsTimeout)
        {
            return WaitAsync(key, millisecondsTimeout, CancellationToken.None);
        }

        /// <summary>
        /// Asynchronously waits to enter the <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/>, using the <see cref="CancellationToken"/>
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> to observe</param>
        /// <returns>A task that results in an <see cref="IDisposable"/> object that should be disposed after the concurrent operation completes</returns>
        /// <exception cref="TimeoutException">Timeout expired</exception>
        /// <exception cref="OperationCanceledException">The operation was canceled</exception>
        public static Task<IDisposable> WaitAsync(object key, CancellationToken cancellationToken)
        {
            return WaitAsync(key, Timeout.Infinite, cancellationToken);
        }

        /// <summary>
        /// Asynchronously waits to enter the <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/>, using the time interval milliseconds and the <see cref="CancellationToken"/>
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <param name="millisecondsTimeout">The number of milliseconds to wait, or <see cref="Timeout.Infinite"/>(-1) to wait indefinitely</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> to observe</param>
        /// <returns>A task that results in an <see cref="IDisposable"/> object that should be disposed after the concurrent operation completes</returns>
        /// <exception cref="TimeoutException">Timeout expired</exception>
        /// <exception cref="OperationCanceledException">The operation was canceled</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="millisecondsTimeout"/> is less than -1</exception>
        public static async Task<IDisposable> WaitAsync(object key, int millisecondsTimeout,
            CancellationToken cancellationToken)
        {
            var (isAcquiringSuccessful, isCancellationRequested, semaphore) = await TryWaitAsync(key, millisecondsTimeout, cancellationToken).ConfigureAwait(false);

            if (!isAcquiringSuccessful)
            {
                if (isCancellationRequested)
                {
                    throw new OperationCanceledException(cancellationToken);
                }

                throw new TimeoutException("The specified semaphore is busy(timed out)");
            }

            return semaphore;
        }

        private static async Task<(bool IsAcquiringSuccessful, bool IsCancellationRequested, IDisposable Semaphore)> TryWaitAsync(object key, int millisecondsTimeout,
            CancellationToken cancellationToken)
        {
            if (millisecondsTimeout < -1)
            {
                throw new ArgumentOutOfRangeException(nameof(millisecondsTimeout), string.Format(
                    ValidationStrings.ValueGreaterThanOrEqualError,
                    nameof(millisecondsTimeout), -1));
            }

            var semaphore = LockedSemaphore.GetOrCreate(key);

            bool entered;
            var isCancellationRequested = false;

            try
            {
                entered = await semaphore.Semaphore.WaitAsync(millisecondsTimeout, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                entered = false;
                isCancellationRequested = true;
            }
            catch
            {
                entered = false;
            }

            if (!entered)
            {
                semaphore.ReleaseRef();

                return (false, isCancellationRequested, null);
            }

            try
            {
                return (true, false, new LockedSemaphoreWrapper(semaphore));
            }
            catch
            {
                semaphore.Release();

                throw;
            }
        }

        /// <summary>
        /// Check if <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/> is busy
        /// </summary>
        /// <param name="key">Unique key</param>
        /// <returns>True if semaphore with the specified <paramref name="key"/> is busy</returns>
        public static bool IsBusy(object key)
        {
            lock (Semaphores)
            {
                return Semaphores.TryGetValue(key, out _);
            }
        }

        private static int ToMillisecondsTimeout(this TimeSpan timeout)
        {
            if (timeout == Timeout.InfiniteTimeSpan)
            {
                return Timeout.Infinite;
            }

            if (timeout < TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(timeout), string.Format(CultureInfo.InvariantCulture,
                    ValidationStrings.ValueGreaterThanOrEqualError,
                    nameof(timeout), TimeSpan.Zero));
            }

            var milliseconds = Math.Ceiling(timeout.TotalMilliseconds);

            if (milliseconds > int.MaxValue)
            {
                throw new ArgumentOutOfRangeException(nameof(timeout), string.Format(CultureInfo.InvariantCulture,
                    ValidationStrings.ValueSmallerThanOrEqualError,
                    nameof(timeout), TimeSpan.FromMilliseconds(int.MaxValue)));
            }

            return (int)milliseconds;
        }

        /// <summary>
        /// A helper class to handle the current number of references to the provided <see cref="SemaphoreSlim"/>
        /// </summary>
        private sealed class LockedSemaphore
        {
            internal LockedSemaphore(object key, SemaphoreSlim semaphore)
            {
                RefCount = 1;
                Key = key;
                Semaphore = semaphore;
            }

            /// <summary>
            /// The current number of references to this semaphore
            /// </summary>
            private int RefCount { get; set; }

            /// <summary>
            /// Semaphore
            /// </summary>
            internal SemaphoreSlim Semaphore { get; }

            /// <summary>
            /// Semaphore's unique key
            /// </summary>
            private object Key { get; }

            /// <summary>
            /// Gets or creates a new <see cref="SemaphoreSlim"/> with the specified <paramref name="key"/>
            /// </summary>
            /// <param name="key">Unique key</param>
            /// <returns>A special semaphore object with the specified <paramref name="key"/> and the current number of references to it, including the current reference</returns>
            internal static LockedSemaphore GetOrCreate(object key)
            {
                LockedSemaphore item;

                lock (Semaphores)
                {
                    if (Semaphores.TryGetValue(key, out item))
                    {
                        ++item.RefCount;
                    }
                    else
                    {
                        item = new LockedSemaphore(key, new SemaphoreSlim(1, 1));
                        Semaphores[key] = item;
                    }
                }

                return item;
            }

            internal void ReleaseRef()
            {
                lock (Semaphores)
                {
                    RemoveRef();
                }
            }

            internal void Release()
            {
                lock (Semaphores)
                {
                    Semaphore.Release();

                    RemoveRef();
                }
            }

            private void RemoveRef()
            {
                --RefCount;

                if (RefCount == 0)
                {
                    Semaphores.Remove(Key);
                    Semaphore.Dispose();
                }
            }
        }

        /// <summary>
        /// A helper class that prevents the multiple release of the <see cref="LockedSemaphore"/> with the same key
        /// </summary>
        private sealed class LockedSemaphoreWrapper: IDisposable
        {
            private LockedSemaphore _semaphore;

            internal LockedSemaphoreWrapper(LockedSemaphore semaphore)
            {
                _semaphore = semaphore;
            }

            public void Dispose()
            {
                Interlocked.Exchange(ref _semaphore, null)?.Release();
            }
        }
    }
}
