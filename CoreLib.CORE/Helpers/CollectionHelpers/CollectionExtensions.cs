#region

using System;
using System.Collections.Generic;
using System.Linq;
using CoreLib.CORE.Resources;
using CoreLib.CORE.Types;

#endregion

namespace CoreLib.CORE.Helpers.CollectionHelpers
{
    public static class CollectionExtensions
    {
        /// <summary>
        /// Appends a value or values to the end of the collection
        /// </summary>
        /// <param name="enumerable">The sequence to append objects to</param>
        /// <param name="elements">The sequence of objects to be appended</param>
        /// <returns>Filled with value or values from <paramref name="elements"/> sequence <paramref name="enumerable"/></returns>
        /// <exception cref="ArgumentNullException"><paramref name="enumerable"/> or <paramref name="elements"/> is null</exception>
        public static IEnumerable<T> Append<T>(this IEnumerable<T> enumerable, params T[] elements)
        {
            if (enumerable == null)
            {
                throw new ArgumentNullException(nameof(enumerable));
            }

            if (elements == null)
            {
                throw new ArgumentNullException(nameof(elements));
            }

            if (elements.Length < 1)
            {
                return enumerable;
            }

            return enumerable.AppendRange(elements);
        }

        /// <summary>
        /// Appends a sequence of objects to the end of collection
        /// </summary>
        /// <param name="enumerable">The sequence to append objects to</param>
        /// <param name="appendCollection">The sequence of objects to be appended</param>
        /// <returns>Filled with objects from <paramref name="appendCollection"/> sequence <paramref name="enumerable"/></returns>
        /// <exception cref="ArgumentNullException"><paramref name="enumerable"/> or <paramref name="appendCollection"/> is null</exception>
        public static IEnumerable<T> AppendRange<T>(this IEnumerable<T> enumerable, IEnumerable<T> appendCollection)
        {
            if (enumerable == null)
            {
                throw new ArgumentNullException(nameof(enumerable));
            }

            if (appendCollection == null)
            {
                throw new ArgumentNullException(nameof(appendCollection));
            }

            return enumerable.Concat(appendCollection);
        }

        /// <summary>
        /// Adds a value or values to the end of the collection
        /// </summary>
        /// <param name="collection">The sequence to add objects to</param>
        /// <param name="elements">The sequence of objects to be added</param>
        /// <exception cref="ArgumentNullException"><paramref name="collection"/> or <paramref name="elements"/> is null</exception>
        public static void Add<T>(this ICollection<T> collection, params T[] elements)
        {
            if (collection == null)
            {
                throw new ArgumentNullException(nameof(collection));
            }

            if (elements == null)
            {
                throw new ArgumentNullException(nameof(elements));
            }

            if (elements.Length < 1)
            {
                return;
            }

            collection.AddRange(elements);
        }

        /// <summary>
        /// Adds a sequence of objects to the end of collection
        /// </summary>
        /// <param name="collection">The sequence to add objects to</param>
        /// <param name="addCollection">The sequence of objects to be added</param>
        /// <exception cref="ArgumentNullException"><paramref name="collection"/> or <paramref name="addCollection"/> is null</exception>
        public static void AddRange<T>(this ICollection<T> collection, IEnumerable<T> addCollection)
        {
            if (collection == null)
            {
                throw new ArgumentNullException(nameof(collection));
            }

            if (addCollection == null)
            {
                throw new ArgumentNullException(nameof(addCollection));
            }

            foreach (var el in addCollection)
            {
                collection.Add(el);
            }
        }

        /// <summary>
        /// Gets the index of an object of sequence
        /// </summary>
        /// <param name="enumerable">Sequence of objects</param>
        /// <param name="value">Target object</param>
        /// <returns>Index of <paramref name="value"/></returns>
        /// <exception cref="ArgumentNullException"><paramref name="enumerable"/> is null</exception>
        public static int IndexOf<T>(this IEnumerable<T> enumerable, T value)
        {
            if (enumerable == null)
            {
                throw new ArgumentNullException(nameof(enumerable));
            }

            return enumerable.IndexOf(value, null);
        }

