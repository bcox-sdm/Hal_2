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
        private string pattern = @"\[(.*?)\]";
        public string Name { get; set; }
        public string ControllerPort { get; set; }
        public string ArrayType { get; set; }
        public int Index { get; set; }
    }
}
