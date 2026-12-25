#region

using System.Collections.Generic;
using System.Text;

#endregion

namespace CoreLib.CORE.Helpers.StringHelpers
{
    public static class StringManipulator
    {
        /// <summary>
        /// Punctuation dictionary for text formatting
        /// </summary>
        private static readonly Dictionary<string, string> PunctuationDictionary = new Dictionary<string, string>
        {
            { ":", ": " },
            { ";", "; " },
            { "№", "№ " },
            { " %", "%" },
            { "%", "% " },
            { " /", "/" },
            { "/ ", "/" },
            { " \\", "\\" },
            { "\\ ", "\\" },
            { "- ", "-" },
            { " -", "-" },
            { "« ", "«" },
            { " »", "»" },
            { "[ ", "[" },
            { " ]", "]" },
            { "( ", "(" },
            { " )", ")" },
            { "{ ", "{" },
            { " }", "}" },
            { "< ", "<" },
            { " >", ">" },

            { ".", ". " },
            { " .", "." },
            { ",", ", " },
            { " ,", "," },
            { "!", "! " },
            { " !", "!" },
            { "?", "? " },
            { " ?", "?" },

            { ". ,", ".," },
            { ",,", "," }
        };

        /// <summary>
        /// Formats specified string using <see cref="PunctuationDictionary"/> and <see cref="StringExtensions.TrimWholeString"/>
        /// </summary>
        /// <param name="source">Target string</param>
        /// <returns>Formatted string</returns>
        public static string FormatText(this string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return string.Empty;
            }

            var builder = new StringBuilder(source.TrimWholeString());

            var openedPairs = new Dictionary<char, Stack<int>>(6)
            {
                { '«', new Stack<int>() },
                { '‘', new Stack<int>() },
                { '<', new Stack<int>() },
                { '(', new Stack<int>() },
                { '[', new Stack<int>() },
                { '{', new Stack<int>() }
            };

            var closingPairs = new Dictionary<char, char>(6)
            {
                { '»', '«' },
                { '’', '‘' },
                { '>', '<' },
                { ')', '(' },
                { ']', '[' },
                { '}', '{' }
            };

            for (var i = 0; i < builder.Length; i++)
            {
                var ch = builder[i];

                if (closingPairs.TryGetValue(ch, out var openingChar))
                {
                    var pairPositions = openedPairs[openingChar];

                    if (pairPositions.Count == 0)
                    {
                        builder[i] = ' ';
                    }
                    else
                    {
                        pairPositions.Pop();
                    }
                }
                else if (openedPairs.TryGetValue(ch, out var pairPositions))
                {
                    pairPositions.Push(i);
                }
            }

            foreach (var pairPositions in openedPairs.Values)
            {
                while (pairPositions.Count > 0)
                {
                    builder[pairPositions.Pop()] = ' ';
                }
            }

            foreach (var e in PunctuationDictionary)
            {
                builder.Replace(e.Key, e.Value);
            }

            var result = QuotePairsProcessor.Process(builder.ToString());

            return result.TrimWholeString();
        }
    }
}
