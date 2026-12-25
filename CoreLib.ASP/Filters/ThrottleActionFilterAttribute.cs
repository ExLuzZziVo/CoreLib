#region

using System;
using System.Threading.Tasks;
using CoreLib.CORE.Helpers.StringHelpers;
using CoreLib.CORE.Types;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

#endregion

namespace CoreLib.ASP.Filters
{
    /// <summary>
    /// An action filter attribute that limits the execution of the target action in different ways
    /// </summary>
    [Obsolete("Use rate limiting middleware instead.")]
    public class ThrottleActionFilterAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// Type of the limitation
        /// </summary>
        public enum ThrottlingType : byte
        {
            /// <summary>
            /// Limits requests by clients Ip address
            /// </summary>
            ByIp,

            /// <summary>
            /// Limits requests by identity user name
            /// </summary>
            ByUser,

            /// <summary>
            /// Limits all requests
            /// </summary>
            All
        }

        /// <summary>
        /// An unique key that is used to store the connection info in <see cref="IMemoryCache"/>
        /// </summary>
        /// <list type="bullet">
        /// <item>Required</item>
        /// </list>
        public string Key { get; set; }

        /// <summary>
        /// The time in milliseconds clients must wait before executing the target action
        /// </summary>
        /// <list type="bullet">
        /// <item>Must be greater than 0</item>
        /// </list>
        public long ThrottlingPeriod { get; set; }

        /// <summary>
        /// The number of allowed connections for clients during the <see cref="ThrottlingPeriod"/> an limited by the <see cref="ThrottlingBy"/>
        /// </summary>
        /// <list type="bullet">
        /// <item>Must be greater than 0</item>
        /// </list>
        /// <remarks>
        /// Default value: 1
        /// </remarks>
        public int MaximumConnectionsCountBeforeThrottling { get; set; } = 1;

        /// <summary>
        /// The type of the limitation
        /// </summary>
        /// <remarks>
        /// Default value: <see cref="ThrottlingType.ByIp"/>
        /// </remarks>
        public ThrottlingType ThrottlingBy { get; set; } = ThrottlingType.ByIp;

        public override async Task OnActionExecutionAsync(ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            if (Key.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(Key));
            }

            if (MaximumConnectionsCountBeforeThrottling < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(MaximumConnectionsCountBeforeThrottling), string.Format(
                    CORE.Resources.ValidationStrings.ValueGreaterThanError,
                    nameof(MaximumConnectionsCountBeforeThrottling), 0));
            }

            if (ThrottlingPeriod < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(ThrottlingPeriod), string.Format(
                    CORE.Resources.ValidationStrings.ValueGreaterThanError,
                    nameof(ThrottlingPeriod), 0));
            }

            var throttlingTypeKeyPart = ThrottlingBy.ToString();

            switch (ThrottlingBy)
            {
                case ThrottlingType.ByIp:
                {
                    throttlingTypeKeyPart += $":{context.HttpContext.Connection.RemoteIpAddress}";

                    break;
                }
                case ThrottlingType.ByUser:
                {
                    if (context.HttpContext.User.Identity?.IsAuthenticated == true)
                    {
                        throttlingTypeKeyPart += $":{context.HttpContext.User.Identity.Name}";
                    }
                    else
                    {
                        throttlingTypeKeyPart += ":AnonymousUser";
                    }

                    break;
                }
            }

            var key = $"{nameof(ThrottleActionFilterAttribute)}:{Key}:{throttlingTypeKeyPart}";

            var cache = context.HttpContext.RequestServices.GetRequiredService<IMemoryCache>();

            using (await ConcurrentSemaphore.WaitAsync(key))
            {
                if (!cache.TryGetValue(key, out Tuple<int, DateTimeOffset> throttleData))
                {
                    var expirationTime = DateTimeOffset.Now.Add(TimeSpan.FromMilliseconds(ThrottlingPeriod));

                    cache.Set(key,
                        new Tuple<int, DateTimeOffset>(MaximumConnectionsCountBeforeThrottling, expirationTime),
                        expirationTime);
                }
                else
                {
                    if (throttleData.Item1 <= 1)
                    {
                        context.Result = new StatusCodeResult(StatusCodes.Status429TooManyRequests);

                        return;
                    }
                    else
                    {
                        cache.Set(key, new Tuple<int, DateTimeOffset>(throttleData.Item1 - 1, throttleData.Item2),
                            throttleData.Item2);
                    }
                }
            }

            await next();
        }
    }
}
