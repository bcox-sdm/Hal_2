using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces;
using System;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    public class AgitoToolHeadStatus : IToolHeadStatusHse
    {
        public IStatusItemHse<double> PositionX { get; private set; }

        public IStatusItemHse<double> PositionY { get; private set; }

        public IStatusItemHse<double> PositionZ { get; private set; }

        public IStatusItemHse<double> PositionE { get; private set; }

        public IStatusItemHse<double> VelX { get; private set; }

        public IStatusItemHse<double> VelY { get; private set; }

        public IStatusItemHse<double> VelZ { get; private set; }

        public IStatusItemHse<double> VelE { get; private set; }

        public IStatusItemHse<double> HTemperature { get; private set; }

        public IStatusItemHse<double> HTargetTemperature { get; private set; }

        public IStatusItemHse<ON_OFF> HEnable { get; private set; }

        public IStatusItemHse<int> PartFanDuty { get; private set; }

        public IStatusItemHse<ON_OFF> PartFanEnable { get; private set; }

        public IStatusItemHse<bool> TouchSensor { get; private set; }

        public IStatusItemHse<double> ECurrent { get; private set; }

        public IStatusItemHse<double> HCurrent { get; private set; }

        public IStatusItemHse<HomingStatType> HomingStatX { get; private set; }

        public IStatusItemHse<HomingStatType> HomingStatY { get; private set; }

        public IStatusItemHse<HomingStatType> HomingStatZ { get; private set; }

        public IStatusItemHse<double> Speed => new AgitoStatusItem<double>((_toolHead.X as AgitoMainAxis), "Vel[1]", x => Math.Sqrt(Math.Pow(VelX.Value, 2) + Math.Pow(VelY.Value, 2)));

        public IStatusItemHse<double> KValue { get; private set; }

        private readonly AgitoToolheadBase _toolHead;

        public AgitoToolHeadStatus(AgitoToolheadBase toolhead)
        {
            _toolHead = toolhead;
        }

        public List<IStatusItemBaseHse> CreateStatusList()
        {

            DigitalInput touchSensor = _toolHead.TouchSensor as DigitalInput;
            DigitalInput hozzleSafety = _toolHead.HozzleSafetyStatus as DigitalInput;

            PositionX = new AgitoStatusItem<double>(_toolHead.X as AgitoMainAxis, "Pos", x => _toolHead.X.ConvertToUserUnits(x));
            PositionY = new AgitoStatusItem<double>(_toolHead.Y as AgitoMainAxis, "Pos", x => _toolHead.Y.ConvertToUserUnits(x));
            PositionZ = new AgitoStatusItem<double>(_toolHead.Z as AgitoMainAxis, "Pos", x => _toolHead.Z.ConvertToUserUnits(x));
            PositionE = new AgitoStatusItem<double>(_toolHead.Extruder as AgitoExtruder, "Pos", x => _toolHead.Extruder.ConvertToUserUnits(x));
            VelX = new AgitoStatusItem<double>(_toolHead.X as AgitoMainAxis, "Vel[3]", x => _toolHead.X.ConvertToUserUnits(x));
            VelY = new AgitoStatusItem<double>(_toolHead.Y as AgitoMainAxis, "Vel[3]", x => _toolHead.Y.ConvertToUserUnits(x));
            VelZ = new AgitoStatusItem<double>(_toolHead.Z as AgitoMainAxis, "Vel[3]", x => _toolHead.Z.ConvertToUserUnits(x));
            VelE = new AgitoStatusItem<double>(_toolHead.Extruder as AgitoExtruder, "Vel[3]", x => _toolHead.Extruder.ConvertToUserUnits(x));
            HTemperature = new AgitoStatusItem<double>((_toolHead.X as AgitoMainAxis).Messenger, (_toolHead.Heater as AgitoHeater).Reg_Temperature.ToString(), x => x * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER);
            HTargetTemperature = new AgitoStatusItem<double>((_toolHead.X as AgitoMainAxis).Messenger, (_toolHead.Heater as AgitoHeater).Reg_TemperatureReference.ToString(), x => x * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER);
            HEnable = new AgitoStatusItem<ON_OFF>(_toolHead.Heater as AgitoHeater, "MotorOn", x => (ON_OFF)x);
            PartFanDuty = new AgitoStatusItem<int>((_toolHead.Extruder as AgitoExtruder).Messenger, (_toolHead.PartFan as SlowPWM).getRegDutyCycle().ToString(), x => x);
            PartFanEnable = new AgitoStatusItem<ON_OFF>((_toolHead.Extruder as AgitoExtruder).Messenger, (_toolHead.PartFan as SlowPWM).getRegEnable().ToString(), x => (ON_OFF)x);
            TouchSensor = new AgitoStatusItem<bool>(touchSensor.Axis, "DInPort", x => (x & 1 << touchSensor.InputNum - 1) != 0);
            ECurrent = new AgitoStatusItem<double>(_toolHead.Extruder as AgitoExtruder, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER);
            HCurrent = new AgitoStatusItem<double>(_toolHead.Heater as AgitoHeater, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER);
            HomingStatX = new AgitoStatusItem<HomingStatType>(_toolHead.X as AgitoMainAxis, "HomingStat", x => (HomingStatType)x);
            HomingStatY = new AgitoStatusItem<HomingStatType>(_toolHead.Y as AgitoMainAxis, "HomingStat", x => (HomingStatType)x);
            HomingStatZ = new AgitoStatusItem<HomingStatType>(_toolHead.Z as AgitoMainAxis, "HomingStat", x => (HomingStatType)x);
            KValue = new AgitoStatusItem<double>((_toolHead.Extruder as AgitoExtruder).Messenger, (_toolHead.Extruder as AgitoExtruder).CncKValue.ToString(), x => x / (double)AuxiliaryConstants.K_VALUE_MULTIPLIER);
            List<IStatusItemBaseHse> statusItems = new List<IStatusItemBaseHse>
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
                KValue
            };
            return statusItems;
        }
    }
}
