using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Support.Extensions
{
    public static class MathExtensions
    {
        /// <summary>
        /// Returns x mod y.
        /// </summary>
        public static int Mod(this int x, int y)
        {
            return x % y;
        }
    }
}
