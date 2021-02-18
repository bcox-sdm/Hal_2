using System;

namespace Essentium3D.Agito.ErrorHandler
{
    public class AgitoException : Exception
    {
        //public const uint AGITO_ERROR_CODE = 10000;

        public uint ErrorCode { get; set; }
        public AgitoException() : base() { }

        public AgitoException(AgitoWrapperErrorCodes agitoErrorCode, string message) : base($"{agitoErrorCode}:\n {message}") { }
        public AgitoException(AgitoWrapperErrorCodes agitoErrorCode, Exception innerException) : base($"{agitoErrorCode}", innerException) { }
        public AgitoException(AgitoWrapperErrorCodes agitoErrorCode, string message, Exception innerException) : base($"{agitoErrorCode}:\n {message}", innerException) { }

    }
}
