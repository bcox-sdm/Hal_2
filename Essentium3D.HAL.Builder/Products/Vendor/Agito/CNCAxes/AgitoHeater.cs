using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes
{
    public class AgitoHeater : Axis, IHeaterHSE, IHeaterConvertable
    {
        public List<Register> Registers { get;  set; }
        public Messenger CncMessenger { get; set; }

        public Register Reg_TemperatureReference { get; internal set; }
        public Register Reg_Temperature { get; internal set; }
        public Register Reg_AboveTemperature { get; internal set; }

        public Register Reg_MaxLimit { get; internal set; }

        public Register Reg_MinLimit { get; internal set; }
        public Register Reg_Kp { get;  set; }
        public Register Reg_Ki { get;  set; }
        public Register Reg_Kd { get;  set; }
        public Register Reg_FFW { get;  set; }
        public Register Reg_TemperatureSetFlag { get; set;  }
        public double HomePosition { get; set; }


        public HSE_HeaterID HeaterID { get; }

        public void SetRegisters()
        {
            Registers.Add(Reg_TemperatureReference);
            Registers.Add(Reg_Temperature);
            Registers.Add(Reg_AboveTemperature);
            Registers.Add(Reg_MaxLimit);
            Registers.Add(Reg_MinLimit);
            Registers.Add(Reg_Kp);
            Registers.Add(Reg_Ki);
            Registers.Add(Reg_Kd);
            Registers.Add(Reg_FFW);
            Registers.Add(Reg_TemperatureSetFlag);
            if ((Registers.Count == 0) || (Registers.FindAll(reg => reg == null).Any()))
            {
                //TODO: Create Exception for product or HAL builder
                throw new Exception("null element on extruder registers");
            }
        }

        public AgitoHeater(AxisConfiguration configuration, Messenger axisMessenger, HSE_HeaterID heaterID) : base(configuration, axisMessenger)
        {
            Registers = new List<Register>();
            HeaterID = heaterID;
            this.ConFltMaskList = new List<ConFlt> { ConFlt.POS_ERROR_LIMIT, ConFlt.VEL_ERROR_LIMIT };
        }

        public AgitoHeater(AxisConfiguration configuration, Messenger axisMessenger, Messenger cncMessenger, HSE_HeaterID heaterID) : this(configuration, axisMessenger, heaterID)
        {
            this.CncMessenger = cncMessenger;
        }

        public void SetTemp(double temp)
        {
            CncMessenger.SetRegister<int>(Reg_TemperatureReference.ToString(),
                (int) (temp * AuxiliaryConstants.C_TO_milliC_MULTIPLIER));
            CncMessenger.SetRegister(Reg_TemperatureSetFlag.ToString(), 1);
        }

        public double GetTemp()
        {
            return CncMessenger.GetRegister<int>(Reg_Temperature.ToString()) * AuxiliaryConstants.milliC_TO_C_MULTIPLIER;
        }

        public double GetSetPoint()
        {
            return CncMessenger.GetRegister<int>(Reg_TemperatureReference.ToString()) * AuxiliaryConstants.milliC_TO_C_MULTIPLIER;
        }
    }
}
