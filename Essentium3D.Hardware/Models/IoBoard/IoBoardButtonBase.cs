using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Models;
using Common.Events;
using Common.GatedEvents;
using CommonApp;

namespace Essentium3D.Hardware.Models
{
    public abstract class IoBoardButtonBase : DigitalInputBase
    {
        private int _id = int.MinValue;
        private IoBoardV1 _device;

        public IoBoardButtonBase(int id)
        {
            _device = IoBoardV1.Instance;
            _id = id;
            CommonEvents.Processor.AddTask(new TaskEvent(this, EventToSend, new DigitalStateArgs() { State = eDigitalState.Unknown }));
        }

        public sealed override DigitalState GetState()
        {
            var NewState = DigitalInputOutputBase.FromLogicalState(_device.GetButtonState(_id));
            if (NewState != LastValue)
            {
                CommonEvents.Processor.AddTask(new TaskEvent(this, EventToSend, new DigitalStateArgs() { State = (eDigitalState) NewState }));
            }

            return NewState;
        }
    }
}