#region

using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using CoreLib.CORE.Helpers.StringHelpers;

#endregion

namespace CoreLib.ASP.Helpers.SettingsHelpers
{
    public static class JsonSettingsHelper
    {
        private static readonly JsonSerializerOptions IndentedJsonSerializerOptions = new JsonSerializerOptions { WriteIndented = true };

        /// <summary>
        /// Adds or updates a value in the specified json settings file
        /// </summary>
        /// <param name="settingsFilePath">Full path to the json settings file</param>
        /// <param name="key">Json key</param>
        /// <param name="value">New value</param>
        /// <exception cref="ArgumentNullException"><paramref name="settingsFilePath"/> or <paramref name="key"/> is null or empty or whitespace</exception>
        /// <exception cref="FileNotFoundException">The file specified in <paramref name="settingsFilePath"/> was not found</exception>
        public static void AddOrUpdateSettingsFile<T>(string settingsFilePath, string key, T value)
        {
            if (settingsFilePath.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(settingsFilePath));
            }

            if (key.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(key));
            }

            if (!File.Exists(settingsFilePath))
            {
                throw new FileNotFoundException(CORE.Resources.ValidationStrings.FileNotFoundError,
                    settingsFilePath);
            }

            var input = File.ReadAllText(settingsFilePath);

            var jsonNode = JsonNode.Parse(input) ?? new JsonObject();

            var keys = key.Split(':', '.');

            var currentNode = jsonNode;

            for (var i = 0; i < keys.Length - 1; i++)
            {
                currentNode = currentNode[keys[i]] ??= new JsonObject();
            }

            currentNode[keys[^1]] = JsonSerializer.SerializeToNode(value);

            var output = jsonNode.ToJsonString(IndentedJsonSerializerOptions);

            File.WriteAllText(settingsFilePath, output);
        }
    }
}
