#if !NET6_0_OR_GREATER

#region

using System.Collections.Generic;

#endregion

namespace CoreLib.CORE.Types.Graph
{
    internal class MinPriorityQueue<T>
    {
        private readonly List<HeapItem> _heap = [];

        /// <summary>
        /// Gets the number of elements currently contained in the queue
        /// </summary>
        public int Count => _heap.Count;

        /// <summary>
        /// Adds an element with the specified priority to the queue
        /// </summary>
        /// <param name="element">Element to enqueue</param>
        /// <param name="priority">Priority value</param>
        public void Enqueue(T element, long priority)
        {
            _heap.Add(new HeapItem(element, priority));

            SiftUp(_heap.Count - 1);
        }

        /// <summary>
        /// Removes and returns the element with the lowest priority from the queue
        /// </summary>
        /// <param name="element">When this method returns True, contains the dequeued element; otherwise, the default value</param>
        /// <param name="priority">>When this method returns True, contains the priority of the dequeued element; otherwise, 0</param>
        /// <returns>True if an element was removed; False if the queue is empty</returns>
        public bool TryDequeue(out T element, out long priority)
        {
            if (_heap.Count == 0)
            {
                element = default;
                priority = 0;

                return false;
            }

            var firstItem = _heap[0];

            element = firstItem.Element;
            priority = firstItem.Priority;

            var lastIndex = _heap.Count - 1;
            var lastItem = _heap[lastIndex];

            _heap.RemoveAt(lastIndex);

            if (_heap.Count > 0)
            {
                _heap[0] = lastItem;

                SiftDown(0);
            }

            return true;
        }

        /// <summary>
        /// Restores the min-heap invariant by moving the element at <paramref name="index"/> upward
        /// </summary>
        private void SiftUp(int index)
        {
            var item = _heap[index];

            while (index > 0)
            {
                var parentIndex = (index - 1) / 2;

                if (_heap[parentIndex].Priority <= item.Priority)
                {
                    break;
                }

                _heap[index] = _heap[parentIndex];

                index = parentIndex;
            }

            _heap[index] = item;
        }

        /// <summary>
        /// Restores the min-heap invariant by moving the element at <paramref name="index"/> downward
        /// </summary>
        private void SiftDown(int index)
        {
            var item = _heap[index];

            while (true)
            {
                var left = index * 2 + 1;

                if (left >= _heap.Count)
                {
                    break;
                }

                var right = left + 1;

                var smallest = right < _heap.Count && _heap[right].Priority < _heap[left].Priority
                    ? right
                    : left;

                if (item.Priority <= _heap[smallest].Priority)
                {
                    break;
                }

                _heap[index] = _heap[smallest];

                index = smallest;
            }

            _heap[index] = item;
        }

        private readonly struct HeapItem
        {
            public HeapItem(T element, long priority)
            {
                Element = element;
                Priority = priority;
            }

            public T Element { get; }

            public long Priority { get; }
        }
    }
}

#endif
