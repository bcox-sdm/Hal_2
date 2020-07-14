using System;
using System.Collections.Generic;

namespace Essentium3D.Agito.ErrorHandler.Axis
{
    
    public class AxisException : AgitoException
    {
        /*
        /// <summary>
        /// Errors related to AAaxis are assigned to 10000 + code_val returned from *ConFlt
        /// </summary>

        public AxisException(uint errorCode) : base()
        {
            ErrorCode =  errorCode;
        }

        public AxisException(uint errorCode, string message) : base(message)
        {
            ErrorCode = errorCode;
        }

        public AxisException(uint errorCode, string message, Exception inner) : base(message, inner)
        {
            ErrorCode = errorCode;
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(Message))
                return AgitoAxisErrors.Error[ErrorCode];
            else
                return $"\nAxis Exception Message: {AgitoAxisErrors.Error[ErrorCode]} \nBase Exception Message: {Message}";
        }
        */

    }
}
