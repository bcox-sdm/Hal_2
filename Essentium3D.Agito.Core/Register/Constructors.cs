using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;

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

        public Register(string controllerPort, ArrayType arrayType, int index)
        {
            ControllerPort = controllerPort;
            ArrayType = arrayType;
            Index = index;
        }
        public Register(string name, string controllerPort, ArrayType arrayType, int index)
        {
            Name = name;
            ControllerPort = controllerPort;
            ArrayType = arrayType;
            Index = index;
        }
    }
}
