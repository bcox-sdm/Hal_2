using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Messaging;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes
{
    public class Heater : CNCAxis
    {

        public Register TemperatureReference { get; set; } 
        public Register Temperature { get; set; }
        public Register AboveTemperature { get; set; }

        public Register MaxLimit { get; set; }

        public Register MinLimit { get; set; }

        public void SetRegisters()
        {
            Registers.Add(TemperatureReference);
            Registers.Add(Temperature);
            Registers.Add(AboveTemperature);
            Registers.Add(MaxLimit);
            Registers.Add(MinLimit);
        }

    }
}
