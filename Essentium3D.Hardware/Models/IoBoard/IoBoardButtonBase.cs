using Common.Events;
using Common.GatedEvents;
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Models;

namespace Essentium3D.Hardware.Models
{
    public abstract class IoBoardButtonBase : DigitalInputBase
    {
        private int _id = int.MinValue;
        private IoBoardV1 _device;

        public IoBoardButtonBase(int id, GatedEventWithArgs<DigitalStateArgs> eventToSend)
        {
            EventToSend = eventToSend;
            _device = IoBoardV1.Instance;
            _id = id;
            CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, EventToSend, new DigitalStateArgs() { State = eDigitalState.Unknown },
                                           new TaskEvent<MonitorActionArgs>(this, CommonEvents.MonitorAction, new MonitorActionArgs(() => GetState()))));
        }

        private DigitalState LastValue = DigitalState.Unknown;
        public sealed override DigitalState GetState()
        {
            var NewState = DigitalInputOutputBase.FromLogicalState(_device.GetButtonState(_id));
            if (NewState != LastValue)
            {
                CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, EventToSend, new DigitalStateArgs() { State = (eDigitalState) NewState }));
                LastValue = NewState;
            }

            return NewState;
        }
    }
}