#region

using System;
using CoreLib.CORE.Resources;

#endregion

namespace CoreLib.CORE.Helpers.StringHelpers
{
    public static class ShortNameGenerators
    {
        /// <summary>
        /// Сокращает ФИО
        /// </summary>
        /// <param name="surname">Фамилия</param>
        /// <param name="name">Имя</param>
        /// <param name="patronymic">Отчество</param>
        /// <returns>Сокращенное ФИО</returns>
        /// <exception cref="ArgumentNullException"><paramref name="surname"/> or <paramref name="name"/> is null or empty or whitespace</exception>
        public static string GenerateShortName(string surname, string name, string patronymic)
        {
            if (surname.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(surname));
            }

            if (name.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(name));
            }

            return
                $"{surname.ToUpperAllFirstChars()} {name.Substring(0, 1).ToUpper()}.{(patronymic.IsNullOrEmptyOrWhiteSpace() ? "" : $" {patronymic.Substring(0, 1).ToUpper()}.")}"
                    .TrimWholeString();
        }

        /// <summary>
        /// Сокращает ФИО
        /// </summary>
        /// <param name="fullName">ФИО полностью</param>
        /// <returns>Сокращенное ФИО</returns>
        /// <exception cref="ArgumentException">Возникает, если строка не содержит фамилии и имени</exception>
        public static string GenerateShortName(string fullName)
        {
            if (fullName.IsNullOrEmptyOrWhiteSpace())
            {
                return string.Empty;
            }

            var strArray = fullName.FormatText().Split(' ');

            if (strArray.Length < 2)
            {
                throw new FormatException(ValidationStrings.StringFormatError);
            }

            if (strArray.Length == 2)
            {
                return
                    $"{strArray[0].ToUpperAllFirstChars()} {strArray[1].Substring(0, 1).ToUpper()}.".TrimWholeString();
            }

            return
                $"{strArray[0].ToUpperAllFirstChars()} {strArray[1].Substring(0, 1).ToUpper()}. {strArray[2].Substring(0, 1).ToUpper()}."
                    .TrimWholeString();
        }
    }
}
