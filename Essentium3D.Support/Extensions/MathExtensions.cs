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

        public static int ToInt(this bool value)
        {
            return value ? 1 : 0;
        }

        public static bool ToLogical(this double value)
        {
            if (value == 0)
            {
                return false;
            }
            if (value == 1)
            {
                return true;
            }

            throw new ArgumentOutOfRangeException($"Value must be exactly 0 or 1.");
        }

        public static bool ToLogical(this int value)
        {
            if (value == 0)
            {
                return false;
            }
            if (value == 1)
            {
                return true;
            }

            throw new ArgumentOutOfRangeException($"Value must be exactly 0 or 1.");
        }

        public static double Clamp(this double value, double min, double max)
        {
            if (value > max)
            {
                return max;
            }
            if (value < min)
            {
                return min;
            }

            return value;
        }
    }
}
