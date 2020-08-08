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
    public partial class Register
    {
        /// <summary>
        /// Convert to String using the format = {ControllerPort}{ArrayType}[{Index}]
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"{ControllerPort}{System.Enum.GetName(typeof(ArrayType), ArrayType)}[{Index}]";
        }

        /// <summary>
        /// Extract register parameters from Agito CAN message
        /// </summary>
        /// <param name="code"> Example CUserParam[100], AGenData[300]</param>
        private void GetRegisterParametersFromCode(string code)
        {
            ControllerPort = code[0].ToString();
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
