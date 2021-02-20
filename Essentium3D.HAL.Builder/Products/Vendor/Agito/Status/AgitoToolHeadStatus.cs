using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{
    public class AgitoToolHeadStatus : IToolHeadStatus
    {
        public IStatusItem<double> PositionX { get; private set; }

        public IStatusItem<double> PositionY { get; private set; }

        public IStatusItem<double> PositionZ { get; private set; }

        public IStatusItem<double> PositionE { get; private set; }

        public IStatusItem<double> VelX { get; private set; }

        public IStatusItem<double> VelY { get; private set; }

        public IStatusItem<double> VelZ { get; private set; }

        public IStatusItem<double> VelE { get; private set; }

        public IStatusItem<double> HTemperature { get; private set; }

        public IStatusItem<double> HTargetTemperature { get; private set; }

        public IStatusItem<ON_OFF> HEnable { get; private set; }

        public IStatusItem<int> PartFanDuty { get; private set; }

        public IStatusItem<ON_OFF> PartFanEnable { get; private set; }

        public IStatusItem<bool> TouchSensor { get; private set; }

        public IStatusItem<double> ECurrent { get; private set; }

        public IStatusItem<double> HCurrent { get; private set; }

        public IStatusItem<HomingStatType> HomingStatX { get; private set; }

        public IStatusItem<HomingStatType> HomingStatY { get; private set; }

        public IStatusItem<HomingStatType> HomingStatZ { get; private set; }

        public IStatusItem<double> Speed => new AgitoStatusItem<double>(_toolHead._x, "Vel[1]", x =>Math.Sqrt(Math.Pow(VelX.Value, 2) + Math.Pow(VelY.Value, 2)));

        public IStatusItem<StatReg> StatRegX { get; private set; }
        public IStatusItem<StatReg> StatRegY { get; private set; }
        public IStatusItem<StatReg> StatRegZ { get; private set; }
        public IStatusItem<StatReg> StatRegE { get; private set; }
        public IStatusItem<StatReg> StatRegH { get; private set; }

        private readonly AgitoToolhead _toolHead;

        public AgitoToolHeadStatus(AgitoToolhead toolhead)
        {
            _toolHead = toolhead;
        }

        public List<IStatusItemBase> CreateStatusList()
        {

            DigitalInput touchSensor = _toolHead.TouchSensor as DigitalInput;
            DigitalInput hozzleSafety = _toolHead.HozzleSafetyStatus as DigitalInput;

            PositionX = new AgitoStatusItem<double>(_toolHead._x, "Pos", x => _toolHead._x.ConvertToUserUnits(x));
            PositionY = new AgitoStatusItem<double>(_toolHead._y, "Pos", x => _toolHead._y.ConvertToUserUnits(x));
            PositionZ = new AgitoStatusItem<double>(_toolHead._z, "Pos", x =>_toolHead._z.ConvertToUserUnits(x));
            PositionE = new AgitoStatusItem<double>(_toolHead._extruder, "Pos", x => _toolHead._extruder.ConvertToUserUnits(x));
            VelX = new AgitoStatusItem<double>(_toolHead._x, "Vel[1]", x =>_toolHead._x.ConvertToUserUnits(x));
            VelY = new AgitoStatusItem<double>(_toolHead._y, "Vel[1]", x => _toolHead._y.ConvertToUserUnits(x));
            VelZ = new AgitoStatusItem<double>(_toolHead._z, "Vel[1]", x =>_toolHead._z.ConvertToUserUnits(x));
            VelE = new AgitoStatusItem<double>(_toolHead._extruder, "Vel[1]", x =>  _toolHead._extruder.ConvertToUserUnits(x));
            HTemperature = new AgitoStatusItem<double>(_toolHead._x.Messenger, _toolHead._heater.Reg_Temperature.ToString(), x => x * AuxiliaryConstants.milliC_TO_C_MULTIPLIER);
            HTargetTemperature = new AgitoStatusItem<double>(_toolHead._x.Messenger, _toolHead._heater.Reg_TemperatureReference.ToString(), x => x * AuxiliaryConstants.milliC_TO_C_MULTIPLIER);
            HEnable = new AgitoStatusItem<ON_OFF>(_toolHead._heater, "MotorOn", x => (ON_OFF)x);
            PartFanDuty = new AgitoStatusItem<int>(_toolHead._extruder.Messenger, _toolHead._partFan.getRegDutyCycle().ToString(), x => x);
            PartFanEnable = new AgitoStatusItem<ON_OFF>(_toolHead._extruder.Messenger, _toolHead._partFan.getRegEnable().ToString(), x => (ON_OFF)x);
            TouchSensor = new AgitoStatusItem<bool>(touchSensor.Axis, "DInPort", x => (x & (1 << touchSensor.InputNum - 1)) != 0);
            ECurrent = new AgitoStatusItem<double>(_toolHead._extruder, "MotorCurr", x => x * AuxiliaryConstants.milliA_TO_A_MULTIPLIER);
            HCurrent = new AgitoStatusItem<double>(_toolHead._heater, "MotorCurr", x => x * AuxiliaryConstants.milliA_TO_A_MULTIPLIER);
            HomingStatX = new AgitoStatusItem<HomingStatType>(_toolHead._x, "HomingStat", x => (HomingStatType)x);
            HomingStatY = new AgitoStatusItem<HomingStatType>(_toolHead._y, "HomingStat", x => (HomingStatType)x);
            HomingStatZ = new AgitoStatusItem<HomingStatType>(_toolHead._z, "HomingStat", x => (HomingStatType)x);
            StatRegX = new AgitoStatusItem<StatReg>(_toolHead._x, "StatReg", x => (StatReg)x);
            StatRegY = new AgitoStatusItem<StatReg>(_toolHead._y, "StatReg", x => (StatReg)x);
            StatRegZ = new AgitoStatusItem<StatReg>(_toolHead._z, "StatReg", x => (StatReg)x);
            StatRegE = new AgitoStatusItem<StatReg>(_toolHead._extruder, "StatReg", x => (StatReg)x);
            StatRegH = new AgitoStatusItem<StatReg>(_toolHead._heater, "StatReg", x => (StatReg)x);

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
                StatRegX,
                StatRegY,
                StatRegZ,
                StatRegE,
                StatRegH,
            };
            return statusItems;
        }
    }
}
