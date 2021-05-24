using System;
using System.Collections.Generic;
using System.Linq;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.IOs;
using Essentium3D.Agito.Core.Features;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public class AgitoToolhead : IToolHeadHSE, IToolHeadConvertable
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
        
        public double X_MapErrOffset 
        {
            get
            {
                return _x.ErrorMap.MapErrOffset;
            }
            set
            {
                _x.ErrorMap.MapErrOffset = value;
            }
        }
        public double Y_MapErrOffset
        {
            get
            {
                return _y.ErrorMap.MapErrOffset;
            }
            set
            {
                _y.ErrorMap.MapErrOffset = value;
            }
        }
        public double Z_MapErrOffset
        {
            get
            {
                return _z.ErrorMap.MapErrOffset;
            }
            set
            {
                _z.ErrorMap.MapErrOffset = value;
            }
        }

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
        public Dictionary<WipeOptions, double[]> WipePosition { get; set; }
        public Dictionary<WipeOptions, double> WipeFeedrate { get; set; }
        public Dictionary<WipeOptions, List<double[]>> WipeMoves { get; set; }
        public double MappingXStart {get; set; }
        public double MaxExtruderErrorMMDefault { get; set; }
        public double MaxExtruderErrorMMPrinting { get; set; }
        internal ToolHeadParametersType DefaultConfiguration { get; set; }

        public AgitoToolhead(List<AgitoMainAxis> mainAxes, AgitoExtruder extruder, AgitoHeater heater, ToolHeadParametersType toolHeadConfig)
        {
            DefaultConfiguration = toolHeadConfig;
            _x = mainAxes.First(axis => axis.ID == HSE_AxisID.X0 || axis.ID == HSE_AxisID.X1);
            _y = mainAxes.First(axis => axis.ID == HSE_AxisID.Y0 || axis.ID == HSE_AxisID.Y1);
            _z = mainAxes.First(axis => axis.ID == HSE_AxisID.Z1);
            Offsets = new[] {toolHeadConfig.Offset_X, toolHeadConfig.Offset_Y, toolHeadConfig.Offset_Z, toolHeadConfig.Offset_H };
            ParkParameters = toolHeadConfig.ParkParameters;
            G27_P0_1_Z = toolHeadConfig.G27_P0_1_Z;
            _extruder = extruder;
            _heater = heater;
            RTD_101 = new AnalogInput(_extruder, 1);
            RTD_103 = new AnalogInput(_heater, 1);
            ID = (HSE_ToolHeadID)toolHeadConfig.Id;
            TouchSensor = new DigitalInput(mainAxes.First(axis => axis.PortIdChar == toolHeadConfig.TouchSensorPort), toolHeadConfig.TouchSensorInputNum); 
            HozzleSafetyRelayClose = new DigitalOutput(_heater, toolHeadConfig.HozzleSafetyOutputNum);
            HozzleSafetyRelayOpen = new DigitalOutput(_heater, toolHeadConfig.HozzleSafetyOpenOutputNum);
            HozzleSafetyStatus = new DigitalInput(_heater, toolHeadConfig.HozzleSafetyInputNum);
            WipePosition = toolHeadConfig.WipePositions;
            WipeFeedrate = toolHeadConfig.WipeFeedrates;
            WipeMoves = toolHeadConfig.WipeMovements;
            MappingXStart = toolHeadConfig.MappingXStart;
            MaxExtruderErrorMMDefault = toolHeadConfig.MaxExtruderErrorMMDefault;
            MaxExtruderErrorMMPrinting = toolHeadConfig.MaxExtruderErrorMMPrinting;
        }

        public AgitoToolhead(List<AgitoMainAxis> mainAxes, AgitoExtruder extruder, AgitoHeater heater, HSE_ToolHeadID id, SlowPWM partFan, IDigitalInput touchSensor, IDigitalInput hSafetyStatus, IDigitalOutput hSafetyRelayClose, IDigitalOutput hSafetyRelayOpen)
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
            RTD_101.Gain = DefaultConfiguration.GainRTD_101;
            RTD_103.Gain = DefaultConfiguration.GainRTD_103;
            RTD_101.Offset = DefaultConfiguration.OffsetRTD_101;
            RTD_103.Offset = DefaultConfiguration.OffsetRTD_103;
        }

        #region IConvertable Methods

        public IAxisConvertable getX() => _x as IAxisConvertable;

        public IAxisConvertable getY() => _y as IAxisConvertable;

        public IAxisConvertable getZ() => _z as IAxisConvertable;

        public IExtruderConvertable getExtruder() => _extruder as IExtruderConvertable;

        public IHeaterConvertable getHeater() => _heater as IHeaterConvertable;

        public int getId() => (int)ID;

        public IPWM_Convertable getPartFan() => PartFan as IPWM_Convertable;
        #endregion



    }
}
