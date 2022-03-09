using System;

namespace Essentium3D.Support.Models
{
    public class ValueChangeEventArgs<T> : EventArgs
    {
        public T Previous { get; }
        public T Current { get; }

        public ValueChangeEventArgs(T lastValue, T currentValue)
        {
            Current = currentValue;
            Previous = lastValue;
        }
    }
}
