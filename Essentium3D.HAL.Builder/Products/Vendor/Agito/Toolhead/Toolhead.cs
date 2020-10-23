using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using System.Net.Http.Headers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public class ToolHead : IToolHeadHSE , IToolHeadConvertable
    {
        public HSE_ToolHeadID ID { get;}
        public Heater Heater { get; }
        public Extruder Extruder { get; }
        public MainAxis X { get; }
        public MainAxis Y { get; }
        public MainAxis Z { get; }
        public double[] Offsets { get; set; } = new double[] { 0, 0, 0, 0 };
        public double TriggerDistance { get; set; }
        public SlowPWM PartFan { get; internal set; }
        public IDigitalInput TouchSensor { get; }
        public IDigitalInput HozzleSafetyStatus { get; }
        public IDigitalOutput HozzleSafetyRelay { get; set ; }

        public Register Reg_TouchSample { get; internal set; }
        public Register Reg_StartTouchRoutine { get; internal set; }
        public Register Reg_TouchDone { get; internal set; }
        public double ParkEDistance { get; set; }
        public double ParkXPosition { get; set; }
        public double ParkYPosition { get; set; }
        public double ParkZDistance { get; set; }
        public double Speed => Math.Sqrt(Math.Pow(X.Velocity, 2) + Math.Pow(Y.Velocity, 2));

        public ToolHead(List<MainAxis> mainAxes, Extruder extruder, Heater heater, InitialValuesToolHeadConfiguration toolHeadConfig)
        {
            X = mainAxes.First(axis => axis.ID == HSE_AxisID.X0 || axis.ID == HSE_AxisID.X1);
            Y = mainAxes.First(axis => axis.ID == HSE_AxisID.Y0 || axis.ID == HSE_AxisID.Y1);
            Z = mainAxes.First(axis => axis.ID == HSE_AxisID.Z1);
            Offsets = new double[] { toolHeadConfig.Offset_X, toolHeadConfig.Offset_Y, toolHeadConfig.Offset_Z, toolHeadConfig.Offset_H };
            ParkEDistance = toolHeadConfig.Park_E;
            ParkXPosition = toolHeadConfig.Park_X;
            ParkYPosition = toolHeadConfig.Park_Y;
            ParkZDistance = toolHeadConfig.Park_Z;
            Extruder = extruder;
            Heater = heater;
            ID = (HSE_ToolHeadID)toolHeadConfig.Id;
            TouchSensor = new DigitalInput(mainAxes.First(axis => axis.PortIdChar == toolHeadConfig.TouchSensorPort), toolHeadConfig.TouchSensorInputNum); 
            HozzleSafetyRelay = new DigitalOutput(Heater, toolHeadConfig.HozzleSafetyOutputNum); 
            HozzleSafetyStatus = new DigitalInput(Heater, toolHeadConfig.HozzleSafetyInputNum);
        }

        public ToolHead(List<MainAxis> mainAxes, Extruder extruder, Heater heater, HSE_ToolHeadID id, SlowPWM partFan, IDigitalInput touchSensor, IDigitalInput hSafetyStatus, IDigitalOutput hSafetyRelay)
        {
            X = mainAxes.First(axis => axis.ID == HSE_AxisID.X0 || axis.ID == HSE_AxisID.X1);
            Y = mainAxes.First(axis => axis.ID == HSE_AxisID.Y0 || axis.ID == HSE_AxisID.Y1);
            Z = mainAxes.First(axis => axis.ID == HSE_AxisID.Z1);
            Extruder = extruder;
            Heater = heater;
            ID = id;
            PartFan = partFan;
            TouchSensor = touchSensor;
            HozzleSafetyRelay = hSafetyRelay;
            HozzleSafetyStatus = hSafetyStatus;
        }

        public Axis GetAxisByKey(char cncLetter)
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

        public IAxisConvertable getX() => X as IAxisConvertable;

        public IAxisConvertable getY() => Y as IAxisConvertable;

        public IAxisConvertable getZ() => Z as IAxisConvertable;

        public IExtruderConvertable getExtruder() => Extruder as IExtruderConvertable;

        public IHeaterConvertable getHeater() => Heater as IHeaterConvertable;

        public int getId() => (int)ID;

        public IPWM_Convertable getPartFan() => PartFan as IPWM_Convertable;

    }
}
