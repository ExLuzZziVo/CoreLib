#region

using System.Collections.Generic;
using System.Text;
using CoreLib.CORE.Helpers.StringHelpers;

#endregion

internal static class QuotePairsProcessor
{
    internal static string Process(string input)
    {
        if (input.IsNullOrEmptyOrWhiteSpace())
        {
            return string.Empty;
        }

        return new Processor(input).Execute();
    }

    private sealed class Frame
    {
        public Frame(char quote)
        {
            Quote = quote;
        }

        public char Quote { get; }

        public StringBuilder Content { get; } = new();
    }

    private sealed class Processor
    {
        private readonly StringBuilder _root;
        private readonly List<Frame> _stack;
        private readonly string _text;

        internal Processor(string text)
        {
            _text = text;
            _root = new StringBuilder(text.Length);
            _stack = [];
        }

        internal string Execute()
        {
            for (var i = 0; i < _text.Length; i++)
            {
                var ch = _text[i];

                // Before a line break or a tab character, close only those quotes for which no corresponding closing pair can be found later on
                if (IsLineBoundary(ch))
                {
                    AutoCloseAtBoundary(i + 1);
                }

                if (IsQuote(_text, i))
                {
                    ProcessQuote(ch, i);
                }
                else
                {
                    Append(ch);

                    // Sentence-ending chars close any unclosed quotes, provided there is no matching closing quote later on
                    if (IsSentenceEnd(ch))
                    {
                        AutoCloseAtBoundary(i + 1);
                    }
                }
            }

            // Close any remaining unclosed quotes at the end of the string
            while (_stack.Count > 0)
            {
                CloseTop();
            }

            return _root.ToString();
        }

        /// <summary>
        /// Processes an encountered quote
        /// </summary>
        private void ProcessQuote(char quote, int index)
        {
            // Closes pairs of quotes of a different type
            while (_stack.Count > 0 &&
                   Peek().Quote != quote)
            {
                // If a closing quote is found, the current quote may belong to a nested pair
                if (HasFutureClosingQuote(Peek().Quote, index + 1))
                {
                    break;
                }

                // No closing quote expected — closing the pair
                CloseTop();
            }

            // If the top of the stack contains the same type of quote, we determine whether the current quote forms a new nested pair or closes the existing one
            if (_stack.Count > 0 &&
                Peek().Quote == quote)
            {
                if (IsNestedOpeningQuote(quote, index))
                {
                    Push(quote);
                }
                else
                {
                    CloseTop();
                }
            }
            else
            {
                Push(quote);
            }
        }

        /// <summary>
        /// Determines whether a quote should be considered as opening a nested pair of the same type
        /// </summary>
        private bool IsNestedOpeningQuote(char quote, int index)
        {
            if (!HasFutureClosingQuote(quote, index + 1))
            {
                return false;
            }

            var previousChar = index > 0
                ? _text[index - 1]
                : '\0';

            var nextChar = index + 1 < _text.Length
                ? _text[index + 1]
                : '\0';

            var isPreviousCharValid =
                index == 0 ||
                char.IsWhiteSpace(previousChar) ||
                IsQuote(_text, index - 1);

            var isNextCharValid =
                index + 1 < _text.Length &&
                !char.IsWhiteSpace(nextChar) &&
                !IsQuote(_text, index + 1) &&
                !IsSentenceEnd(nextChar);

            return isPreviousCharValid && isNextCharValid;
        }

        /// <summary>
        /// Searches, after the specified position, for a quote of the same type that, based on a heuristic, could close an open pair
        /// </summary>
        private bool HasFutureClosingQuote(char quote, int startIndex)
        {
            for (var i = startIndex; i < _text.Length; i++)
            {
                if (_text[i] != quote || !IsQuote(_text, i))
                {
                    continue;
                }

                var previousChar = i > 0
                    ? _text[i - 1]
                    : '\0';

                var nextChar = i + 1 < _text.Length
                    ? _text[i + 1]
                    : '\0';

                var hasContentBefore =
                    i > 0 &&
                    !char.IsWhiteSpace(previousChar);

                var isFollowedByBoundary =
                    i + 1 >= _text.Length ||
                    char.IsWhiteSpace(nextChar) ||
                    IsSentenceEnd(nextChar) ||
                    IsQuote(_text, i + 1);

                if (hasContentBefore || isFollowedByBoundary)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Closes open pairs for which no further closing quote is expected beyond the boundary
        /// </summary>
        private void AutoCloseAtBoundary(int nextIndex)
        {
            while (_stack.Count > 0)
            {
                if (HasFutureClosingQuote(Peek().Quote, nextIndex))
                {
                    break;
                }

                CloseTop();
            }
        }

        /// <summary>
        /// Opens a new pair of quotes
        /// </summary>
        private void Push(char quote)
        {
            _stack.Add(new Frame(quote));
        }

        /// <summary>
        /// Returns the frame of the topmost open pair without removing it from the stack
        /// </summary>
        private Frame Peek()
        {
            return _stack[_stack.Count - 1];
        }

        /// <summary>
        /// Closes the top pair of quotes from the stack and adds its contents to the parent buffer
        /// </summary>
        private void CloseTop()
        {
            var frame = Peek();
            _stack.RemoveAt(_stack.Count - 1);

            var startIndex = 0;
            var endIndex = frame.Content.Length - 1;

            // Trim content
            while (startIndex <= endIndex &&
                   char.IsWhiteSpace(frame.Content[startIndex]))
            {
                startIndex++;
            }

            while (endIndex >= startIndex &&
                   char.IsWhiteSpace(frame.Content[endIndex]))
            {
                endIndex--;
            }

            //

            // Remove empty string with quotes
            if (startIndex > endIndex)
            {
                return;
            }

            //

            var target = _stack.Count > 0
                ? Peek().Content
                : _root;

            EnsureSpaceBefore(target);

            target
                .Append(frame.Quote)
                .Append(frame.Content.ToString(startIndex, endIndex - startIndex + 1))
                .Append(frame.Quote);
        }

        /// <summary>
        /// Adds a char to the currently open pair, or to the root result if no pairs are open
        /// </summary>
        private void Append(char value)
        {
            if (_stack.Count > 0)
            {
                Peek().Content.Append(value);
            }
            else
            {
                _root.Append(value);
            }
        }

        /// <summary>
        /// Checks whether there is a whitespace before the opening quote. If not, it adds one
        /// </summary>
        private static void EnsureSpaceBefore(StringBuilder target)
        {
            if (target.Length > 0 &&
                !char.IsWhiteSpace(target[target.Length - 1]))
            {
                target.Append(' ');
            }
        }

        private static bool IsApostrophe(string text, int index)
        {
            if (text[index] != '\'')
            {
                return false;
            }

            return index > 0 &&
                   index + 1 < text.Length &&
                   char.IsLetterOrDigit(text[index - 1]) &&
                   char.IsLetterOrDigit(text[index + 1]);
        }

        private static bool IsQuote(string text, int index)
        {
            var value = text[index];

            if (value is '"' or '`')
            {
                return true;
            }

            if (value == '\'')
            {
                return !IsApostrophe(text, index);
            }

            return false;
        }

        private static bool IsLineBoundary(char value)
        {
            return value is '\n' or '\r' or '\t';
        }

        private static bool IsSentenceEnd(char value)
        {
            return value is '.' or '!' or '?';
        }
    }
}
