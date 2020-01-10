using System;

namespace Essentium3D.Agito.ErrorHandler.Axis
{
    public class AAAxisException : AAException
    {
        /// <summary>
        /// Errors related to AAaxis are assigned to 10000 + code_val returned from *ConFlt
        /// </summary>

        public AAAxisException(uint errorCode_val) : base()
        {
            ErrorCode = AACommErrors + errorCode_val;
        }

        public AAAxisException(uint errorCode_val, string message) : base(message)
        {
            ErrorCode = AACommErrors + errorCode_val;
        }

        public AAAxisException(uint errorCode_val, string message, Exception inner) : base(message, inner)
        {
            ErrorCode = AACommErrors + errorCode_val;
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(Message))
                return AAAxisFault.Error[ErrorCode - AACommErrors];
            else
                return "Axis Exception Message:" + AAAxisFault.Error[ErrorCode - AACommErrors] + "\nBase Exception Message:" + Message;
        }

    }
}
