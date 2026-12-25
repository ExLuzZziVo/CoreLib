#region

using System;
using System.Security.Cryptography;
using System.Text;
using CoreLib.CORE.Resources;

#endregion

namespace CoreLib.CORE.Helpers.CryptoHelpers
{
    public static class PasswordGenerators
    {
        private const string PasswordChars =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz012345679-=!@#$%^&*()_+,.?";

        /// <summary>
        /// Generates password using provided chars with specified length
        /// </summary>
        /// <param name="passwordChars">Chars used to generate password</param>
        /// <param name="length">Requested password length. Default value is 8</param>
        /// <returns>Generated password</returns>
        /// <exception cref="ArgumentNullException"><paramref name="passwordChars"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="passwordChars"/> contains less than 2 elements</exception>
        public static string GenerateRandomPassword(this string passwordChars, int length = 8)
        {
            if (passwordChars == null)
            {
                throw new ArgumentNullException(nameof(passwordChars));
            }

            if (passwordChars.Length < 2)
            {
                throw new ArgumentOutOfRangeException(nameof(length),
                    string.Format(
                        ValidationStrings.CollectionMinLengthError,
                        nameof(passwordChars),
                        2));
            }

            if (length < 1)
            {
                return string.Empty;
            }

#if NET8_0_OR_GREATER
            return RandomNumberGenerator.GetString(passwordChars, length);
#else
            var data = new byte[length];

            using (var crypto = RandomNumberGenerator.Create())
            {
                crypto.GetBytes(data);
            }

            var result = new StringBuilder(length);

            foreach (var b in data)
            {
                result.Append(passwordChars[b % passwordChars.Length]);
            }

            return result.ToString();
#endif
        }

        /// <summary>
        /// Generates password using <see cref="PasswordChars"/> with specified length
        /// </summary>
        /// <param name="length">Requested password length. Default value is 8</param>
        /// <returns>Generated password</returns>
        public static string GenerateRandomPassword(int length = 8)
        {
            return PasswordChars.GenerateRandomPassword(length);
        }
    }
}
