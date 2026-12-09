using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Infrastructure.Logging
{
    public sealed class RingBuffer<T>
    {
        private readonly T[] _items;
        private readonly object _gate = new();
        private int _head;
        private int _count;

        public RingBuffer(int capacity) => _items = new T[capacity];

        public void Add(T item)
        {
            lock (_gate)
            {
                _items[_head] = item;
                _head = (_head + 1) % _items.Length;
                if (_count < _items.Length) _count++;
            }
        }

        /// <summary>
        /// Снимок содержимого в порядке добавления, от старого к новому.
        /// </summary>
        public IReadOnlyList<T> Snapshot()
        {
            lock (_gate)
            {
                var result = new List<T>(_count);
                var start = (_head - _count + _items.Length) % _items.Length;
                for (int i = 0; i < _count; i++)
                    result.Add(_items[(start + i) % _items.Length]);
                return result;
            }
        }
    }
}
