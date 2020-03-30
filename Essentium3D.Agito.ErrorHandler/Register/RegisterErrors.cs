using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.ErrorHandler.Register
{
    public static class RegisterErrors
    {
        

        public static readonly Dictionary<REGISTER_ERRORS, string> ErrorDictionary = new Dictionary<REGISTER_ERRORS, string>()
        {
            {REGISTER_ERRORS.NO_FAULT, "No fault has occurred"},
            {REGISTER_ERRORS.NOT_FOUND, "Register not found"},
            {REGISTER_ERRORS.ARRAY_TYPE_NOT_FOUND, "Array Type do not match Agito registers types"}
        };
    }

    public enum REGISTER_ERRORS
    {
        NO_FAULT = 0,
        NOT_FOUND = 1,
        ARRAY_TYPE_NOT_FOUND = 2
    }
}
