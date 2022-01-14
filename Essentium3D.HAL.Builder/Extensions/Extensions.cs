using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Models;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;

namespace Essentium3D.Agito.Domain.Extensions
{
    public static class Extensions
    {
        public static bool IsOutput(this IDigitalIo digitalIo)
        {
            return !digitalIo.IsInput();
        }

        public static bool IsInput(this IDigitalIo digitalIo)
        {
            if (digitalIo is IDigitalInput)
            {
                return true;
            }
            if (digitalIo is IDigitalOutput)
            {
                return false;
            }

            throw new Exception($"Cannot resolve digital IO type.");
        }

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
