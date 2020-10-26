using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.Agito.Core;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes
{
    public class Heater : Axis, IHeaterHSE, IHeaterConvertable
    {
        public List<Register> Registers { get; set; }
        public Messenger CncMessenger { get; set; }

        public Register Reg_TemperatureReference { get; set; }
        public Register Reg_Temperature { get; set; }
        public Register Reg_AboveTemperature { get; set; }

        public Register Reg_MaxLimit { get; set; }

        public Register Reg_MinLimit { get; set; }

        public HSE_HeaterID HeaterID { get; }

        public void SetRegisters()
        {
            Registers.Add(Reg_TemperatureReference);
            Registers.Add(Reg_Temperature);
            Registers.Add(Reg_AboveTemperature);
            Registers.Add(Reg_MaxLimit);
            Registers.Add(Reg_MinLimit);
            if ((Registers.Count == 0) || (Registers.FindAll(reg => reg == null).Any()))
            {
                //TODO: Create Exception for product or HAL builder
                throw new Exception("null element on extruder registers");
            }
        }

        public Heater(AxisConfiguration configuration, Messenger axisMessenger, HSE_HeaterID heaterID) : base(configuration, axisMessenger)
        {
            Registers = new List<Register>();
            HeaterID = heaterID;
            this.ConFltMaskList = new List<ConFlt> { ConFlt.POS_ERROR_LIMIT, ConFlt.VEL_ERROR_LIMIT };
        }

        public Heater(AxisConfiguration configuration, Messenger axisMessenger, Messenger cncMessenger, HSE_HeaterID heaterID) : this(configuration, axisMessenger, heaterID)
        {
            this.CncMessenger = cncMessenger;
        }
    }
}
