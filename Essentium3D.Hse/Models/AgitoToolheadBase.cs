using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Support.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.Hse.Models
{
    public abstract class AgitoToolheadBase : IToolhead, IDescribe
    {
        public ToolHeadId ID { get; }
        public IAgitoHeater Heater => _heater;
        public IExtruder Extruder => _extruder;
        public IMainAxis X => _x;
        public IMainAxis Y => _y;
        public IMainAxis Z => _z;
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
        public bool IsHomeSuccessful => _x.IsHomeSuccessful && _y.IsHomeSuccessful && _z.IsHomeSuccessful;
        public bool IsCommutating => _x.IsCommutating || _y.IsCommutating || _z.IsCommutating;
        public double G27_P0_1_Z { get; set; }
        //public double[] BedXLimits { get; set; }
        //public double[] BedYLimits { get; set; }

        protected AgitoHeater _heater;
        protected AgitoExtruder _extruder;
            
        protected AgitoMainAxis _x;
        protected AgitoMainAxis _y;
        protected AgitoMainAxis _z;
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
        public double MaxExtruderErrorMMDefault { get; set; }
        public double MaxExtruderErrorMMPrinting { get; set; }
        public IToolheadSettings Settings { get; }

        public AgitoToolheadBase(List<Axis> axes, AgitoExtruder extruder, AgitoHeater heater, AgitoSlowPwm partFan, IToolheadSettings settings)
        {
            Settings = settings ?? throw new Exception($@"Settings cannot be null");

            _x = axes.First(axis => (axis as AgitoMainAxis).ID == AxisId.X0 || (axis as AgitoMainAxis).ID == AxisId.X1) as AgitoMainAxis;
            _y = axes.First(axis => (axis as AgitoMainAxis).ID == AxisId.Y0 || (axis as AgitoMainAxis).ID == AxisId.Y1) as AgitoMainAxis;
            _z = axes.First(axis => (axis as AgitoMainAxis).ID == AxisId.Z1) as AgitoMainAxis;

            Offsets = settings.Offsets;
            ParkParameters = settings.ParkParameters;
            G27_P0_1_Z = settings.G27_P0_1_Z;
            _extruder = extruder;
            _heater = heater;
            _partFan = partFan;
            RTD_101 = new AnalogInput(_extruder, 1);
            ID = (ToolHeadId)settings.Id;
            TouchSensor = new AgitoDigitalInput(axes.First(axis => axis.PortIdChar == settings.TouchSensorPort), settings.TouchSensorInputNum);
            HozzleSafetyRelayClose = new AgitoDigitalOutput(_heater, settings.HozzleSafetyCloseOutputNum);
            HozzleSafetyRelayOpen = new AgitoDigitalOutput(_heater, settings.HozzleSafetyOpenOutputNum);
            HozzleSafetyStatus = new AgitoDigitalInput(_heater, settings.HozzleSafetyInputNum);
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

            AppEvents.HseEventCritical.Event += HseEventCriticalhandler;
        }

        //[Newtonsoft.Json.JsonConstructor] // JJF -- If this is for deserialization it needs to be explicitly marked. Killing it for now. 
        //public AgitoToolheadBase(List<AgitoMainAxis> mainAxes, AgitoExtruder extruder, AgitoHeater heater, HSE_ToolHeadID id, SlowPWM partFan, IDigitalInput touchSensor, IDigitalInput hSafetyStatus, IDigitalOutput hSafetyRelayClose, IDigitalOutput hSafetyRelayOpen)
        //{
        //    _x = mainAxes.First(axis => axis.ID == HSE_AxisID.X0 || axis.ID == HSE_AxisID.X1);
        //    _y = mainAxes.First(axis => axis.ID == HSE_AxisID.Y0 || axis.ID == HSE_AxisID.Y1);
        //    _z = mainAxes.First(axis => axis.ID == HSE_AxisID.Z1);
        //    _extruder = extruder;
        //    _heater = heater;
        //    ID = id;
        //    _partFan = partFan;
        //    TouchSensor = touchSensor;
        //    HozzleSafetyRelayClose = hSafetyRelayClose;
        //    HozzleSafetyRelayOpen = hSafetyRelayOpen;
        //    HozzleSafetyStatus = hSafetyStatus;
        //}

        /// <summary>
        /// Returns Axis by CNC Letter
        /// </summary>
        /// <param name="cncLetter"></param>
        /// <returns></returns>
        protected Axis GetAxisByKey(char cncLetter)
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
        public abstract void ConfigureRTD();


        public int GetId()
        {
            return (int)ID;
        }

        private void HseEventCriticalhandler(IDescribe Sender, GatedEventBase ThisEvent, HseEventArgs Args)
        {
            X.Stop();
            Y.Stop();
            Z.Stop();
            Extruder.Stop();
            Heater.Disable();
        }

        #region IDescribe
        public log4net.ILog log { get { return CommonEvents.log; } }

        /// <summary>
        /// return a string describing this model
        /// </summary>
        /// <param name="Preface"></param>
        /// <returns></returns>
        public string Describe(string Preface = "") { return $"{Preface} AgitoToolhead"; }

        #endregion
    }
}
