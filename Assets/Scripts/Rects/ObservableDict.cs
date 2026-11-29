#region

using System;
using System.Collections.Generic;

#endregion

namespace Rects
{
    public class ObservableDict<TKey, TValue> : IReadonlyObservableDict<TKey, TValue> where TValue : IEquatable<TValue>
    {
        private readonly Dictionary<TKey, TValue> _dictionary;
        private readonly Dictionary<TKey, Action<TKey, TValue>> _actionsOnChange;

        public IEnumerable<TKey> Keys => _dictionary.Keys;

        public ObservableDict()
        {
            _dictionary = new Dictionary<TKey, TValue>();
            _actionsOnChange = new Dictionary<TKey, Action<TKey, TValue>>();
        }

        public ObservableDict(Dictionary<TKey, TValue> initialValue)
        {
            _dictionary = new Dictionary<TKey, TValue>(initialValue);
            _actionsOnChange = new Dictionary<TKey, Action<TKey, TValue>>();
        }

        public TValue this[TKey key]
        {
            get => _dictionary.GetValueOrDefault(key);
            set
            {
                if (_dictionary.TryGetValue(key, out TValue oldValue) && oldValue.Equals(value))
                    return;

                if (_dictionary.TryAdd(key, value) == false)
                    _dictionary[key] = value;

                if (_actionsOnChange.TryGetValue(key, out Action<TKey, TValue> action))
                    action?.Invoke(key, value);
            }
        }

        public void Subscribe(TKey key, Action<TKey, TValue> action)
        {
            if (_actionsOnChange.TryAdd(key, action) == false)
                _actionsOnChange[key] += action;
        }

        public void Unsubscribe(TKey key, Action<TKey, TValue> action)
        {
            if (_actionsOnChange.TryGetValue(key, out Action<TKey, TValue> savedAction) == false)
                return;

            savedAction -= action;

            if (savedAction == null)
                _actionsOnChange.Remove(key);
            else
                _actionsOnChange[key] = savedAction;
        }
    }
}