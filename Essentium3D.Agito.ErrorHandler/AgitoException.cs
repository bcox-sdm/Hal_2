using System;

namespace Essentium3D.Agito.ErrorHandler
{
    public class AgitoException : Exception
    {
        public const uint AGITO_ERROR_CODE = 10000;

        public uint ErrorCode { get; set; }
        public AgitoException() : base() { }
        public AgitoException(string message) : base(message) { }
        public AgitoException(string message, Exception innerException) : base(message, innerException) { }
    }
}
