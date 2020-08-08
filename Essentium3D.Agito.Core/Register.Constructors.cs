using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;

namespace Essentium3D.Agito.Domain
{
    public partial class Register
    {
        /// <summary>
        /// Initialize using an Agito Register
        /// </summary>
        /// <param name="code"> Example: CUserParam[100], AGenData[100] </param>
        public Register(string code)
        {
            GetRegisterParametersFromCode(code);
        }

        /// <summary>
        /// Initialize using an Agito Register and a name
        /// </summary>
        /// <param name="name"> Example: MyRegister </param>
        /// <param name="code"> Example: CUserParam[100], AGenData[100] </param>
        public Register(string name, string code)
        {
            Name = name;
            GetRegisterParametersFromCode(code);
        }

        /// <summary>
        /// Initialize by defining Controller Port, Array Type and Index
        /// </summary>
        /// <param name="controllerPort"> A,B,C,D; Use any for GenData</param>
        /// <param name="arrayType"> UserParam or GenData </param>
        /// <param name="index"> For GenData 1-999, For UserParam 1-50 </param>
        public Register(string controllerPort, ArrayType arrayType, int index)
        {
            ControllerPort = controllerPort;
            ArrayType = arrayType;
            Index = index;
        }

        /// <summary>
        /// <summary>
        /// Initialize by defining Register name, Controller Port, Array Type and Index
        /// </summary>
        /// <param name="name"> Example: MyRegister </param>
        /// <param name="controllerPort"> A,B,C,D; Use any for GenData</param>
        /// <param name="arrayType"> UserParam or GenData </param>
        /// <param name="index"> For GenData 1-999, For UserParam 1-50 </param>
        public Register(string name, string controllerPort, ArrayType arrayType, int index)
        {
            Name = name;
            ControllerPort = controllerPort;
            ArrayType = arrayType;
            Index = index;
        }
    }
}
