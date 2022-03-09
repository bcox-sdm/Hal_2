using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Support.Extensions
{
    public static class StringExtensions
    {
        /// <summary>
        /// Checks if the string is null or empty.
        /// </summary>
        public static bool IsNullOrEmpty<T>(this string value)
        {
            return string.IsNullOrEmpty(value);
        }
    }
}
