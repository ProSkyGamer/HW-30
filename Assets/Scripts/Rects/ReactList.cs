#region

using System;
using System.Collections.Generic;

#endregion

namespace Rects
{
    public class ReactList<T> : IReadonlyReactList<T> where T : IEquatable<T>
    {
        public event Action Updated;

        private readonly List<T> _list;

        public IReadOnlyList<T> Value => _list;

        public int Count => _list.Count;

        public ReactList()
        {
            _list = new();
        }

        public ReactList(List<T> initialList)
        {
            _list = new(initialList);
        }

        public void Add(T element)
        {
            _list.Add(element);

            Updated?.Invoke();
        }

        public void AddRange(IEnumerable<T> elements)
        {
            _list.AddRange(elements);

            Updated?.Invoke();
        }

        public void Remove(T element)
        {
            int initialCount = Count;

            if (_list.Contains(element))
                _list.Remove(element);

            if (initialCount != Count)
                Updated?.Invoke();
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= Count)
                return;

            _list.RemoveAt(index);
        }
    }
}