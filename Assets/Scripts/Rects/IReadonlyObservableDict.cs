#region

using System;
using System.Collections.Generic;

#endregion

namespace Rects
{
    public interface IReadonlyObservableDict<TKey, TValue>
    {
        public IEnumerable<TKey> Keys { get; }

        public TValue this[TKey key] { get; }

        public void Subscribe(TKey key, Action<TKey, TValue> action);

        public void Unsubscribe(TKey key, Action<TKey, TValue> action);
    }
}