using System;

namespace Essentium3D.Agito.ErrorHandler
{
    public class AAException : Exception
    {
        public const uint AACommErrors = 10000;

        public uint ErrorCode { get; set; }
        public AAException() : base() { }
        public AAException(string message) : base(message) { }
        public AAException(string message, Exception innerException) : base(message, innerException) { }
    }
}
