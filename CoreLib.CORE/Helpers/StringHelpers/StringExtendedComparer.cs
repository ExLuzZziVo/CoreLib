#region

using System;
using System.Collections.Generic;

#endregion

namespace CoreLib.CORE.Helpers.StringHelpers
{
    /// <summary>
    /// A helper class that is used to correctly sort strings containing numbers
    /// </summary>

    // Source: https://stackoverflow.com/questions/54462513/sorting-numbers-listview-didnt-work-correctly-c-sharp
    public class StringExtendedComparer : IComparer<string>
    {
        /// <summary>
        /// Global instance of comparer
        /// </summary>
        public static StringExtendedComparer Instance { get; } = new StringExtendedComparer();

        public int Compare(string s1, string s2)
        {
            if (s1 == null && s2 != null)
            {
                return -1;
            }

            if (s1 == null || s2 == null)
            {
                return 0;
            }

            var len1 = s1.Length;
            var len2 = s2.Length;
            var marker1 = 0;
            var marker2 = 0;

            // Walk through two the strings with two markers.
            while (marker1 < len1 && marker2 < len2)
            {
                var ch1 = s1[marker1];
                var ch2 = s2[marker2];

                // Some buffers we can build up characters in for each chunk.
                var space1 = new char[len1];
                var loc1 = 0;
                var space2 = new char[len2];
                var loc2 = 0;

                // Walk through all following characters that are digits or
                // characters in BOTH strings starting at the appropriate marker.
                // Collect char arrays.
                do
                {
                    space1[loc1++] = ch1;
                    marker1++;

                    if (marker1 < len1)
                    {
                        ch1 = s1[marker1];
                    }
                    else
                    {
                        break;
                    }
                } while (char.IsDigit(ch1) == char.IsDigit(space1[0]));

                do
                {
                    space2[loc2++] = ch2;
                    marker2++;

                    if (marker2 < len2)
                    {
                        ch2 = s2[marker2];
                    }
                    else
                    {
                        break;
                    }
                } while (char.IsDigit(ch2) == char.IsDigit(space2[0]));

                // If we have collected numbers, compare them numerically.
                // Otherwise, if we have strings, compare them alphabetically.
                var str1 = new string(space1, 0, loc1);
                var str2 = new string(space2, 0, loc2);

                int result;

                if (char.IsDigit(space1[0]) && char.IsDigit(space2[0]))
                {
                    if (int.TryParse(str1, out var thisNumericChunk) && int.TryParse(str2, out var thatNumericChunk))
                    {
                        result = thisNumericChunk.CompareTo(thatNumericChunk);
                    }
                    else
                    {
                        result = string.Compare(str1, str2, StringComparison.Ordinal);
                    }
                }
                else
                {
                    result = string.Compare(str1, str2, StringComparison.Ordinal);
                }

                if (result != 0)
                {
                    return result;
                }
            }

            return len1 - len2;
        }
    }
}
