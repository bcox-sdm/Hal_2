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

        protected IoBoardBuildVolumeLightBase(Light channel)
        {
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

            switch (state)
            {
                case LightState.Off:
                    return DigitalState.Low;
                case LightState.On:
                    return DigitalState.High;
                default:
                    throw new System.Exception($"Encountered unhandled state {state}.");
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