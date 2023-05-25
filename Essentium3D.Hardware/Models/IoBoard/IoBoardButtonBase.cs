using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Models;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    public abstract class IoBoardButtonBase : DigitalInputBase
    {
        private int _id = int.MinValue;
        private IoBoardV1 _device;

        public IoBoardButtonBase(int id, GatedEventWithArgs<DigitalStateArgs> eventToSend)
        {
            EventToSend = eventToSend;
            _log = log4net.LogManager.GetLogger(Describe());

            _device = IoBoardV1.Instance;
            _id = id;
            CommonEvents.Processor.AddTask(new TaskEvent(this, EventToSend, new DigitalStateArgs() { State = eDigitalState.Unknown },
                                           new TaskEvent(this, AppEvents.MonitorAction, new MonitorActionArgs(() => GetState()))));
        }

        private DigitalState LastValue = DigitalState.Unknown;
        public sealed override DigitalState GetState()
        {
            var NewState = DigitalInputOutputBase.FromLogicalState(_device.GetButtonState(_id));
            if (NewState != LastValue)
            {
                CommonEvents.Processor.AddTask(new TaskEvent(this, EventToSend, new DigitalStateArgs() { State = (eDigitalState) NewState }));
                LastValue = NewState;
            }

            return NewState;
        }
    }
}