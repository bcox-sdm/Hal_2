using Common.Events;
using Common.GatedEvents;
using CommonApp;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.Support.Models;
using Essentium3D.Support.Enumerations;

namespace Essentium3D.Hardware.Models
{
    public abstract class IoBoardBuildVolumeLightBase : DigitalInputOutputBase
    {
        private IoBoardV1 _device;
        private Light _channel;

        protected IoBoardBuildVolumeLightBase(Light channel, GatedEventWithArgs<DigitalStateArgs> eventToSend)
        {
            EventToSend = eventToSend;
            _log = log4net.LogManager.GetLogger(Describe());

            _device = IoBoardV1.Instance;
            _channel = channel;
            CommonEvents.Processor.AddTask(new TaskEvent(this, EventToSend, new DigitalStateArgs() { State = eDigitalState.Unknown }));
            EventToSend.Event += EventHandler;
        }

        public override void SetState(DigitalState state)
        {
            var outputState = state == DigitalState.High ? LightState.On : LightState.Off;

            _device.SetLightState(_channel, outputState);
            CommonEvents.Processor.AddTask(new TaskEvent(this, EventToSend, new DigitalStateArgs() { State = (eDigitalState) state }));
        }

        public override DigitalState GetState()
        {
            var state = _device.GetLightState(_channel);

            DigitalState CurrentState;
            switch (state)
            {
                case LightState.Off:
                    CurrentState = DigitalState.Low;
                    break;
                case LightState.On:
                    CurrentState = DigitalState.High;
                    break;
                default:
                    throw new System.Exception($"Encountered unhandled state {state}.");
            }
            CommonEvents.Processor.AddTask(new TaskEvent(this, EventToSend, new DigitalStateArgs() { State = (eDigitalState) CurrentState }));
            return CurrentState;
        }

        private void EventHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Sender != this)
            {
                SetState((DigitalState) Args.State);
            }
        }
    }
}