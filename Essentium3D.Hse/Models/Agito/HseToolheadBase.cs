using Common.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Support.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.Hse.Models.Agito
{
    public abstract class HseToolheadBase : ToolheadBase, IHsehead
    {
        public IHeater Heater => _heater;
        public IPulseWidthModulation PartFan { get; set; }
        public IDigitalInput TouchSensor { get; }
        public IDigitalInput HozzleSafetyStatus { get; }
        public IDigitalOutput HozzleSafetyRelayClose { get; set; }
        public IDigitalOutput HozzleSafetyRelayOpen { get; set; }
        public double TriggerDistance { get; set; }
        public double G27_P0_1_Z { get; set; }

        protected AgitoHeater _heater;
        protected AgitoSlowPwm _partFan;

        protected IAnalogInput RTD_101 { get; private set; }
        public Register Reg_TouchSample { get; set; }
        public Register Reg_StartTouchRoutine { get; set; }
        public Register Reg_TouchDone { get; set; }
        public Register Reg_HozzleCTE_Num { get; set; }
        public Register Reg_HozzleCTE_Den { get; set; }
        public Register Reg_RefTemp { get; set; }
        public int HozzleCTE_Num { get; set; }
        public int HozzleCTE_Den { get; set; }
        public Dictionary<WipeOptions, double[]> WipePosition { get; set; }
        public Dictionary<WipeOptions, double> WipeFeedrate { get; set; }
        public Dictionary<WipeOptions, List<double[]>> WipeMoves { get; set; }
        public double MappingXStart { get; set; }

        public HseToolheadBase(List<Axis> axes, AgitoExtruder extruder, AgitoHeater heater, IHseToolheadSettings settings) : base(axes, extruder, settings)
        {
            Offsets = settings.Offsets;
            ParkParameters = settings.ParkParameters;
            G27_P0_1_Z = settings.G27_P0_1_Z;
            _extruder = extruder;
            _heater = heater;
            RTD_101 = new AnalogInput(_extruder, 1);
            TouchSensor = new AgitoDigitalInput(axes.First(axis => axis.PortIdChar == settings.TouchSensorPort), settings.TouchSensorInputNum);
            HozzleSafetyRelayClose = new AgitoDigitalOutput(_heater, settings.HozzleSafetyCloseOutputNum);
            HozzleSafetyRelayOpen = new AgitoDigitalOutput(_heater, settings.HozzleSafetyOpenOutputNum);
            HozzleSafetyStatus = new AgitoDigitalInput(_heater, settings.HozzleSafetyInputNum);
            WipePosition = settings.WipePositions;
            WipeFeedrate = settings.WipeFeedrates;
            WipeMoves = settings.WipeMovements;
            MappingXStart = settings.MappingXStart;
            HozzleCTE_Num = settings.Hozzle_CTE_Num;
            HozzleCTE_Den = settings.Hozzle_CTE_Den;
            TriggerDistance = settings.TriggerDistance;
        }

        /// <summary>
        /// Downloads RTD parameters to controller
        /// </summary>
        public abstract void ConfigureRTD();

        #region IDescribe

        /// <summary>
        /// return a string describing this model
        /// </summary>
        /// <param name="Preface"></param>
        /// <returns></returns>
        public override string Describe(string Preface = "") { return $"{Preface} HseToolheadBase"; }

        #endregion
    }
}