        /// <summary>
        /// Gets the index of an object of sequence using the equality comparer
        /// </summary>
        /// <param name="enumerable">Sequence of objects</param>
        /// <param name="value">Target object</param>
        /// <param name="comparer">Equality comparer</param>
        /// <returns>Index of <paramref name="value"/></returns>
        /// <exception cref="ArgumentNullException"><paramref name="enumerable"/> is null</exception>
        public static int IndexOf<T>(this IEnumerable<T> enumerable, T value, IEqualityComparer<T> comparer)
        {
            if (enumerable == null)
            {
                throw new ArgumentNullException(nameof(enumerable));
            }

            comparer ??= EqualityComparer<T>.Default;

            var found = enumerable
                .Select((a, i) => new { a, i })
                .FirstOrDefault(x => comparer.Equals(x.a, value));

            return found?.i ?? -1;
        }

        /// <summary>
        /// Returns a specified number of contiguous elements from the end of a sequence
        /// </summary>
        /// <param name="enumerable">The sequence to return elements from</param>
        /// <param name="length">The number of elements to return</param>
        /// <returns>A sequence that contains the specified number of elements from the end of the input sequence</returns>
        /// <exception cref="ArgumentNullException"><paramref name="enumerable"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is less than 0</exception>
        public static IEnumerable<T> ReverseTake<T>(this IEnumerable<T> enumerable, int length)
        {
            if (enumerable == null)
            {
                throw new ArgumentNullException(nameof(enumerable));
            }

            if (length < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(length),
                    string.Format(
                        ValidationStrings.ValueGreaterThanOrEqualError,
                        nameof(length),
                        0));
            }

#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_0_OR_GREATER
            return enumerable.TakeLast(length);
#else
			var count = enumerable.Count();

            return length >= count ? enumerable : enumerable.Skip(count - length);
#endif
        }

        /// <summary>
        /// Returns a specified page from the target sequence
        /// </summary>
        /// <param name="enumerable">Target sequence</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="pageIndex">Page <b>index</b> (the first page is zero-based)</param>
        /// <returns>A requested page of target sequence</returns>
        /// <exception cref="ArgumentNullException"><paramref name="enumerable"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="pageSize"/> is less than 1, or <paramref name="pageIndex"/> is less than 0</exception>
        public static IEnumerable<T> Page<T>(this IEnumerable<T> enumerable, int pageSize, int pageIndex)
        {
            if (enumerable == null)
            {
                throw new ArgumentNullException(nameof(enumerable));
            }

            if (pageSize < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(pageSize),
                    string.Format(
                        ValidationStrings.ValueGreaterThanError,
                        nameof(pageSize),
                        0));
            }

