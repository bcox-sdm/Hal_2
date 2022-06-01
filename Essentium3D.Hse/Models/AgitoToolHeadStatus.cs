using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Models;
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

            PositionX = new AgitoStatusItem<double>(_toolHead._x, "Pos", x => _toolHead._x.ConvertToUserUnits(x));
            PositionY = new AgitoStatusItem<double>(_toolHead._y, "Pos", x => _toolHead._y.ConvertToUserUnits(x));
            PositionZ = new AgitoStatusItem<double>(_toolHead._z, "Pos", x => _toolHead._z.ConvertToUserUnits(x));
            PositionE = new AgitoStatusItem<double>(_toolHead._extruder, "Pos", x => _toolHead._extruder.ConvertToUserUnits(x));
            VelX = new AgitoStatusItem<double>(_toolHead._x, "Vel[3]", x => _toolHead._x.ConvertToUserUnits(x));
            VelY = new AgitoStatusItem<double>(_toolHead._y, "Vel[3]", x => _toolHead._y.ConvertToUserUnits(x));
            VelZ = new AgitoStatusItem<double>(_toolHead._z, "Vel[3]", x => _toolHead._z.ConvertToUserUnits(x));
            VelE = new AgitoStatusItem<double>(_toolHead._extruder, "Vel[3]", x => _toolHead._extruder.ConvertToUserUnits(x));
            HTemperature = new AgitoStatusItem<double>(_toolHead._x.Messenger, _toolHead._heater.Reg_Temperature.ToString(), x => x * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER);
            HTargetTemperature = new AgitoStatusItem<double>(_toolHead._x.Messenger, _toolHead._heater.Reg_TemperatureReference.ToString(), x => x * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER);
            HEnable = new AgitoStatusItem<ON_OFF>(_toolHead._heater, "MotorOn", x => (ON_OFF)x);
            PartFanDuty = new AgitoStatusItem<int>(_toolHead._extruder.Messenger, _toolHead._partFan.getRegDutyCycle().ToString(), x => x);
            PartFanEnable = new AgitoStatusItem<ON_OFF>(_toolHead._extruder.Messenger, _toolHead._partFan.getRegEnable().ToString(), x => (ON_OFF)x);
            TouchSensor = new AgitoStatusItem<bool>(touchSensor.Axis, "DInPort", x => (x & 1 << touchSensor.InputNum - 1) != 0);
            ECurrent = new AgitoStatusItem<double>(_toolHead._extruder, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER);
            HCurrent = new AgitoStatusItem<double>(_toolHead._heater, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER);
            HomingStatX = new AgitoStatusItem<HomingStatType>(_toolHead._x, "HomingStat", x => (HomingStatType)x);
            HomingStatY = new AgitoStatusItem<HomingStatType>(_toolHead._y, "HomingStat", x => (HomingStatType)x);
            HomingStatZ = new AgitoStatusItem<HomingStatType>(_toolHead._z, "HomingStat", x => (HomingStatType)x);
            KValue = new AgitoStatusItem<double>(_toolHead._extruder.Messenger, _toolHead._extruder.CncKValue.ToString(), x => x / (double)AuxiliaryConstants.K_VALUE_MULTIPLIER);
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
