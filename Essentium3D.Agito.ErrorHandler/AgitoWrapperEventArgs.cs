using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.ErrorHandler
{
    
    public class AgitoWrapperEventArgs : EventArgs
    {
        public readonly AgitoWrapperErrorCodes Code;
        public readonly string Module;

        public AgitoWrapperEventArgs(AgitoWrapperErrorCodes code, string module)
        {
            Code = code;
            Module = module;
        }
    }

}
