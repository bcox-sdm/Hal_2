using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces;
using System;
using System.Collections.Generic;


namespace Essentium3D.Hse.Models
{
    public class AgitoToolheadStatus : IHSEToolStatus
    {
        public IStatusItem<double> PositionX { get; private set; }

        public IStatusItem<double> PositionY { get; private set; }

        public IStatusItem<double> PositionZ { get; private set; }

        public IStatusItem<double> PositionE { get; protected set; }

        public IStatusItem<double> VelX { get; private set; }

        public IStatusItem<double> VelY { get; private set; }

        public IStatusItem<double> VelZ { get; private set; }

        public IStatusItem<double> VelE { get; private set; }

        public IStatusItem<double> HTemperature { get; private set; }

        public IStatusItem<double> HTargetTemperature { get; private set; }

        public IStatusItem<ON_OFF> MotorOnX { get; private set; }
        public IStatusItem<ON_OFF> MotorOnY { get; private set; }
        public IStatusItem<ON_OFF> MotorOnZ { get; private set; }
        public IStatusItem<ON_OFF> MotorOnE { get; private set; }
        public IStatusItem<ON_OFF> HEnable { get; private set; }

        public IStatusItem<int> PartFanDuty { get; private set; }

        public IStatusItem<ON_OFF> PartFanEnable { get; private set; }

        public IStatusItem<bool> TouchSensor { get; private set; }

        public IStatusItem<double> ECurrent { get; private set; }

        public IStatusItem<double> HCurrent { get; private set; }

        public IStatusItem<HomingStatType> HomingStatX { get; private set; }

        public IStatusItem<HomingStatType> HomingStatY { get; private set; }

        public IStatusItem<HomingStatType> HomingStatZ { get; private set; }

        public IStatusItem<double> Speed => new AgitoStatusItem<double>((_toolHead.X as AgitoMainAxis), "Vel[1]", x => Math.Sqrt(Math.Pow(VelX.Value, 2) + Math.Pow(VelY.Value, 2)));

        public IStatusItem<double> KValue { get; private set; }

        public IStatusItem<MotionReasonType> MotionReasonX { get; private set; }
        public IStatusItem<MotionReasonType> MotionReasonY { get; private set; }
        public IStatusItem<MotionReasonType> MotionReasonZ { get; private set; }
        public IStatusItem<MotionReasonType> MotionReasonE { get; private set; }

        public IStatusItem<MotionStatType> MotionStatusX { get; private set; }
        public IStatusItem<MotionStatType> MotionStatusY { get; private set; }
        public IStatusItem<MotionStatType> MotionStatusZ { get; private set; }
        public IStatusItem<MotionStatType> MotionStatusE { get; private set; }

        protected readonly AgitoToolheadBase _toolHead;

        public AgitoToolheadStatus(AgitoToolheadBase toolhead)
        {
            _toolHead = toolhead;
        }

