#region

using System;
using System.Collections.Generic;
using CoreLib.CORE.Helpers.StringHelpers;
using CoreLib.CORE.Resources;

#endregion

namespace CoreLib.CORE.Types.Graph
{
    public class Edge<T>: IEquatable<Edge<T>>
    {
        /// <summary>
        /// Represents a weighted directed or undirected edge connecting two distinct <see cref="Node{T}"/> instances
        /// </summary>
        /// <param name="source">Source node</param>
        /// <param name="target">Target node</param>
        /// <param name="isDirected">True for a directed edge</param>
        /// <param name="label">Optional label. Empty or whitespace-only values are normalized to null</param>
        /// <param name="weight">Positive weight used by shortest-path algorithms. Default value: 1</param>
        /// <exception cref="ArgumentNullException"><paramref name="source"/> or <paramref name="target"/> is null</exception>
        /// <exception cref="ArgumentException"><paramref name="target"/> is equal to <paramref name="source"/></exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="weight"/> is less than 1</exception>
        public Edge(Node<T> source, Node<T> target, bool isDirected = false, string label = null, int weight = 1)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            if (source == target)
            {
                throw new ArgumentException("The target is the same as the source.", nameof(target));
            }

            if (weight < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(weight), string.Format(
                    ValidationStrings.ValueGreaterThanError,
                    nameof(weight), 0));
            }

            Source = source;
            Target = target;
            IsDirected = isDirected;
            Label = label.SetNullOrTrimWholeString();
            Weight = weight;
        }

        /// <summary>
        /// Source node
        /// </summary>
        public Node<T> Source { get; }

        /// <summary>
        /// Target node
        /// </summary>
        public Node<T> Target { get; }

        /// <summary>
        /// Optional label
        /// </summary>
        public string Label { get; }

        /// <summary>
        /// Value indicating whether the edge is directed
        /// </summary>
        public bool IsDirected { get; }

        /// <summary>
        /// Weight of the edge
        /// </summary>
        public int Weight { get; }

        public override string ToString()
        {
            var arrowPart = IsDirected ? "->" : "<->";
            var labelPart = Label == null ? string.Empty : $" ({Label})";
            var weightPart = Weight == 1 ? string.Empty : $" [w={Weight}]";

            return $"{Source} {arrowPart} {Target}{labelPart}{weightPart}";
        }

        public bool Equals(Edge<T> other)
        {
            if (other is null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            if (IsDirected != other.IsDirected)
            {
                return false;
            }

            return IsDirected
                ? Source.Equals(other.Source) && Target.Equals(other.Target)
                : (Source.Equals(other.Source) && Target.Equals(other.Target)) ||
                  (Source.Equals(other.Target) && Target.Equals(other.Source));
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as Edge<T>);
        }

        public override int GetHashCode()
        {
            var sourceHashCode = Source.GetHashCode();
            var targetHashCode = Target.GetHashCode();

            if (!IsDirected && sourceHashCode > targetHashCode)
            {
                (sourceHashCode, targetHashCode) = (targetHashCode, sourceHashCode);
            }

#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
            return HashCode.Combine(sourceHashCode, targetHashCode, IsDirected);
#else
            return (sourceHashCode, targetHashCode, IsDirected).GetHashCode();
#endif
        }

        public static bool operator ==(Edge<T> a, Edge<T> b)
        {
            return EqualityComparer<Edge<T>>.Default.Equals(a, b);
        }

        public static bool operator !=(Edge<T> a, Edge<T> b)
        {
            return !(a == b);
        }
    }
}
