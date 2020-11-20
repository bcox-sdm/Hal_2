using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{
    public class AgitoToolHeadStatus : IToolHeadStatus
    {
        public IStatusItem<double> PositionX { get; internal set; }

        public IStatusItem<double> PositionY { get; internal set; }

        public IStatusItem<double> PositionZ { get; internal set; }

        public IStatusItem<double> PositionE { get; internal set; }

        public IStatusItem<double> VelX { get; internal set; }

        public IStatusItem<double> VelY { get; internal set; }

        public IStatusItem<double> VelZ { get; internal set; }

        public IStatusItem<double> VelE { get; internal set; }

        public IStatusItem<double> HTemperature { get; internal set; }

        public IStatusItem<double> HTargetTemperature { get; internal set; }

        public IStatusItem<ON_OFF> HEnable { get; internal set; }

        public IStatusItem<int> PartFanDuty { get; internal set; }

        public IStatusItem<ON_OFF> PartFanEnable { get; internal set; }

        public IStatusItem<bool> TouchSensor { get; internal set; }

        public IStatusItem<double> ECurrent { get; internal set; }

        public IStatusItem<double> HCurrent { get; internal set; }

        public IStatusItem<HomingStatType> HomingStatX { get; internal set; }

        public IStatusItem<HomingStatType> HomingStatY { get; internal set; }

        public IStatusItem<HomingStatType> HomingStatZ { get; internal set; }

        public IStatusItem<bool> HozzleSafety { get; internal set; }

        public IStatusItem<double> Speed => new AgitoStatusItem<double>(_toolHead.X, "Vel[1]", x =>Math.Sqrt(Math.Pow(VelX.Value, 2) + Math.Pow(VelY.Value, 2)));

        private readonly ToolHead _toolHead;

        public AgitoToolHeadStatus(ToolHead toolhead)
        {
            _toolHead = toolhead;
        }

        public List<IStatusItemBase> CreateStatusList()
        {

            DigitalInput touchSensor = _toolHead.TouchSensor as DigitalInput;
            DigitalInput hozzleSafety = _toolHead.HozzleSafetyStatus as DigitalInput;

            PositionX = new AgitoStatusItem<double>(_toolHead.X, "Pos", x => _toolHead.X.ConvertToUserUnits(x));
            PositionY = new AgitoStatusItem<double>(_toolHead.Y, "Pos", x => _toolHead.Y.ConvertToUserUnits(x));
            PositionZ = new AgitoStatusItem<double>(_toolHead.Z, "Pos", x => _toolHead.Z.ConvertToUserUnits(x));
            PositionE = new AgitoStatusItem<double>(_toolHead.Extruder, "Pos", x => _toolHead.Extruder.ConvertToUserUnits(x));
            VelX = new AgitoStatusItem<double>(_toolHead.X, "Vel[1]", x => _toolHead.X.ConvertToUserUnits(x));
            VelY = new AgitoStatusItem<double>(_toolHead.Y, "Vel[1]", x => _toolHead.Y.ConvertToUserUnits(x));
            VelZ = new AgitoStatusItem<double>(_toolHead.Z, "Vel[1]", x => _toolHead.Z.ConvertToUserUnits(x));
            VelE = new AgitoStatusItem<double>(_toolHead.Extruder, "Vel[1]", x =>  _toolHead.Extruder.ConvertToUserUnits(x));
            HTemperature = new AgitoStatusItem<double>(_toolHead.X.Messenger, _toolHead.Heater.Reg_Temperature.ToString(), x => x * AuxiliaryConstants.milliC_TO_C_MULTIPLIER);
            HTargetTemperature = new AgitoStatusItem<double>(_toolHead.X.Messenger, _toolHead.Heater.Reg_TemperatureReference.ToString(), x => x * AuxiliaryConstants.milliC_TO_C_MULTIPLIER);
            HEnable = new AgitoStatusItem<ON_OFF>(_toolHead.Heater, "MotorOn", x => (ON_OFF)x);
            PartFanDuty = new AgitoStatusItem<int>(_toolHead.Extruder.Messenger, _toolHead.PartFan.getRegDutyCycle().ToString(), x => x);
            PartFanEnable = new AgitoStatusItem<ON_OFF>(_toolHead.Extruder.Messenger, _toolHead.PartFan.getRegEnable().ToString(), x => (ON_OFF)x);
            TouchSensor = new AgitoStatusItem<bool>(touchSensor.Axis, "DInPort", x => (x & (1 << touchSensor.InputNum - 1)) != 0);
            ECurrent = new AgitoStatusItem<double>(_toolHead.Extruder, "MotorCurr", x => x * AuxiliaryConstants.milliA_TO_A_MULTIPLIER);
            HCurrent = new AgitoStatusItem<double>(_toolHead.Heater, "MotorCurr", x => x * AuxiliaryConstants.milliA_TO_A_MULTIPLIER);
            HomingStatX = new AgitoStatusItem<HomingStatType>(_toolHead.X, "HomingStat", x => (HomingStatType)x);
            HomingStatY = new AgitoStatusItem<HomingStatType>(_toolHead.Y, "HomingStat", x => (HomingStatType)x);
            HomingStatZ = new AgitoStatusItem<HomingStatType>(_toolHead.Z, "HomingStat", x => (HomingStatType)x);
            HozzleSafety = new AgitoStatusItem<bool>(hozzleSafety.Axis, "DInPort", x =>  (x & (1 << hozzleSafety.InputNum - 1)) != 0);

            List<IStatusItemBase> statusItems = new List<IStatusItemBase>
            {
                PositionX,
                PositionY,
                PositionZ,
                PositionE,
                VelX,
                VelY,
                VelZ,
                VelE,
                HTemperature,
                HTargetTemperature,
                HEnable,
                PartFanDuty,
                PartFanEnable,
                TouchSensor,
                ECurrent,
                HCurrent,
                HomingStatX,
                HomingStatY,
                HomingStatZ,
                HozzleSafety
            };
            return statusItems;
        }
    }
}
