using System;

namespace Essentium3D.Agito.ErrorHandler
{
    public class AgitoException : Exception
    {
        //public const uint AGITO_ERROR_CODE = 10000;

        public uint ErrorCode { get; set; }
        public AgitoException() : base() { }

        public AgitoException(AgitoWrapperErrorCodes agitoErrorCode, string message) : base($"{GetMessage(agitoErrorCode)}:\n {message}") { }
        public AgitoException(AgitoWrapperErrorCodes agitoErrorCode, Exception innerException) : base(GetMessage(agitoErrorCode), innerException) { }
        public AgitoException(AgitoWrapperErrorCodes agitoErrorCode, string message, Exception innerException) : base($"{GetMessage(agitoErrorCode)}:\n {message}", innerException) { }

        /// <summary>
        /// Convert from <paramref name="type"/> to string
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static string GetMessage(AgitoWrapperErrorCodes type)
        {
            return $"{type}";
            /*
            switch (type)
            {
                case AgitoWrapperErrorCodes.AXES_CONNECTION_ERROR:
                    return $"Sucedio un error al buscar la/s {type}/s";

                case AgitoWrapperErrorCodes.AXES_ERRORS:
                    return $"Sucedio un error al buscar lo/s {type}/s";

                case AgitoWrapperErrorCodes.CONNECTION_ERROR:
                    return $"Sucedio un error al buscar la/s {type}/es";


            }

            return $"Unknown TypeOfService: {type}";
            */
        }
    }
}
