using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Models;
using Essentium3D.HAL.Builder.Interfaces;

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
    }
}
