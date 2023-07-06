using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Interfaces;
using System.Collections.Generic;
using Essentium3D.Storage.Model.MaterialManagment;

namespace Essentium3D.Hse240.Models
{
    public class Hse240ToolheadStatus : AgitoToolheadStatus
    {
        Registers _registers240 { get; } = new Registers();
        public IStatusItem<double> H1Temperature { get; private set; }

        public IStatusItem<double> H1TargetTemperature { get; private set; }

        public IStatusItem<ON_OFF> H1Enable { get; private set; }

        public IStatusItem<int> PartFan1Duty { get; private set; }

        public IStatusItem<ON_OFF> PartFan1Enable { get; private set; }

        public IStatusItem<double> H1Current { get; private set; }

        public IStatusItem<int> ActiveToolhead { get; private set; }

        public IStatusItem<bool> TouchSensor1 { get; private set; }

        private readonly AgitoToolheadBase _toolHead1;

        public Hse240ToolheadStatus(List<AgitoToolheadBase> toolhead) : base(toolhead[0])
        {
            _toolHead1 = toolhead[1];
        }

        public List<IStatusItem> CreateStatusList()
        {
            List<IStatusItem> statusItems = base.CreateStatusList();

            ActiveToolhead = new AgitoStatusItem<int>((_toolHead1.Extruder as AgitoExtruder).Messenger, _registers240.Controller101.ACTIVE_TOOL_HEAD, x => x, x=> new TaskEvent(_toolHead1, AppEvents.ActiveToolhead, new IntArgs() { I = x}));
            PositionE = new AgitoStatusItem<double>(_toolHead.Extruder as AgitoExtruder, "Pos", x => _toolHead.Extruder.ConvertToUserUnits(x), x => new TaskEvent(_toolHead, AppEvents.ExtruderPosition, new IntDoubleArgs() { I = ActiveToolhead.Value, D = x }));
            AgitoDigitalInput touchSensor = _toolHead1.TouchSensor as AgitoDigitalInput;
            TouchSensor1 = new AgitoStatusItem<bool>(touchSensor.Axis, "DInPort", x => (x & 1 << touchSensor.InputNum - 1) != 0, x => new TaskEvent(_toolHead1, AppEvents.TouchSensed1, new BoolArgs() { B = x }));
            H1Temperature = new AgitoStatusItem<double>((_toolHead1.X as AgitoMainAxis).Messenger, (_toolHead1.Heater as AgitoHeater).Reg_Temperature.ToString(), x => x * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER, x => new TaskEvent(_toolHead1, AppEvents.H1Temperature, new DoubleArgs() { D = x }));
            H1TargetTemperature = new AgitoStatusItem<double>((_toolHead1.X as AgitoMainAxis).Messenger, (_toolHead1.Heater as AgitoHeater).Reg_TemperatureReference.ToString(), x => x * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER, x => new TaskEvent(_toolHead1, AppEvents.H1TargetTemperature, new DoubleArgs() { D = x }));
            H1Enable = new AgitoStatusItem<ON_OFF>(_toolHead1.Heater as AgitoHeater, "MotorOn", x => (ON_OFF)x, x => new TaskEvent(_toolHead1, AppEvents.MotorOn, new Int2String2Args(x) { I = (int)AxisID.H1, I2 = (int)x }));
            H1Current = new AgitoStatusItem<double>(_toolHead1.Heater as AgitoHeater, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER, x => new TaskEvent(_toolHead1, AppEvents.Current, new IntDoubleArgs() { I = (int)AxisID.H1, D = x }));
            PartFan1Duty = new AgitoStatusItem<int>((_toolHead1.Extruder as AgitoExtruder).Messenger, (_toolHead1.PartFan as AgitoSlowPwm).getRegDutyCycle().ToString(), x => x, x => new TaskEvent(_toolHead1, AppEvents.PartFan1Duty, new IntArgs() { I = x }));
            PartFan1Enable = new AgitoStatusItem<ON_OFF>((_toolHead1.Extruder as AgitoExtruder).Messenger, (_toolHead1.PartFan as AgitoSlowPwm).getRegEnable().ToString(), x => (ON_OFF)x, x => new TaskEvent(_toolHead1, AppEvents.PartFanEnable, new Int2String2Args(x) { I = (int)AxisID.H1, I2 = (int)x }));

            statusItems.Add(H1Temperature);
            statusItems.Add(H1TargetTemperature);
            statusItems.Add(H1Enable);
            statusItems.Add(H1Current);
            statusItems.Add(PartFan1Duty);
            statusItems.Add(PartFan1Enable);
            statusItems.Add(TouchSensor1);
            statusItems.Add(ActiveToolhead);
            if(statusItems.Contains(PositionE))
                statusItems.Remove(PositionE);
            statusItems.Add(PositionE);

            return statusItems;
        }
    }
}
