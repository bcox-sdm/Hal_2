using Essentium3D.Internal.Domain.Error;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Error
{
    public class EssentiumHSE240Exception : EssentiumException
    {
        public EssentiumHSE240Exception(int Code) : base(Code,  string.Empty, GetMessage(Code)) { }
        public EssentiumHSE240Exception(int Code,string Details) : base(Code, Details, GetMessage(Code) ) { }

        private static string GetMessage(int code) { 
            string message = string.Empty;
            message = EssentiumHSE240ErrorList.Errors[code];
            return message;
        }

    }
}
