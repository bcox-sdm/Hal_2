using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
namespace Essentium3D.Agito.Core
{
    public partial class Register
    {
        public override string ToString()
        {
            return $"{ControllerPort}{ArrayType}[{Index}]";
        }

        public string Code { get { return $"{ArrayType}[{Index}]"; } }

        private void ConvertCodeToRegisterData(string code)
        {
            ControllerPort = code[0].ToString();
            ArrayType = code.Substring(1, code.IndexOf("[") - 1);
            Index = GetRegisterIndex(code);

        }

        private int GetRegisterIndex(string code)
        {
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
            Match match = regex.Match(code);
            return int.Parse(match.Value.Substring(1, match.Value.Length - 2));
        }
    }
}
