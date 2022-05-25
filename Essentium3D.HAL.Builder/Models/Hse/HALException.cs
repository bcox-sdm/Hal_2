using System;

namespace Essentium3D.Hse.Models
{
    public class HALException : Exception
    {
        public HALException()
        {
        }

        public HALException(string message)
            : base(message)
        {
        }

        public HALException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
