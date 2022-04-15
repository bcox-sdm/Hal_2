using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.Support.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.HAL.Builder.Models
{
    public class AgitoHeater : Axis, IHeaterHSE
    {
        public List<Register> Registers { get; set; }
        public Messenger CncMessenger { get; set; }

        public Register Reg_TemperatureReference { get; internal set; }
        public Register Reg_Temperature { get; internal set; }
        public Register Reg_AboveTemperature { get; internal set; }

        public Register Reg_MaxLimit { get; internal set; }

        public Register Reg_MinLimit { get; internal set; }
        public Register Reg_Kp { get; set; }
        public Register Reg_Ki { get; set; }
        public Register Reg_Kd { get; set; }
        public Register Reg_FFW { get; set; }
        public Register Reg_TemperatureSetFlag { get; set; }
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
            if (Registers.Count == 0 || Registers.FindAll(reg => reg == null).Any())
            {
                //TODO: Create Exception for product or HAL builder
                throw new Exception("null element on extruder registers");
            }
        }

        /// <summary>
        /// Creates a new <see cref="AgitoHeater"/> using the <see cref="AxisConfiguration.CNCName"/> as the <seealso cref="HSE_HeaterID"/>.
        /// </summary>
        public AgitoHeater(AxisConfiguration configuration, Messenger axisMessenger) : this(configuration, axisMessenger, configuration.CNCName.ParseEnum<HSE_HeaterID>())
        {
            
        }

        public AgitoHeater(AxisConfiguration configuration, Messenger axisMessenger, HSE_HeaterID heaterID) : base(configuration, axisMessenger)
        {
            CncMessenger = axisMessenger;
            Registers = new List<Register>();
            HeaterID = heaterID;
            ConFltMaskList = new List<ConFlt> { ConFlt.POS_ERROR_LIMIT, ConFlt.VEL_ERROR_LIMIT };
        }

        public AgitoHeater(AxisConfiguration configuration, Messenger axisMessenger, Messenger cncMessenger, HSE_HeaterID heaterID) : this(configuration, axisMessenger, heaterID)
        {
            CncMessenger = cncMessenger;
        }

        public void SetTemp(double temp)
        {
            CncMessenger.SetRegister(Reg_TemperatureReference.ToString(),
                (int)(temp * AuxiliaryConstants.C_TO_MILLI_C_MULTIPLIER));
            CncMessenger.SetRegister(Reg_TemperatureSetFlag.ToString(), 1);
        }

        public double GetTemp()
        {
            return CncMessenger.GetRegister<int>(Reg_Temperature.ToString()) * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER;
        }

        public double GetSetPoint()
        {
            return CncMessenger.GetRegister<int>(Reg_TemperatureReference.ToString()) * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER;
        }
    }
}
