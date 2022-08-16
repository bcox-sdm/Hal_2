using System;

namespace Essentium3D.Hse.Models
{
    public class HseException : Exception
    {
        public HseException()
        {
        }

        public HseException(string message)
            : base(message)
        {
        }

        public HseException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
