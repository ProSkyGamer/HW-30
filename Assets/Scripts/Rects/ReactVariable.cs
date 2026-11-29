#region

using System;
using System.Collections.Generic;

#endregion

namespace Rects
{
    public class ReactVariable<T> : IReadonlyReactVariable<T>
    {
        public event Action<T> Changed;

        private T _value;

        public ReactVariable(T initialValue)
        {
            _value = initialValue;
        }

        public ReactVariable()
        {
            _value = default(T);
        }

        public T Value
        {
            get => _value;
            set
            {
                if (EqualityComparer<T>.Default.Equals(value, _value))
                    return;

                _value = value;
                Changed?.Invoke(_value);
            }
        }
    }
}