            if (pageIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(pageIndex),
                    string.Format(
                        ValidationStrings.ValueGreaterThanOrEqualError,
                        nameof(pageIndex),
                        0));
            }

            return enumerable.Skip(pageIndex * pageSize).Take(pageSize);
        }

        /// <summary>
        /// Returns a specified page from the target query
        /// </summary>
        /// <param name="queryable">Target query</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="pageIndex">Page <b>index</b> (the first page is zero-based)</param>
        /// <returns>A requested page of target query</returns>
        /// <exception cref="ArgumentNullException"><paramref name="queryable"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="pageSize"/> is less than 1, or <paramref name="pageIndex"/> is less than 0</exception>
        public static IQueryable<T> Page<T>(this IQueryable<T> queryable, int pageSize, int pageIndex)
        {
            if (queryable == null)
            {
                throw new ArgumentNullException(nameof(queryable));
            }

            if (pageSize < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(pageSize),
                    string.Format(
                        ValidationStrings.ValueGreaterThanError,
                        nameof(pageSize),
                        0));
            }

            if (pageIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(pageIndex),
                    string.Format(
                        ValidationStrings.ValueGreaterThanOrEqualError,
                        nameof(pageIndex),
                        0));
            }

            return queryable.Skip(pageIndex * pageSize).Take(pageSize);
        }

        /// <summary>
        /// Checks if the target sequence has duplicates
        /// </summary>
        /// <param name="enumerable">Target sequence</param>
        /// <param name="comparer">The <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> implementation to use when comparing values or null to use the default <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> implementation of the type. Default value: null</param>
        /// <typeparam name="T">The type of the elements of source</typeparam>
        /// <returns>True if the target sequence has duplicates</returns>
        /// <exception cref="ArgumentNullException"><paramref name="enumerable"/> is null</exception>
        public static bool HasDuplicates<T>(this IEnumerable<T> enumerable, IEqualityComparer<T> comparer = null)
        {
            if (enumerable == null)
            {
                throw new ArgumentNullException(nameof(enumerable));
            }

            var set = new HashSet<T>(comparer);

            return enumerable.Any(item => !set.Add(item));
        }

        /// <summary>
        /// Checks if the target sequence has duplicates
        /// </summary>
        /// <param name="enumerable">Target sequence</param>
        /// <param name="keySelector">A function to extract the key for each element</param>
        /// <param name="comparer">The <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> implementation to use when comparing values or null to use the default <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> implementation of the type. Default value: null</param>
        /// <typeparam name="T">The type of the elements of source</typeparam>
        /// <typeparam name="T2">The type of the key returned by keySelector</typeparam>
        /// <returns>True if the target sequence has duplicates</returns>
        /// <exception cref="ArgumentNullException"><paramref name="enumerable"/> or <paramref name="keySelector"/> is null</exception>
        public static bool HasDuplicates<T, T2>(this IEnumerable<T> enumerable, Func<T, T2> keySelector, IEqualityComparer<T2> comparer = null)
        {
            if (enumerable == null)
            {
                throw new ArgumentNullException(nameof(enumerable));
            }

            if (keySelector == null)
            {
                throw new ArgumentNullException(nameof(keySelector));
            }

            return enumerable.Select(keySelector).HasDuplicates(comparer);
        }

        /// <summary>
        /// Splits the target sequence into slices of the specified length
        /// </summary>
        /// <param name="enumerable">Target sequence</param>
        /// <param name="length">Slice length</param>
        /// <typeparam name="T">The type of the elements of source</typeparam>
        /// <returns>An array of target sequence slices of the specified length</returns>
        /// <exception cref="ArgumentNullException"><paramref name="enumerable"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is less than 1</exception>
        public static T[][] Slice<T>(this IEnumerable<T> enumerable, int length)
        {
            if (enumerable == null)
            {
                throw new ArgumentNullException(nameof(enumerable));
            }

            if (length < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(length),
                    string.Format(
                        ValidationStrings.ValueGreaterThanError,
                        nameof(length),
                        0));
            }

#if NET6_0_OR_GREATER
            return enumerable.Chunk(length).ToArray();
#else
            var i = 0;

            return enumerable.GroupBy(s => i++ / length).Select(g => g.ToArray()).ToArray();
#endif
        }

#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER

        // https://stackoverflow.com/questions/48743165/toarrayasync-throws-the-source-iqueryable-doesnt-implement-iasyncenumerable
        /// <summary>
        /// Returns the target sequence as <see cref="IQueryable{T}"/> that can be queried asynchronously
        /// </summary>
        /// <param name="enumerable">Target sequence</param>
        /// <typeparam name="T">The type of the elements of source</typeparam>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"><paramref name="enumerable"/> is null</exception>
        public static IQueryable<T> AsAsyncQueryable<T>(this IEnumerable<T> enumerable)
        {
            if (enumerable == null)
            {
                throw new ArgumentNullException(nameof(enumerable));
            }

            return new AsyncQueryable<T>(enumerable ?? throw new ArgumentNullException(nameof(enumerable)));
        }

#endif
    }
}
