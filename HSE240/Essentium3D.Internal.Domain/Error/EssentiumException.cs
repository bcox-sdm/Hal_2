using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Error
{
    public class EssentiumException : Exception
    {
        public readonly int ErrorCode;
        public readonly string Details;
        public readonly EssentiumStatusCodes Status;
        public EssentiumException(int errorCode, string details, string message, EssentiumStatusCodes status) : base(message) {
            ErrorCode = errorCode; 
            Details = details;
            Status = status;
        }

        public EssentiumException(int errorCode, string details, string message) : base(message)
        {
            ErrorCode = errorCode;
            Details = details;
            Status = EssentiumStatusCodes.UNKNOWN;
        }

    }
}
