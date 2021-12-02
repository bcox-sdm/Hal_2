using Essentium3D.HAL.Builder.Interfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.StateMachine.Extensions
{
    public static class Extensions
    {
        public static bool IsHse240(this IHseBase hseBase)
        {
            if (hseBase is IHse240)
            {
                return true;
            }

            return false;
        }

        public static bool IsHse280(this IHseBase hseBase)
        {
            if (hseBase is IHse280)
            {
                return true;
            }

            return false;
        }
    }
}
