using Common.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Models;
using System.Collections.Generic;
using Essentium3D.Hse.Models.Monitors;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Interfaces.ToolHeads;
using CommonNet6.Interfaces;
using Essentium3D.Hse.Interfaces.Monitors;

namespace Essentium3D.Hse240.Models
{
    public class Hse240ToolheadStatus : AgitoToolheadStatus
    {
        Registers _registers240 { get; } = new Registers();
        public IStatusItem<double> H1Temperature { get; private set; }

        public IStatusItem<double> H1TargetTemperature { get; private set; }

        public IStatusItem<ON_OFF> H1Enable { get; private set; }

        public IStatusItem<double> H1Current { get; private set; }

        public IStatusItem<int> ActiveToolhead { get; private set; }

        public IStatusItem<bool> TouchSensor1 { get; private set; }


        private readonly HseToolheadBase _toolHead1;

        public Hse240ToolheadStatus(List<IHsehead> toolhead) : base(toolhead[0])
        {
            _toolHead1 = toolhead[1] as HseToolheadBase;
        }

        public List<IStatusItem> CreateStatusList()
        {
            _statusItems = base.CreateStatusList();

            ActiveToolhead = new AgitoStatusItem<int>((_toolHead1.Extruder as AgitoExtruder).Messenger, _registers240.Controller101.ACTIVE_TOOL_HEAD, x => x, x=> new TaskEvent<IntArgs>(_toolHead1, CommonEvents.ActiveToolhead, new IntArgs() { I = x}));
            PositionE = new AgitoStatusItem<double>(_toolHead.Extruder as AgitoExtruder, "Pos", x => _toolHead.Extruder.ConvertToUserUnits(x), x => new TaskEvent<IntDoubleArgs>(_toolHead, CommonEvents.ExtruderPosition, new IntDoubleArgs() { I = ActiveToolhead.Value, D = x }));
            AgitoDigitalInput touchSensor = _toolHead1.TouchSensor as AgitoDigitalInput;
            TouchSensor1 = new AgitoStatusItem<bool>(touchSensor.IOSource, "DInPort", x => (x & 1 << touchSensor.InputNum - 1) != 0, x => new TaskEvent<BoolArgs>(_toolHead1, CommonEvents.TouchSensed1, new BoolArgs() { B = x }));
            H1Temperature = new AgitoStatusItem<double>((_toolHead1.X as AgitoMainAxis).Messenger, (_toolHead1.Heater as AgitoHeater).Reg_Temperature.ToString(), x => x * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER, x => new TaskEvent<DoubleArgs>(_toolHead1, CommonEvents.H1Temperature, new DoubleArgs() { D = x }));
            H1TargetTemperature = new AgitoStatusItem<double>((_toolHead1.X as AgitoMainAxis).Messenger, (_toolHead1.Heater as AgitoHeater).Reg_TemperatureReference.ToString(), x => x * AuxiliaryConstants.MILLI_C_TO_C_MULTIPLIER, x => new TaskEvent<DoubleArgs>(_toolHead1, CommonEvents.H1TargetTemperature, new DoubleArgs() { D = x }));
            H1Enable = new AgitoStatusItem<ON_OFF>(_toolHead1.Heater as AgitoHeater, "MotorOn", x => (ON_OFF)x, x => new TaskEvent<Int2String2Args>(_toolHead1, CommonEvents.MotorOn, new Int2String2Args(x) { I = (int)AxisID.H1, I2 = (int)x }));
            H1Current = new AgitoStatusItem<double>(_toolHead1.Heater as AgitoHeater, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER, 
                                                    x => new TaskEvent<IntDoubleArgs>(_toolHead1, CommonEvents.Current, new IntDoubleArgs() { I = (int)AxisID.H1, D = x }));
            
            _statusItems.Add(H1Temperature);
            _statusItems.Add(H1TargetTemperature);
            _statusItems.Add(H1Enable);
            _statusItems.Add(H1Current);
            _statusItems.Add(TouchSensor1);
            _statusItems.Add(ActiveToolhead);
            if(_statusItems.Contains(PositionE))
                _statusItems.Remove(PositionE);
            _statusItems.Add(PositionE);

            return _statusItems;
        }
    }
}
