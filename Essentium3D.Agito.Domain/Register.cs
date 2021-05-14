using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler.Register;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// Class <c>Register</c> is used to facilitate the access to Agito Controller registers by name.
    /// </summary>
    public class Register
    {

        /// <summary>
        /// Regex Pattern used to extract ControllerPort, ArrayType, Index
        /// </summary>
        private string pattern = @"\[(.*?)\]";

        /// <summary>
        /// Tag used to identify register
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// If <code>Register.ArrayType ==  ArrayType.UserParam</code> this value indicates the port/axis that stores this register.
        /// </summary>
        public PortId PortId { get; set; }

        /// <summary>
        /// Indicates if the register is stored in the controller memory (<code> ArrayType.GenData </code>) or one in the port/axis memory (<code> ArrayType.UserParam </code>). 
        /// </summary>
        public ArrayType ArrayType { get; set; }

        /// <summary>
        /// Register number on memory of controller (<code> ArrayType.GenData </code>) or port/axis (<code> ArrayType.UserParam </code>).
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// Initialize using an Agito Register
        /// </summary>
        /// <param name="code"> Example: CUserParam[100], AGenData[100] </param>
        /// 

        ///
        public string Mnemonic => $"{System.Enum.GetName(typeof(ArrayType), ArrayType)}[{Index}]";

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
        public Register(PortId controllerPort, ArrayType arrayType, int index)
        {
            PortId = controllerPort;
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
        public Register(string name, PortId controllerPort, ArrayType arrayType, int index)
        {
            Name = name;
            PortId = controllerPort;
            ArrayType = arrayType;
            Index = index;
        }

        /// <summary>
        /// Convert to String using the format = {ControllerPort}{ArrayType}[{Index}]
        /// </summary>
        /// <returns></returns>
        public override string ToString() => $"{PortId}{Mnemonic}";

        /// <summary>
        /// Extract register parameters from Agito CAN message
        /// </summary>
        /// <param name="code"> Example CUserParam[100], AGenData[300]</param>
        private void GetRegisterParametersFromCode(string code)
        {
            _ = Enum.TryParse<PortId>(code[0].ToString(),
                              result: out PortId id);
            PortId = id;
            var arrayTypeTag = code.Substring(1, code.IndexOf("[") - 1);
            switch (arrayTypeTag)
            {
                case "UserParam":
                    ArrayType = ArrayType.UserParam;
                    break;
                case "GenData":
                    ArrayType = ArrayType.GenData;
                    break;
                default:
                    throw new RegisterException(REGISTER_ERRORS.ARRAY_TYPE_NOT_FOUND, $"ArrayType = {arrayTypeTag}");
            }
            Index = GetIndexFromCode(code);

        }

        /// <summary>
        /// Returns the index for a given code
        /// </summary>
        /// <param name="code"> Example CUserParam[100], AGenData[300]</param>
        /// <returns></returns>
        private int GetIndexFromCode(string code)
        {
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
            Match match = regex.Match(code);
            return int.Parse(match.Value.Substring(1, match.Value.Length - 2));
        }
    }
}
