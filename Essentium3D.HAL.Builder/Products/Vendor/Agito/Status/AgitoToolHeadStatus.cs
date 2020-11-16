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

        public IStatusItem Speed { get; internal set; }

        private ToolHead _toolHead;

        public AgitoToolHeadStatus(ToolHead toolhead)
        {
            _toolHead = toolhead;
        }

        public List<AgitoStatusItem> CreateStatusList()
        {

            DigitalInput touchSensor = _toolHead.TouchSensor as DigitalInput;
            DigitalInput hozzleSafety = _toolHead.HozzleSafetyStatus as DigitalInput;

            PositionX = new AgitoStatusItem(_toolHead.X, "Pos");
            PositionY = new AgitoStatusItem(_toolHead.Y, "Pos");
            PositionZ = new AgitoStatusItem(_toolHead.Z, "Pos");
            PositionE = new AgitoStatusItem(_toolHead.Extruder, "Pos");
            VelX = new AgitoStatusItem(_toolHead.X, "Vel[1]");
            VelY = new AgitoStatusItem(_toolHead.Y, "Vel[1]");
            VelZ = new AgitoStatusItem(_toolHead.Z, "Vel[1]");
            VelE = new AgitoStatusItem(_toolHead.Extruder, "Vel[1]");
            HTemperature = new AgitoStatusItem(_toolHead.X.Messenger, _toolHead.Heater.Reg_Temperature.ToString());
            HTargetTemperature = new AgitoStatusItem(_toolHead.X.Messenger, _toolHead.Heater.Reg_TemperatureReference.ToString());
            HEnable = new AgitoStatusItem(_toolHead.Heater, "MotorOn");
            PartFanDuty = new AgitoStatusItem(_toolHead.Extruder.Messenger, _toolHead.PartFan.getRegDutyCycle().ToString());
            PartFanEnable = new AgitoStatusItem(_toolHead.Extruder.Messenger, _toolHead.PartFan.getRegEnable().ToString());
            TouchSensor = new AgitoStatusItem(touchSensor.Axis, "DInPort");
            ECurrent = new AgitoStatusItem(_toolHead.Extruder, "MotorCurr");
            HCurrent = new AgitoStatusItem(_toolHead.Heater, "MotorCurr");
            HomingStatX = new AgitoStatusItem(_toolHead.X, "HomingStat");
            HomingStatY = new AgitoStatusItem(_toolHead.Y, "HomingStat");
            HomingStatZ = new AgitoStatusItem(_toolHead.Z, "HomingStat");
            HozzleSafety = new AgitoStatusItem(hozzleSafety.Axis, "DInPort");
            Speed = new AgitoStatusItem(_toolHead.X, "Vel[1]");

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

        public void FormatData()
        {

            DigitalInput touchSensor = _toolHead.TouchSensor as DigitalInput;
            DigitalInput hozzleSafety = _toolHead.HozzleSafetyStatus as DigitalInput;

            PositionX.Update($"{_toolHead.X.ConvertToUserUnits(int.Parse(PositionX.Value)):00.00}");
            PositionY.Update($"{_toolHead.Y.ConvertToUserUnits(int.Parse(PositionY.Value)):00.00}");
            PositionZ.Update($"{_toolHead.Z.ConvertToUserUnits(int.Parse(PositionZ.Value)):00.00}");
            PositionE.Update($"{_toolHead.Extruder.ConvertToUserUnits(int.Parse(PositionE.Value)):00.00}");
            VelX.Update($"{_toolHead.X.ConvertToUserUnits(int.Parse(VelX.Value)):00.00}");
            VelY.Update($"{_toolHead.Y.ConvertToUserUnits(int.Parse(VelY.Value)):00.00}");
            VelZ.Update($"{_toolHead.Z.ConvertToUserUnits(int.Parse(VelZ.Value)):00.00}");
            VelE.Update($"{_toolHead.Extruder.ConvertToUserUnits(int.Parse(VelE.Value)):00.00}");
            HTemperature.Update($"{int.Parse(HTemperature.Value) * AuxiliaryConstants.milliC_TO_C_MULTIPLIER:00.00}");
            HTargetTemperature.Update($"{int.Parse(HTargetTemperature.Value) * AuxiliaryConstants.milliC_TO_C_MULTIPLIER:00.00}");
            HEnable.Update($"{(ON_OFF)int.Parse(HEnable.Value)}");
            PartFanDuty.Update($"{int.Parse(PartFanDuty.Value)}");
            PartFanEnable.Update($"{(ON_OFF)int.Parse(PartFanEnable.Value)}");
            TouchSensor.Update($"{(int.Parse(TouchSensor.Value) & (1 << touchSensor.InputNum - 1)) != 0}");
            ECurrent.Update($"{int.Parse(ECurrent.Value) * AuxiliaryConstants.milliA_TO_A_MULTIPLIER:00.00}");
            HCurrent.Update($"{int.Parse(HCurrent.Value) * AuxiliaryConstants.milliA_TO_A_MULTIPLIER:00.00}");
            HomingStatX.Update($"{(HomingStatType)int.Parse(HomingStatX.Value)}");
            HomingStatY.Update($"{(HomingStatType)int.Parse(HomingStatY.Value)}");
            HomingStatZ.Update($"{(HomingStatType)int.Parse(HomingStatZ.Value)}");
            bool hozzleState = (int.Parse(HozzleSafety.Value) & (1 << hozzleSafety.InputNum - 1)) != 0;
            HozzleSafety.Update($"{ (hozzleState ? "Error" : "OK")}");
            Speed.Update($"{Math.Sqrt(Math.Pow(double.Parse(VelX.Value), 2) + Math.Pow(double.Parse(VelY.Value), 2)):00.00}");


        }




    }
}