        public List<IStatusItem> CreateStatusList()
        {

            AgitoDigitalInput touchSensor = _toolHead.TouchSensor as AgitoDigitalInput;
            AgitoDigitalInput hozzleSafety = _toolHead.HozzleSafetyStatus as AgitoDigitalInput;

            PositionX = new AgitoStatusItem<double>(_toolHead.X as AgitoMainAxis, "Pos", x => _toolHead.X.ConvertToUserUnits(x), x => new TaskEvent(_toolHead, AppEvents.Position, new IntDoubleArgs() { I = (int) AxisID.X, D = x }));
            PositionY = new AgitoStatusItem<double>(_toolHead.Y as AgitoMainAxis, "Pos", x => _toolHead.Y.ConvertToUserUnits(x), x => new TaskEvent(_toolHead, AppEvents.Position, new IntDoubleArgs() { I = (int)AxisID.Y, D = x }));
            PositionZ = new AgitoStatusItem<double>(_toolHead.Z as AgitoMainAxis, "Pos", x => _toolHead.Z.ConvertToUserUnits(x), x => new TaskEvent(_toolHead, AppEvents.Position, new IntDoubleArgs() { I = (int)AxisID.Z, D = x }));
            PositionE = new AgitoStatusItem<double>(_toolHead.Extruder as AgitoExtruder, "Pos", x => _toolHead.Extruder.ConvertToUserUnits(x), x => new TaskEvent(_toolHead, AppEvents.Position, new IntDoubleArgs() { I = (int)AxisID.E, D = x }));
            VelX = new AgitoStatusItem<double>(_toolHead.X as AgitoMainAxis, "Vel[3]", x => _toolHead.X.ConvertToUserUnits(x), x => new TaskEvent(_toolHead, AppEvents.Velocity, new IntDoubleArgs() { I = (int)AxisID.X, D = x }));
            VelY = new AgitoStatusItem<double>(_toolHead.Y as AgitoMainAxis, "Vel[3]", x => _toolHead.Y.ConvertToUserUnits(x), x => new TaskEvent(_toolHead, AppEvents.Velocity, new IntDoubleArgs() { I = (int)AxisID.Y, D = x }));
            VelZ = new AgitoStatusItem<double>(_toolHead.Z as AgitoMainAxis, "Vel[3]", x => _toolHead.Z.ConvertToUserUnits(x), x => new TaskEvent(_toolHead, AppEvents.Velocity, new IntDoubleArgs() { I = (int)AxisID.Z, D = x }));
            VelE = new AgitoStatusItem<double>(_toolHead.Extruder as AgitoExtruder, "Vel[3]", x => _toolHead.Extruder.ConvertToUserUnits(x), x => new TaskEvent(_toolHead, AppEvents.Velocity, new IntDoubleArgs() { I = (int)AxisID.E, D = x }));
            MotorOnX = new AgitoStatusItem<ON_OFF>(_toolHead.X as AgitoMainAxis, "MotorOn", x => (ON_OFF)x, x => new TaskEvent(_toolHead, AppEvents.MotorOn, new Int2String2Args(x) { I = (int)AxisID.X, I2 = (int)x }));
            MotorOnY = new AgitoStatusItem<ON_OFF>(_toolHead.Y as AgitoMainAxis, "MotorOn", x => (ON_OFF)x, x => new TaskEvent(_toolHead, AppEvents.MotorOn, new Int2String2Args(x) { I = (int)AxisID.Y, I2 = (int)x }));
            MotorOnZ = new AgitoStatusItem<ON_OFF>(_toolHead.Z as AgitoMainAxis, "MotorOn", x => (ON_OFF)x, x => new TaskEvent(_toolHead, AppEvents.MotorOn, new Int2String2Args(x) { I = (int)AxisID.Z, I2 = (int)x }));
            MotorOnE = new AgitoStatusItem<ON_OFF>(_toolHead.Extruder as AgitoExtruder, "MotorOn", x => (ON_OFF)x, x => new TaskEvent(_toolHead, AppEvents.MotorOn, new Int2String2Args(x) { I = (int)AxisID.E, I2 = (int)x }));
            HEnable = new AgitoStatusItem<ON_OFF>(_toolHead.Heater as AgitoHeater, "MotorOn", x => (ON_OFF)x, x => new TaskEvent(_toolHead, AppEvents.MotorOn, new Int2String2Args(x) { I = (int)AxisID.H0, I2 = (int)x }));
            HTemperature = new AgitoStatusItem<double>((_toolHead.X as AgitoMainAxis).Messenger, (_toolHead.Heater as AgitoHeater).Reg_Temperature.ToString(), x => x * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER, x => new TaskEvent(_toolHead, AppEvents.H0Temperature, new DoubleArgs() { D = x }));
            HTargetTemperature = new AgitoStatusItem<double>((_toolHead.X as AgitoMainAxis).Messenger, (_toolHead.Heater as AgitoHeater).Reg_TemperatureReference.ToString(), x => x * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER, x => new TaskEvent(_toolHead, AppEvents.H0TargetTemperature, new DoubleArgs() { D = x }));
            PartFanDuty = new AgitoStatusItem<int>((_toolHead.Extruder as AgitoExtruder).Messenger, (_toolHead.PartFan as AgitoSlowPwm).getRegDutyCycle().ToString(), x => x, x => new TaskEvent(_toolHead, AppEvents.PartFanDuty, new IntArgs() { I = x }));
            PartFanEnable = new AgitoStatusItem<ON_OFF>((_toolHead.Extruder as AgitoExtruder).Messenger, (_toolHead.PartFan as AgitoSlowPwm).getRegEnable().ToString(), x => (ON_OFF)x, x => new TaskEvent(_toolHead, AppEvents.PartFanEnable, new Int2String2Args(x) { I = (int)AxisID.H0, I2 = (int)x }));
            TouchSensor = new AgitoStatusItem<bool>(touchSensor.Axis, "DInPort", x => (x & 1 << touchSensor.InputNum - 1) != 0, x => new TaskEvent(_toolHead, AppEvents.TouchSensed, new BoolArgs() { B = x }));
            ECurrent = new AgitoStatusItem<double>(_toolHead.Extruder as AgitoExtruder, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER, x => new TaskEvent(_toolHead, AppEvents.Current, new IntDoubleArgs() { I = (int)AxisID.E, D = x }));
            HCurrent = new AgitoStatusItem<double>(_toolHead.Heater as AgitoHeater, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER, x => new TaskEvent(_toolHead, AppEvents.Current, new IntDoubleArgs() { I = (int)AxisID.H0, D = x }));
            HomingStatX = new AgitoStatusItem<HomingStatType>(_toolHead.X as AgitoMainAxis, "HomingStat", x => (HomingStatType)x, x => new TaskEvent(_toolHead, AppEvents.HomingStatX, new IntArgs() { I = (int)x }));
            HomingStatY = new AgitoStatusItem<HomingStatType>(_toolHead.Y as AgitoMainAxis, "HomingStat", x => (HomingStatType)x, x => new TaskEvent(_toolHead, AppEvents.HomingStatY, new IntArgs() { I = (int)x }));
            HomingStatZ = new AgitoStatusItem<HomingStatType>(_toolHead.Z as AgitoMainAxis, "HomingStat", x => (HomingStatType)x, x => new TaskEvent(_toolHead, AppEvents.HomingStatZ, new IntArgs() { I = (int)x }));
            KValue = new AgitoStatusItem<double>((_toolHead.Extruder as AgitoExtruder).Messenger, (_toolHead.Extruder as AgitoExtruder).CncKValue.ToString(), x => x / (double)AuxiliaryConstants.K_VALUE_MULTIPLIER, x => new TaskEvent(_toolHead, AppEvents.KValue, new DoubleArgs() { D = x }));
            MotionStatusX = new AgitoStatusItem<MotionStatType>(_toolHead.X as AgitoMainAxis, "MotionStat", x => (MotionStatType)(x), x => new TaskEvent(_toolHead, AppEvents.MotionStatus, new Int2String2Args((x & MotionStatType.InMotion)) { I = (int)AxisID.X, I2 = (int)(x & MotionStatType.InMotion)  }));
            MotionStatusY = new AgitoStatusItem<MotionStatType>(_toolHead.Y as AgitoMainAxis, "MotionStat", x => (MotionStatType)(x), x => new TaskEvent(_toolHead, AppEvents.MotionStatus, new Int2String2Args((x & MotionStatType.InMotion)) { I = (int)AxisID.Y, I2 = (int)(x & MotionStatType.InMotion) }));
            MotionStatusZ = new AgitoStatusItem<MotionStatType>(_toolHead.Z as AgitoMainAxis, "MotionStat", x => (MotionStatType)(x), x => new TaskEvent(_toolHead, AppEvents.MotionStatus, new Int2String2Args((x & MotionStatType.InMotion)) { I = (int)AxisID.Z, I2 = (int)(x & MotionStatType.InMotion) }));
            MotionStatusE = new AgitoStatusItem<MotionStatType>(_toolHead.Extruder as AgitoExtruder, "MotionStat", x => (MotionStatType)(x), x => new TaskEvent(_toolHead, AppEvents.MotionStatus, new Int2String2Args((x & MotionStatType.InMotion)) { I = (int)AxisID.E, I2 = (int)(x & MotionStatType.InMotion) }));
            MotionReasonX = new AgitoStatusItem<MotionReasonType>(_toolHead.X as AgitoMainAxis, "MotionReason", x => (MotionReasonType)(x), x => new TaskEvent(_toolHead, AppEvents.MotionReason, new Int2String2Args(x) { I = (int)AxisID.X, I2 = (int)x }));
            MotionReasonY = new AgitoStatusItem<MotionReasonType>(_toolHead.Y as AgitoMainAxis, "MotionReason", x => (MotionReasonType)(x), x => new TaskEvent(_toolHead, AppEvents.MotionReason, new Int2String2Args(x) { I = (int)AxisID.Y, I2 = (int)x }));
            MotionReasonZ = new AgitoStatusItem<MotionReasonType>(_toolHead.Z as AgitoMainAxis, "MotionReason", x => (MotionReasonType)(x), x => new TaskEvent(_toolHead, AppEvents.MotionReason, new Int2String2Args(x) { I = (int)AxisID.Z, I2 = (int)x }));
            MotionReasonE = new AgitoStatusItem<MotionReasonType>(_toolHead.Extruder as AgitoExtruder, "MotionReason", x => (MotionReasonType)(x), x => new TaskEvent(_toolHead, AppEvents.MotionReason, new Int2String2Args(x) { I = (int)AxisID.E, I2 = (int)x }));
            List<IStatusItem> statusItems = new List<IStatusItem>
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
                MotorOnX,
                MotorOnY,
                MotorOnZ,
                MotorOnE,
                HEnable,
                PartFanDuty,
                PartFanEnable,
                TouchSensor,
                ECurrent,
                HCurrent,
                HomingStatX,
                HomingStatY,
                HomingStatZ,
                KValue,
                MotionStatusX,
                MotionStatusY,
                MotionStatusZ,
                MotionStatusE,
                MotionReasonX,
                MotionReasonY,
                MotionReasonZ,
                MotionReasonE,
            };
            return statusItems;
        }
    }
}
