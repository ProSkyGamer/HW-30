#region

using System;

#endregion

namespace Rects
{
    public interface IReadonlyReactVariable<T>
    {
        public event Action<T> Changed;

        public T Value { get; }
    }
}