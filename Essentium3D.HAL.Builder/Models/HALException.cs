using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Models
{
    public class HALException : Exception
    {
        public HALException()
        {
        }

        public HALException(string message)
            : base(message)
        {
        }

        public HALException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
