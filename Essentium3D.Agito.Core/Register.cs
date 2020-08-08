using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Essentium3D.Agito.Domain;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// Class <c>Register</c> is used to facilitate the access to Agito Controller registers by name.
    /// </summary>
    public partial class Register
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
        public string ControllerPort { get; set; }

        /// <summary>
        /// Indicates if the register is stored in the controller memory (<code> ArrayType.GenData </code>) or one in the port/axis memory (<code> ArrayType.UserParam </code>). 
        /// </summary>
        public ArrayType ArrayType { get; set; }

        /// <summary>
        /// Register number on memory of controller (<code> ArrayType.GenData </code>) or port/axis (<code> ArrayType.UserParam </code>).
        /// </summary>
        public int Index { get; set; }
    }
}
