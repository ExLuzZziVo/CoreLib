#region

using System;
using System.Linq;
using System.Text;

#endregion

namespace CoreLib.CORE.Helpers.StringHelpers
{
    public static class StringBuilderExtensions
    {
        /// <summary>
        /// Replaces all occurrences of a specified string(case-insensitive) with another specified string
        /// </summary>
        /// <param name="builder">Target <see cref="StringBuilder"/></param>
        /// <param name="oldValue">The string to replace</param>
        /// <param name="newValue">The string that replaces oldValue, or null</param>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> or <paramref name="newValue"/> is null</exception>
        public static void ReplaceIgnoreCase(this StringBuilder builder, string oldValue, string newValue)
        {
            if (builder == null)
            {
                throw new ArgumentNullException(nameof(builder));
            }

            if (builder.Length < 1)
            {
                return;
            }

            if (string.IsNullOrEmpty(oldValue))
            {
                return;
            }

            if (newValue == null)
            {
                throw new ArgumentNullException(nameof(newValue));
            }

            var index = 0;

            while (index <= builder.Length - oldValue.Length)
            {
                var found = false;

                for (; index <= builder.Length - oldValue.Length; index++)
                {
                    if (oldValue
                        .Where((t, i) => char.ToUpperInvariant(builder[index + i]) != char.ToUpperInvariant(t))
                        .Any())
                    {
                        continue;
                    }

                    found = true;

                    break;
                }

                if (!found)
                {
                    break;
                }

                builder.Remove(index, oldValue.Length);
                builder.Insert(index, newValue);

                index += newValue.Length;
            }
        }

        /// <summary>
        /// Checks if provided <see cref="StringBuilder"/> contains at least one of the provided chars
        /// </summary>
        /// <param name="builder">Target <see cref="StringBuilder"/></param>
        /// <param name="chars">List of characters to search for</param>
        /// <returns>True if the provided <see cref="StringBuilder"/> contains at least one of the provided chars</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> or <paramref name="chars"/> is null</exception>
        public static bool ContainsAny(this StringBuilder builder, params char[] chars)
        {
            if (builder == null)
            {
                throw new ArgumentNullException(nameof(builder));
            }

            if (builder.Length < 1)
            {
                return false;
            }

            if (chars == null)
            {
                throw new ArgumentNullException(nameof(chars));
            }

            if (chars.Length < 1)
            {
                return false;
            }

            for (var i = 0; i < builder.Length; i++)
            {
                if (chars.Contains(builder[i]))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Checks if provided <see cref="StringBuilder"/> contains at least one of the provided chars, ignoring case
        /// </summary>
        /// <param name="builder">Target <see cref="StringBuilder"/></param>
        /// <param name="chars">List of characters to search for</param>
        /// <returns>True if the provided <see cref="StringBuilder"/> contains at least one of the provided chars, ignoring case</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> or <paramref name="chars"/> is null</exception>
        public static bool ContainsAnyIgnoreCase(this StringBuilder builder, params char[] chars)
        {
            if (builder == null)
            {
                throw new ArgumentNullException(nameof(builder));
            }

            if (builder.Length < 1)
            {
                return false;
            }

            if (chars == null)
            {
                throw new ArgumentNullException(nameof(chars));
            }

            if (chars.Length < 1)
            {
                return false;
            }

            var upperChars = chars.Select(char.ToUpperInvariant).ToArray();

            for (var i = 0; i < builder.Length; i++)
            {
                var ch = char.ToUpperInvariant(builder[i]);

                if (upperChars.Contains(ch))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
