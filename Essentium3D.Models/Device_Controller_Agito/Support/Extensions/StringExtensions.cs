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
        public static bool IsNullOrEmpty(this string value)
        {
            return string.IsNullOrEmpty(value);
        }

        /// <summary>
        /// Converts a string value to the corresponding enum value.
        /// </summary>
        public static T ParseEnum<T>(this string source) //where T : new()
        {
            try
            {
                return (T)Enum.Parse(typeof(T), source);
            }
            catch
            {
                return default(T);
            }
        }
    }
}
