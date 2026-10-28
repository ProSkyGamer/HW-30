#region

using System;
using System.Collections.Generic;

#endregion

namespace Rects
{
    public class ObservableDict<TKey, TValue> where TValue : IEquatable<TValue>
    {
        private readonly Dictionary<TKey, TValue> _dictionary;
        private readonly Dictionary<TKey, Action<TValue>> _actionsOnChange;

        public IEnumerable<TKey> Keys => _dictionary.Keys;

        public ObservableDict()
        {
            _dictionary = new();
            _actionsOnChange = new();
        }

        public ObservableDict(Dictionary<TKey, TValue> initialValue)
        {
            _dictionary = new(initialValue);
            _actionsOnChange = new();
        }

        public TValue this[TKey key]
        {
            get => _dictionary.TryGetValue(key, out TValue value) ? value : default(TValue);
            set
            {
                if (_dictionary.TryGetValue(key, out TValue oldValue) && oldValue.Equals(value))
                    return;

                if (_dictionary.TryAdd(key, value) == false)
                    _dictionary[key] = value;

                if (_actionsOnChange.TryGetValue(key, out Action<TValue> action))
                    action(value);
            }
        }

        public void Subscribe(TKey key, Action<TValue> action)
        {
            if (_actionsOnChange.TryAdd(key, action) == false)
                _actionsOnChange[key] += action;
        }

        public void Unsubscribe(TKey key, Action<TValue> action)
        {
            if (_actionsOnChange.TryGetValue(key, out Action<TValue> savedAction) == false)
                return;

            savedAction -= action;

            if (savedAction == null)
                _actionsOnChange.Remove(key);
            else
                _actionsOnChange[key] = savedAction;
        }
    }
}