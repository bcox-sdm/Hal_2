using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Support.Extensions
{
    public static class ModelExtensions
    {
        public static bool ToLogicalState(this DigitalState state)
        {
            return DigitalHardwareBase.ToLogicalState(state);
        }

        public static DigitalState ToDigitalState(this bool state)
        {
            return DigitalHardwareBase.FromLogicalState(state);
        }
    }
}
