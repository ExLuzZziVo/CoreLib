#region

using System;
using System.Collections.Generic;
using CoreLib.CORE.Helpers.StringHelpers;

#endregion

namespace CoreLib.CORE.Types.Graph
{
    public class Node<T>: IEquatable<Node<T>>
    {
        /// <summary>
        /// Represents a graph node that holds associated data and is uniquely identified by its <see cref="Label"/>
        /// </summary>
        /// <param name="data">Data payload associated with the node</param>
        /// <param name="label">Unique label identifying the node</param>
        /// <exception cref="ArgumentNullException"><paramref name="data"/> is null, or <paramref name="label"/> is null, empty, or whitespace</exception>
        public Node(T data, string label)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            if (label.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(label));
            }

            Data = data;
            Label = label;
        }

        /// <summary>
        /// Data payload associated with the node
        /// </summary>
        public T Data { get; }

        /// <summary>
        /// Unique label identifying the node
        /// </summary>
        public string Label { get; }

        public override string ToString()
        {
            return Label;
        }

        public bool Equals(Node<T> other)
        {
            if (other is null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return string.Equals(Label, other.Label, StringComparison.Ordinal);
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as Node<T>);
        }

        public override int GetHashCode()
        {
            return Label.GetHashCode();
        }

        public static bool operator ==(Node<T> a, Node<T> b)
        {
            return EqualityComparer<Node<T>>.Default.Equals(a, b);
        }

        public static bool operator !=(Node<T> a, Node<T> b)
        {
            return !(a == b);
        }
    }
}
