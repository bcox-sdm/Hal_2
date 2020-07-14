using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.ErrorHandler.Register
{
    public class RegisterException : Exception
    {
        public REGISTER_ERRORS ErrorCode;
        /// <summary>
        /// Errors related to AAaxis are assigned to 10000 + code_val returned from *ConFlt
        /// </summary>

        public RegisterException(REGISTER_ERRORS errorCode) : base()
        {
            ErrorCode = errorCode;
        }

        public RegisterException(REGISTER_ERRORS errorCode, string message) : base(message)
        {
            ErrorCode = errorCode;
        }

        public RegisterException(REGISTER_ERRORS errorCode, string message, Exception inner) : base(message, inner)
        {
            ErrorCode = errorCode;
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(Message))
                return RegisterErrors.ErrorDictionary[(REGISTER_ERRORS)ErrorCode];
            else
                return $"\nAxis Exception Message: {RegisterErrors.ErrorDictionary[(REGISTER_ERRORS)ErrorCode]} \nBase Exception Message: {Message} \n {StackTrace}";
        }
        

    }
}
