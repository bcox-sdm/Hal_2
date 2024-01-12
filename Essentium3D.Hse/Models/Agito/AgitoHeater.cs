using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Support.Extensions;
using Essentium3D.Support.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.Hse.Models.Agito
{
    public class AgitoHeater : Axis, IHeater
    {
        public Messenger CncMessenger { get; set; }

        #region Registers

        public List<Register> Registers { get; set; }
        public Register Reg_TemperatureReference { get; set; }
        public Register Reg_Temperature { get; set; }
        public Register Reg_AboveTemperature { get; set; }
        public Register Reg_MaxLimit { get; set; }
        public Register Reg_MinLimit { get; set; }
        public Register Reg_Kp { get; set; }
        public Register Reg_Ki { get; set; }
        public Register Reg_Kd { get; set; }
        public Register Reg_FFW { get; set; }
        public Register Reg_TemperatureSetFlag { get; set; }
        #endregion Registers

        public new bool Enable
        {
            get => IsEnabled;
            set
            {
                if (value)
                    Enable();
                else
                    Disable();
            }
        }

        public double Setpoint
        {
            get => CncMessenger.GetRegister<int>(Reg_TemperatureReference.ToString()) * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER;
            set
            {
                CncMessenger.SetRegister(Reg_TemperatureReference.ToString(),
                    (int)(value * AuxiliaryConstants.C_TO_MILLI_C_MULTIPLIER));
                CncMessenger.SetRegister(Reg_TemperatureSetFlag.ToString(), 1);
            }
        }

        public double Temperature => CncMessenger.GetRegister<int>(Reg_Temperature.ToString()) * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER;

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


        public AgitoHeater(AxisConfiguration configuration, Messenger axisMessenger) : base(configuration, axisMessenger)
        {
            CncMessenger = axisMessenger;
            Registers = new List<Register>();
            ConFltMaskList = new List<ConFlt> { ConFlt.POS_ERROR_LIMIT, ConFlt.VEL_ERROR_LIMIT };
        }

        public AgitoHeater(AxisConfiguration configuration, Messenger axisMessenger, Messenger cncMessenger) : this(configuration, axisMessenger)
        {
            CncMessenger = cncMessenger;
        }

    }
}
