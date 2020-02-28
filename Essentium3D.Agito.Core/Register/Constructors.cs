using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core
{
    public partial class Register
    {
        public Register(string code)
        {
            ConvertCodeToRegisterData(code);
        }

        public Register(string name, string code)
        {
            Name = name;
            ConvertCodeToRegisterData(code);
        }

        public Register(string controllerPort, string arrayType, int index)
        {
            ControllerPort = controllerPort;
            ArrayType = arrayType;
            Index = index;
        }
        public Register(string name, string controllerPort, string arrayType, int index)
        {
            Name = name;
            ControllerPort = controllerPort;
            ArrayType = arrayType;
            Index = index;
        }
    }
}
