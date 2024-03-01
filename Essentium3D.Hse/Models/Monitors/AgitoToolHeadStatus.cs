using Common.Events;
using Common.GatedEvents;
using CommonNet6.Interfaces;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using System;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models.Monitors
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

        public IStatusItem<bool> TouchSensor { get; private set; }

        public IStatusItem<double> XCurrent { get; private set; }

        public IStatusItem<double> YCurrent { get; private set; }

        public IStatusItem<double> ZCurrent { get; private set; }

        public IStatusItem<double> ECurrent { get; private set; }

        public IStatusItem<double> HCurrent { get; private set; }

        public IStatusItem<HomingStatType> HomingStatX { get; private set; }

        public IStatusItem<HomingStatType> HomingStatY { get; private set; }

        public IStatusItem<HomingStatType> HomingStatZ { get; private set; }

        public IStatusItem<MapType> MapTypeX { get; private set; }

        public IStatusItem<MapType> MapTypeY { get; private set; }

        public IStatusItem<MapType> MapTypeZ { get; private set; }

        public IStatusItem<double> Speed => new AgitoStatusItem<double>(_toolHead.X as AgitoMainAxis, "Vel[1]", x => Math.Sqrt(Math.Pow(VelX.Value, 2) + Math.Pow(VelY.Value, 2)));

        public IStatusItem<double> KValue { get; private set; }

        public IStatusItem<MotionReasonType> MotionReasonX { get; private set; }
        public IStatusItem<MotionReasonType> MotionReasonY { get; private set; }
        public IStatusItem<MotionReasonType> MotionReasonZ { get; private set; }
        public IStatusItem<MotionReasonType> MotionReasonE { get; private set; }

        public IStatusItem<MotionStatType> MotionStatusX { get; private set; }
        public IStatusItem<MotionStatType> MotionStatusY { get; private set; }
        public IStatusItem<MotionStatType> MotionStatusZ { get; private set; }
        public IStatusItem<MotionStatType> MotionStatusE { get; private set; }

        protected readonly HseToolheadBase _toolHead;
        protected List<IStatusItem> _statusItems = new List<IStatusItem>();

        public AgitoToolheadStatus(IHsehead toolhead)
        {
            _toolHead = toolhead as HseToolheadBase;

            AgitoDigitalInput touchSensor = _toolHead.TouchSensor as AgitoDigitalInput;

            PositionX = new AgitoStatusItem<double>(_toolHead.X as AgitoMainAxis, "Pos", x => _toolHead.X.ConvertToUserUnits(x), x => new TaskEvent<IntDoubleArgs>(_toolHead, CommonEvents.Position, new IntDoubleArgs() { I = (int)AxisID.X, D = x }));
            PositionY = new AgitoStatusItem<double>(_toolHead.Y as AgitoMainAxis, "Pos", x => _toolHead.Y.ConvertToUserUnits(x), x => new TaskEvent<IntDoubleArgs>(_toolHead, CommonEvents.Position, new IntDoubleArgs() { I = (int)AxisID.Y, D = x }));
            PositionZ = new AgitoStatusItem<double>(_toolHead.Z as AgitoMainAxis, "Pos", x => _toolHead.Z.ConvertToUserUnits(x), x => new TaskEvent<IntDoubleArgs>(_toolHead, CommonEvents.Position, new IntDoubleArgs() { I = (int)AxisID.Z, D = x }));
            PositionE = new AgitoStatusItem<double>(_toolHead.Extruder as AgitoExtruder, "Pos", x => _toolHead.Extruder.ConvertToUserUnits(x), x => new TaskEvent<IntDoubleArgs>(_toolHead, CommonEvents.Position, new IntDoubleArgs() { I = (int)AxisID.E, D = x }));

            VelX = new AgitoStatusItem<double>(_toolHead.X as AgitoMainAxis, "Vel[3]", x => _toolHead.X.ConvertToUserUnits(x), x => new TaskEvent<IntDoubleArgs>(_toolHead, CommonEvents.Velocity, new IntDoubleArgs() { I = (int)AxisID.X, D = x }));
            VelY = new AgitoStatusItem<double>(_toolHead.Y as AgitoMainAxis, "Vel[3]", x => _toolHead.Y.ConvertToUserUnits(x), x => new TaskEvent<IntDoubleArgs>(_toolHead, CommonEvents.Velocity, new IntDoubleArgs() { I = (int)AxisID.Y, D = x }));
            VelZ = new AgitoStatusItem<double>(_toolHead.Z as AgitoMainAxis, "Vel[3]", x => _toolHead.Z.ConvertToUserUnits(x), x => new TaskEvent<IntDoubleArgs>(_toolHead, CommonEvents.Velocity, new IntDoubleArgs() { I = (int)AxisID.Z, D = x }));
            VelE = new AgitoStatusItem<double>(_toolHead.Extruder as AgitoExtruder, "Vel[3]", x => _toolHead.Extruder.ConvertToUserUnits(x), x => new TaskEvent<IntDoubleArgs>(_toolHead, CommonEvents.Velocity, new IntDoubleArgs() { I = (int)AxisID.E, D = x }));

            MotorOnX = new AgitoStatusItem<ON_OFF>(_toolHead.X as AgitoMainAxis, "MotorOn", x => (ON_OFF)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.MotorOn, new Int2String2Args(x) { I = (int)AxisID.X, I2 = (int)x }));
            MotorOnY = new AgitoStatusItem<ON_OFF>(_toolHead.Y as AgitoMainAxis, "MotorOn", x => (ON_OFF)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.MotorOn, new Int2String2Args(x) { I = (int)AxisID.Y, I2 = (int)x }));
            MotorOnZ = new AgitoStatusItem<ON_OFF>(_toolHead.Z as AgitoMainAxis, "MotorOn", x => (ON_OFF)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.MotorOn, new Int2String2Args(x) { I = (int)AxisID.Z, I2 = (int)x }));
            MotorOnE = new AgitoStatusItem<ON_OFF>(_toolHead.Extruder as AgitoExtruder, "MotorOn", x => (ON_OFF)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.MotorOn, new Int2String2Args(x) { I = (int)AxisID.E, I2 = (int)x }));
            HEnable = new AgitoStatusItem<ON_OFF>(_toolHead.Heater as AgitoHeater, "MotorOn", x => (ON_OFF)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.MotorOn, new Int2String2Args(x) { I = (int)AxisID.H0, I2 = (int)x }));

            HTemperature = new AgitoStatusItem<double>((_toolHead.X as AgitoMainAxis).Messenger, (_toolHead.Heater as AgitoHeater).Reg_Temperature.ToString(), x => x * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER, x => new TaskEvent<DoubleArgs>(_toolHead, CommonEvents.H0Temperature, new DoubleArgs() { D = x }));
            HTargetTemperature = new AgitoStatusItem<double>((_toolHead.X as AgitoMainAxis).Messenger, (_toolHead.Heater as AgitoHeater).Reg_TemperatureReference.ToString(), x => x * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER, x => new TaskEvent<DoubleArgs>(_toolHead, CommonEvents.H0TargetTemperature, new DoubleArgs() { D = x }));
            TouchSensor = new AgitoStatusItem<bool>(touchSensor.IOSource, "DInPort", x => (x & 1 << touchSensor.InputNum - 1) != 0, x => new TaskEvent<BoolArgs>(_toolHead, CommonEvents.TouchSensed, new BoolArgs() { B = x }));

            XCurrent = new AgitoStatusItem<double>(_toolHead.X as AgitoMainAxis, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER, x => new TaskEvent<IntDoubleArgs>(_toolHead, CommonEvents.Current, new IntDoubleArgs() { I = (int)AxisID.X, D = x }));
            YCurrent = new AgitoStatusItem<double>(_toolHead.Y as AgitoMainAxis, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER, x => new TaskEvent<IntDoubleArgs>(_toolHead, CommonEvents.Current, new IntDoubleArgs() { I = (int)AxisID.Y, D = x }));
            ZCurrent = new AgitoStatusItem<double>(_toolHead.Z as AgitoMainAxis, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER, x => new TaskEvent<IntDoubleArgs>(_toolHead, CommonEvents.Current, new IntDoubleArgs() { I = (int)AxisID.Z, D = x }));
            ECurrent = new AgitoStatusItem<double>(_toolHead.Extruder as AgitoExtruder, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER, x => new TaskEvent<IntDoubleArgs>(_toolHead, CommonEvents.Current, new IntDoubleArgs() { I = (int)AxisID.E, D = x }));
            HCurrent = new AgitoStatusItem<double>(_toolHead.Heater as AgitoHeater, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER, x => new TaskEvent<IntDoubleArgs>(_toolHead, CommonEvents.Current, new IntDoubleArgs() { I = (int)AxisID.H0, D = x }));

            HomingStatX = new AgitoStatusItem<HomingStatType>(_toolHead.X as AgitoMainAxis, "HomingStat", x => (HomingStatType)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.HomingStat, new Int2String2Args(x) { I = (int)AxisID.X, I2 = (int)x }));
            HomingStatY = new AgitoStatusItem<HomingStatType>(_toolHead.Y as AgitoMainAxis, "HomingStat", x => (HomingStatType)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.HomingStat, new Int2String2Args(x) { I = (int)AxisID.Y, I2 = (int)x }));
            HomingStatZ = new AgitoStatusItem<HomingStatType>(_toolHead.Z as AgitoMainAxis, "HomingStat", x => (HomingStatType)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.HomingStat, new Int2String2Args(x) { I = (int)AxisID.Z, I2 = (int)x }));
            KValue = new AgitoStatusItem<double>((_toolHead.Extruder as AgitoExtruder).Messenger, (_toolHead.Extruder as AgitoExtruder).CncKValue.ToString(), x => x / (double)AuxiliaryConstants.K_VALUE_MULTIPLIER, x => new TaskEvent<DoubleArgs>(_toolHead, CommonEvents.KValue, new DoubleArgs() { D = x }));

            MotionStatusX = new AgitoStatusItem<MotionStatType>(_toolHead.X as AgitoMainAxis, "MotionStat", x => (MotionStatType)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.MotionStatus, new Int2String2Args(x) { I = (int)AxisID.X, I2 = (int)x }));
            MotionStatusY = new AgitoStatusItem<MotionStatType>(_toolHead.Y as AgitoMainAxis, "MotionStat", x => (MotionStatType)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.MotionStatus, new Int2String2Args(x) { I = (int)AxisID.Y, I2 = (int)x }));
            MotionStatusZ = new AgitoStatusItem<MotionStatType>(_toolHead.Z as AgitoMainAxis, "MotionStat", x => (MotionStatType)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.MotionStatus, new Int2String2Args(x) { I = (int)AxisID.Z, I2 = (int)x }));
            MotionStatusE = new AgitoStatusItem<MotionStatType>(_toolHead.Extruder as AgitoExtruder, "MotionStat", x => (MotionStatType)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.MotionStatus, new Int2String2Args(x) { I = (int)AxisID.E, I2 = (int)x }));

            MotionReasonX = new AgitoStatusItem<MotionReasonType>(_toolHead.X as AgitoMainAxis, "MotionReason", x => (MotionReasonType)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.MotionReason, new Int2String2Args(x) { I = (int)AxisID.X, I2 = (int)x }));
            MotionReasonY = new AgitoStatusItem<MotionReasonType>(_toolHead.Y as AgitoMainAxis, "MotionReason", x => (MotionReasonType)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.MotionReason, new Int2String2Args(x) { I = (int)AxisID.Y, I2 = (int)x }));
            MotionReasonZ = new AgitoStatusItem<MotionReasonType>(_toolHead.Z as AgitoMainAxis, "MotionReason", x => (MotionReasonType)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.MotionReason, new Int2String2Args(x) { I = (int)AxisID.Z, I2 = (int)x }));
            MotionReasonE = new AgitoStatusItem<MotionReasonType>(_toolHead.Extruder as AgitoExtruder, "MotionReason", x => (MotionReasonType)x, x => new TaskEvent<Int2String2Args>(_toolHead, CommonEvents.MotionReason, new Int2String2Args(x) { I = (int)AxisID.E, I2 = (int)x }));

            MapTypeX = new AgitoStatusItem<MapType>(_toolHead.X as AgitoMainAxis, "MapType", x => (MapType)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.MapType, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x }));
            MapTypeY = new AgitoStatusItem<MapType>(_toolHead.Y as AgitoMainAxis, "MapType", x => (MapType)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.MapType, new IntIntArgs() { I = (int)AxisID.Y, I2 = (int)x }));
            MapTypeZ = new AgitoStatusItem<MapType>(_toolHead.Z as AgitoMainAxis, "MapType", x => (MapType)x, x => new TaskEvent<IntIntArgs>(_toolHead, CommonEvents.MapType, new IntIntArgs() { I = (int)AxisID.Z, I2 = (int)x }));
        }

        public List<IStatusItem> CreateStatusList()
        {

            _statusItems = new List<IStatusItem>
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
                MapTypeX, MapTypeY, MapTypeZ,
                XCurrent,
                YCurrent,
                ZCurrent,
            };
            return _statusItems;
        }


        public List<IStatusItem> GetStatusSnapshot()
        {
            return _statusItems;

        }
    }
}
