using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Extensions
{
    public static class MachineExtensions
    {
        public static void SetAGenData101<T>(this ProductBase prodBase, int reg, T val)
        {
            prodBase.Controller101.SetRegister<T>($"AGenData[{reg}]", val);
        }

        public static T GetAGenData101<T>(this ProductBase prodBase, int reg)
        {
            return prodBase.Controller101.GetRegister<T>($"AGenData[{reg}]");
        }
    }
}
