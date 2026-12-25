#region

using System;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

#endregion

namespace CoreLib.ASP.Helpers.SessionHelpers
{
    public static class SessionExtensions
    {
        /// <summary>
        /// Stores user data in the session
        /// </summary>
        /// <param name="session">Session</param>
        /// <param name="key">Session key</param>
        /// <param name="value">User data to store</param>
        /// <exception cref="ArgumentNullException"><paramref name="session"/> is null</exception>
        public static void Set<T>(this ISession session, string key, T value)
        {
            ArgumentNullException.ThrowIfNull(session);

            session.SetString(key, JsonSerializer.Serialize(value));
        }

        /// <summary>
        /// Loads stored user data from the session
        /// </summary>
        /// <param name="session">Session</param>
        /// <param name="key">Session key</param>
        /// <returns>An object stored in the session using the provided session key. If it doesn't exist, the method returns the default value of <typeparamref name="T"/></returns>
        /// <exception cref="ArgumentNullException"><paramref name="session"/> is null</exception>
        public static T Get<T>(this ISession session, string key)
        {
            ArgumentNullException.ThrowIfNull(session);

            var value = session.GetString(key);

            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}
