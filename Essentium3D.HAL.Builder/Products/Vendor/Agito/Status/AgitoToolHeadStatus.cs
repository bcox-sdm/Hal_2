using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{
    public class AgitoToolHeadStatus : IToolHeadStatus, IAgitoStatus
    {
        public IStatusItem PositionX { get; internal set; }

        public IStatusItem PositionY { get; internal set; }

        public IStatusItem PositionZ { get; internal set; }

        public IStatusItem PositionE { get; internal set; }

        public IStatusItem VelX { get; internal set; }

        public IStatusItem VelY { get; internal set; }

        public IStatusItem VelZ { get; internal set; }

        public IStatusItem VelE { get; internal set; }

        public IStatusItem HTemperature { get; internal set; }

        public IStatusItem HTargetTemperature { get; internal set; }

        public IStatusItem HEnable { get; internal set; }

        public IStatusItem PartFanDuty { get; internal set; }

        public IStatusItem PartFanEnable { get; internal set; }

        public IStatusItem TouchSensor { get; internal set; }

        public IStatusItem ECurrent { get; internal set; }

        public IStatusItem HCurrent { get; internal set; }

        public IStatusItem HomingStatX { get; internal set; }

        public IStatusItem HomingStatY { get; internal set; }

        public IStatusItem HomingStatZ { get; internal set; }
        public IStatusItem HozzleSafety { get; internal set; }

        public IStatusItem Speed => new AgitoStatusItem(_toolHead.X, "Vel[1]", (x) => $"{Math.Sqrt(Math.Pow(double.Parse(VelX.Value), 2) + Math.Pow(double.Parse(VelY.Value), 2)):00.00}");

        private ToolHead _toolHead;

        public AgitoToolHeadStatus(ToolHead toolhead)
        {
            _toolHead = toolhead;
        }

        public List<AgitoStatusItem> CreateStatusList()
        {

            DigitalInput touchSensor = _toolHead.TouchSensor as DigitalInput;
            DigitalInput hozzleSafety = _toolHead.HozzleSafetyStatus as DigitalInput;

            PositionX = new AgitoStatusItem(_toolHead.X, "Pos", (x) => $"{_toolHead.X.ConvertToUserUnits(int.Parse(x)):00.00}");
            PositionY = new AgitoStatusItem(_toolHead.Y, "Pos", (x) => $"{_toolHead.Y.ConvertToUserUnits(int.Parse(x)):00.00}");
            PositionZ = new AgitoStatusItem(_toolHead.Z, "Pos", (x) => $"{_toolHead.Z.ConvertToUserUnits(int.Parse(x)):00.00}");
            PositionE = new AgitoStatusItem(_toolHead.Extruder, "Pos", (x) => $"{_toolHead.Extruder.ConvertToUserUnits(int.Parse(x)):00.00}");
            VelX = new AgitoStatusItem(_toolHead.X, "Vel[1]", (x) => $"{_toolHead.X.ConvertToUserUnits(int.Parse(x)):00.00}");
            VelY = new AgitoStatusItem(_toolHead.Y, "Vel[1]", (x) => $"{_toolHead.Y.ConvertToUserUnits(int.Parse(x)):00.00}");
            VelZ = new AgitoStatusItem(_toolHead.Z, "Vel[1]", (x) => $"{_toolHead.Z.ConvertToUserUnits(int.Parse(x)):00.00}");
            VelE = new AgitoStatusItem(_toolHead.Extruder, "Vel[1]", (x) => $"{ _toolHead.Extruder.ConvertToUserUnits(int.Parse(x)):00.00}");
            HTemperature = new AgitoStatusItem(_toolHead.X.Messenger, _toolHead.Heater.Reg_Temperature.ToString(), (x) => $"{int.Parse(x) * AuxiliaryConstants.milliC_TO_C_MULTIPLIER:00.00}");
            HTargetTemperature = new AgitoStatusItem(_toolHead.X.Messenger, _toolHead.Heater.Reg_TemperatureReference.ToString(), (x) => $"{int.Parse(x) * AuxiliaryConstants.milliC_TO_C_MULTIPLIER:00.00}");
            HEnable = new AgitoStatusItem(_toolHead.Heater, "MotorOn", (x) => $"{(ON_OFF)int.Parse(x)}");
            PartFanDuty = new AgitoStatusItem(_toolHead.Extruder.Messenger, _toolHead.PartFan.getRegDutyCycle().ToString(), (x) => x);
            PartFanEnable = new AgitoStatusItem(_toolHead.Extruder.Messenger, _toolHead.PartFan.getRegEnable().ToString(), (x) => $"{(ON_OFF)int.Parse(x)}");
            TouchSensor = new AgitoStatusItem(touchSensor.Axis, "DInPort", (x) => $"{(int.Parse(x) & (1 << touchSensor.InputNum - 1)) != 0}");
            ECurrent = new AgitoStatusItem(_toolHead.Extruder, "MotorCurr", (x) => $"{int.Parse(x) * AuxiliaryConstants.milliA_TO_A_MULTIPLIER:00.00}");
            HCurrent = new AgitoStatusItem(_toolHead.Heater, "MotorCurr", (x) => $"{int.Parse(x) * AuxiliaryConstants.milliA_TO_A_MULTIPLIER:00.00}");
            HomingStatX = new AgitoStatusItem(_toolHead.X, "HomingStat", (x) => $"{(HomingStatType)int.Parse(x)}");
            HomingStatY = new AgitoStatusItem(_toolHead.Y, "HomingStat", (x) => $"{(HomingStatType)int.Parse(x)}");
            HomingStatZ = new AgitoStatusItem(_toolHead.Z, "HomingStat", (x) => $"{(HomingStatType)int.Parse(x)}");
            HozzleSafety = new AgitoStatusItem(hozzleSafety.Axis, "DInPort", (x) => $"{ (((int.Parse(x) & (1 << hozzleSafety.InputNum - 1)) != 0) ? "Error" : "OK")}");

            List<AgitoStatusItem> statusItems = new List<AgitoStatusItem>();
            statusItems.Add(PositionX as AgitoStatusItem);
            statusItems.Add(PositionY as AgitoStatusItem);
            statusItems.Add(PositionZ as AgitoStatusItem);
            statusItems.Add(PositionE as AgitoStatusItem);
            statusItems.Add(VelX as AgitoStatusItem);
            statusItems.Add(VelY as AgitoStatusItem);
            statusItems.Add(VelZ as AgitoStatusItem);
            statusItems.Add(VelE as AgitoStatusItem);
            statusItems.Add(HTemperature as AgitoStatusItem);
            statusItems.Add(HTargetTemperature as AgitoStatusItem);
            statusItems.Add(HEnable as AgitoStatusItem);
            statusItems.Add(PartFanDuty as AgitoStatusItem);
            statusItems.Add(PartFanEnable as AgitoStatusItem);
            statusItems.Add(TouchSensor as AgitoStatusItem);
            statusItems.Add(ECurrent as AgitoStatusItem);
            statusItems.Add(HCurrent as AgitoStatusItem);
            statusItems.Add(HomingStatX as AgitoStatusItem);
            statusItems.Add(HomingStatY as AgitoStatusItem);
            statusItems.Add(HomingStatZ as AgitoStatusItem);
            statusItems.Add(HozzleSafety as AgitoStatusItem);
            return statusItems;
        }





    }
}
