using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.Support.Interfaces;
using Essentium3D.HAL.Builder.Settings;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.HAL.Builder.Models
{
    public class AgitoToolhead240 : AgitoToolheadBase
    {
        public new IToolHead240Settings Settings { get; protected set; }

        public AgitoToolhead240(List<Axis> axes, AgitoExtruder extruder, AgitoHeater heater, IToolHeadSettings toolHeadConfig) : base(axes, extruder, heater, toolHeadConfig)
        {
    
        }

        public AgitoToolhead240(List<AgitoMainAxis> mainAxes, AgitoExtruder extruder, AgitoHeater heater, HSE_ToolHeadID id, SlowPWM partFan, IDigitalInput touchSensor, IDigitalInput hSafetyStatus, IDigitalOutput hSafetyRelayClose, IDigitalOutput hSafetyRelayOpen) : base(mainAxes, extruder, heater, id, partFan, touchSensor, hSafetyStatus, hSafetyRelayClose, hSafetyRelayOpen)
        {
        
        }
    }

    public class AgitoToolhead280 : AgitoToolheadBase
    {
        public new IToolHead280Settings Settings { get; protected set; }

        public AgitoToolhead280(List<Axis> axes, AgitoExtruder extruder, AgitoHeater heater, IToolHead280Settings toolHeadConfig) : base(axes, extruder, heater, toolHeadConfig)
        {

        }

        public AgitoToolhead280(List<AgitoMainAxis> mainAxes, AgitoExtruder extruder, AgitoHeater heater, HSE_ToolHeadID id, SlowPWM partFan, IDigitalInput touchSensor, IDigitalInput hSafetyStatus, IDigitalOutput hSafetyRelayClose, IDigitalOutput hSafetyRelayOpen) : base(mainAxes, extruder, heater, id, partFan, touchSensor, hSafetyStatus, hSafetyRelayClose, hSafetyRelayOpen)
        {

        }
    }

    public abstract class AgitoToolheadBase : IToolHeadHSE
    {
        public HSE_ToolHeadID ID { get; }
        public IHeaterHSE Heater => _heater;
        public IExtruderHSE Extruder => _extruder;
        public IMainAxisHSE X => _x;
        public IMainAxisHSE Y => _y;
        public IMainAxisHSE Z => _z;
        public IPulseWidthModulation PartFan => _partFan;
        public IDigitalInput TouchSensor { get; }
        public IDigitalInput HozzleSafetyStatus { get; }
        public IDigitalOutput HozzleSafetyRelayClose { get; set; }
        public IDigitalOutput HozzleSafetyRelayOpen { get; set; }
        public double[] Offsets { get; set; } = new double[] { 0, 0, 0, 0 };
        public double TriggerDistance { get; set; }
        public Dictionary<ParkOptions, double[]> ParkParameters { get; set; }
        public double Speed => Math.Sqrt(Math.Pow(_x.Velocity, 2) + Math.Pow(_y.Velocity, 2));
        public bool IsInMotion => _x.IsInMotion || _y.IsInMotion || _z.IsInMotion;
        public bool IsHoming => _x.IsHomeInProgress || _y.IsHomeInProgress || _z.IsHomeInProgress;
        public bool IsHomeSuccessful => _x.IsHomeSuccesful && _y.IsHomeSuccesful && _z.IsHomeSuccesful;
        public bool IsCommutating => _x.IsCommutating || _y.IsCommutating || _z.IsCommutating;
        public double G27_P0_1_Z { get; set; }
        //public double[] BedXLimits { get; set; }
        //public double[] BedYLimits { get; set; }

        internal AgitoHeater _heater;
        internal AgitoExtruder _extruder;
        internal AgitoMainAxis _x;
        internal AgitoMainAxis _y;
        internal AgitoMainAxis _z;
        internal SlowPWM _partFan;

        private IAnalogInput RTD_101 { get; set; }
        private IAnalogInput RTD_103 { get; set; }
        public Register Reg_TouchSample { get; internal set; }
        public Register Reg_StartTouchRoutine { get; internal set; }
        public Register Reg_TouchDone { get; internal set; }
        public Register Reg_HozzleCTE_Num { get; set; }
        public Register Reg_HozzleCTE_Den { get; set; }
        public int HozzleCTE_Num { get; set; }
        public int HozzleCTE_Den { get; set; }
        public Dictionary<WipeOptions, double[]> WipePosition { get; set; }
        public Dictionary<WipeOptions, double> WipeFeedrate { get; set; }
        public Dictionary<WipeOptions, List<double[]>> WipeMoves { get; set; }
        public double MappingXStart { get; set; }
        public double MaxExtruderErrorMMDefault { get; set; }
        public double MaxExtruderErrorMMPrinting { get; set; }
        public IToolHeadSettings Settings { get; }

        public AgitoToolheadBase(List<Axis> axes, AgitoExtruder extruder, AgitoHeater heater, IToolHeadSettings settings)
        {
            Settings = settings ?? throw new Exception($@"Settings cannot be null");

            _x = axes.First(axis => (axis as AgitoMainAxis).ID == HSE_AxisID.X0 || (axis as AgitoMainAxis).ID == HSE_AxisID.X1) as AgitoMainAxis;
            _y = axes.First(axis => (axis as AgitoMainAxis).ID == HSE_AxisID.Y0 || (axis as AgitoMainAxis).ID == HSE_AxisID.Y1) as AgitoMainAxis;
            _z = axes.First(axis => (axis as AgitoMainAxis).ID == HSE_AxisID.Z1) as AgitoMainAxis;

            Offsets = settings.Offsets;
            ParkParameters = settings.ParkParameters;
            G27_P0_1_Z = settings.G27_P0_1_Z;
            _extruder = extruder;
            _heater = heater;
            RTD_101 = new AnalogInput(_extruder, 1);
            RTD_103 = new AnalogInput(_heater, 1);
            ID = (HSE_ToolHeadID)settings.Id;
            TouchSensor = new DigitalInput(axes.First(axis => axis.PortIdChar == settings.TouchSensorPort), settings.TouchSensorInputNum);
            HozzleSafetyRelayClose = new DigitalOutput(_heater, settings.HozzleSafetyCloseOutputNum);
            HozzleSafetyRelayOpen = new DigitalOutput(_heater, settings.HozzleSafetyOpenOutputNum);
            HozzleSafetyStatus = new DigitalInput(_heater, settings.HozzleSafetyInputNum);
            WipePosition = settings.WipePositions;
            WipeFeedrate = settings.WipeFeedrates;
            WipeMoves = settings.WipeMovements;
            MappingXStart = settings.MappingXStart;
            MaxExtruderErrorMMDefault = settings.MaxExtruderErrorMMDefault;
            MaxExtruderErrorMMPrinting = settings.MaxExtruderErrorMMPrinting;
            HozzleCTE_Num = settings.Hozzle_CTE_Num;
            HozzleCTE_Den = settings.Hozzle_CTE_Den;
            TriggerDistance = settings.TriggerDistance;
            //BedXLimits = settings.BedXLimits;
            //BedYLimits = settings.BedYLimits;
        }

        public AgitoToolheadBase(List<AgitoMainAxis> mainAxes, AgitoExtruder extruder, AgitoHeater heater, HSE_ToolHeadID id, SlowPWM partFan, IDigitalInput touchSensor, IDigitalInput hSafetyStatus, IDigitalOutput hSafetyRelayClose, IDigitalOutput hSafetyRelayOpen)
        {
            _x = mainAxes.First(axis => axis.ID == HSE_AxisID.X0 || axis.ID == HSE_AxisID.X1);
            _y = mainAxes.First(axis => axis.ID == HSE_AxisID.Y0 || axis.ID == HSE_AxisID.Y1);
            _z = mainAxes.First(axis => axis.ID == HSE_AxisID.Z1);
            _extruder = extruder;
            _heater = heater;
            ID = id;
            _partFan = partFan;
            TouchSensor = touchSensor;
            HozzleSafetyRelayClose = hSafetyRelayClose;
            HozzleSafetyRelayOpen = hSafetyRelayOpen;
            HozzleSafetyStatus = hSafetyStatus;
        }

        /// <summary>
        /// Returns Axis by CNC Letter
        /// </summary>
        /// <param name="cncLetter"></param>
        /// <returns></returns>
        internal Axis GetAxisByKey(char cncLetter)
        {
            switch (cncLetter)
            {
                case 'X':
                    return X as Axis;
                case 'Y':
                    return Y as Axis;
                case 'Z':
                    return Z as Axis;
                case 'E':
                    return Extruder as Axis;
                case 'H':
                    return Heater as Axis;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Downloads RTD parameters to controller
        /// </summary>
        internal void ConfigureRTD()
        {
            RTD_101.Gain = Settings.GainRTD[0];
            RTD_103.Gain = Settings.GainRTD[1];
            RTD_101.Offset = Settings.OffsetRTD[0];
            RTD_103.Offset = Settings.OffsetRTD[1];
        }

        public int GetId()
        {
            return (int)ID;
        }
    }
}
