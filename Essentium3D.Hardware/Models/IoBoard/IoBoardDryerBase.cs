using Common.Events;
using Common.GatedEvents;
using CommonApp;
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Extensions;
using Essentium3D.Support.Models;

namespace Essentium3D.Hardware.Models
{
    public abstract class IoBoardDryerBase : DigitalInputOutputBase
    {
        private IoBoardV1 _device;
        private int _id;

        public IoBoardDryerBase(int id, GatedEventWithArgs<DigitalStateArgs> eventToSend)
        {
            EventToSend = eventToSend;
            _log = log4net.LogManager.GetLogger(Describe());

            _device = IoBoardV1.Instance;
            _id = id;

            CommonEvents.Processor.AddTask(new TaskEvent(this, EventToSend, new DigitalStateArgs() { State = eDigitalState.Unknown }));
        }

        public sealed override void SetState(DigitalState state)
        {
            _device.SetDryerEnable(_id, state.ToLogicalState());
            CommonEvents.Processor.AddTask(new TaskEvent(this, EventToSend, new DigitalStateArgs() { State = (eDigitalState)state }));
        }

        public sealed override DigitalState GetState()
        {
            var state = _device.GetDryerEnabled(_id);

            return FromLogicalState(state);
        }
    }
}