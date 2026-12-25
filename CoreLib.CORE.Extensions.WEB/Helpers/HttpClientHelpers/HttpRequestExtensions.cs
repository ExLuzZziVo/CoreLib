#region

using System;
using System.Net.Http;

#endregion

namespace CoreLib.CORE.Helpers.HttpClientHelpers
{
    public static class HttpRequestExtensions
    {
#if NET5_0_OR_GREATER
        private static readonly HttpRequestOptionsKey<TimeSpan?> TimeoutPropertyKey =
 new HttpRequestOptionsKey<TimeSpan?>("RequestTimeout");
#else
        private const string TimeoutPropertyKey = "RequestTimeout";
#endif

        /// <summary>
        /// Sets timeout for http request
        /// </summary>
        /// <param name="request">Http request</param>
        /// <param name="timeout">Timeout value</param>
        /// <exception cref="ArgumentNullException"><paramref name="request"/> is null</exception>
        public static void SetTimeout(this HttpRequestMessage request, TimeSpan? timeout)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }
#if NET5_0_OR_GREATER
            request.Options.Set(TimeoutPropertyKey, timeout);
#else
            request.Properties[TimeoutPropertyKey] = timeout;
#endif
        }

        /// <summary>
        /// Gets timeout of http request
        /// </summary>
        /// <param name="request">Http request</param>
        /// <returns>Timeout value</returns>
        /// <exception cref="ArgumentNullException"><paramref name="request"/> is null</exception>
        public static TimeSpan? GetTimeout(this HttpRequestMessage request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

#if NET5_0_OR_GREATER
            return request.Options.TryGetValue(TimeoutPropertyKey, out var value) ? value : null;
#else
            if (request.Properties.TryGetValue(TimeoutPropertyKey, out var value) && value is TimeSpan timeout)
            {
                return timeout;
            }

            return null;
#endif
        }
    }
}
