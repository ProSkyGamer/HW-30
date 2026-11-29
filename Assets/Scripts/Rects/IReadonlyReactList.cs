#region

using System;
using System.Collections.Generic;

#endregion

namespace Rects
{
    public interface IReadonlyReactList<T>
    {
        public event Action Updated;

        public IReadOnlyList<T> Value { get; }

        public int Count { get; }
    }
}