#region

using System;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

#endregion

namespace CoreLib.ASP.Helpers.TempDataHelpers
{
    public static class TempDataExtensions
    {
        /// <summary>
        /// Stores data in the <see cref="ITempDataDictionary"/>
        /// </summary>
        /// <param name="tempData">Set of data that persists only from one request to the next</param>
        /// <param name="key">The key of the element</param>
        /// <param name="value">Data to store</param>
        /// <exception cref="ArgumentNullException"><paramref name="tempData"/> is null</exception>
        public static void Set<T>(this ITempDataDictionary tempData, string key, T value) where T: class
        {
            ArgumentNullException.ThrowIfNull(tempData);

            tempData[key] = JsonSerializer.Serialize(value);
        }

        /// <summary>
        /// Loads stored data from the <see cref="ITempDataDictionary"/>
        /// </summary>
        /// <param name="tempData">Set of data that persists only from one request to the next</param>
        /// <param name="key">The key of the element</param>
        /// <returns>An object stored in the <see cref="ITempDataDictionary"/> using the provided key. If it doesn't exist, the method returns null</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tempData"/> is null</exception>
        public static T Get<T>(this ITempDataDictionary tempData, string key) where T: class
        {
            ArgumentNullException.ThrowIfNull(tempData);

            tempData.TryGetValue(key, out var value);

            return value == null ? null : JsonSerializer.Deserialize<T>((string)value);
        }

        /// <summary>
        /// Loads stored data from the <see cref="ITempDataDictionary"/>, without marking the key for deletion
        /// </summary>
        /// <param name="tempData">Set of data that persists only from one request to the next</param>
        /// <param name="key">The key of the element</param>
        /// <returns>An object stored in the <see cref="ITempDataDictionary"/> using the provided key. If it doesn't exist, the method returns null</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tempData"/> is null</exception>
        public static T Peek<T>(this ITempDataDictionary tempData, string key) where T: class
        {
            ArgumentNullException.ThrowIfNull(tempData);

            var value = tempData.Peek(key);

            return value == null ? null : JsonSerializer.Deserialize<T>((string)value);
        }
    }
}
