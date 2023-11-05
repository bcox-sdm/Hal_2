using Common.Events;
using Common.GatedEvents;
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Models;
using Google.Protobuf;
using System;
using System.Collections.Generic;

namespace Essentium3D.Hardware.Models
{
    public abstract class IoBoardDoorBase : DoorBase
    {
        private IoBoardV1 _device;
        private Dictionary<DigitalState, Support.Enumerations.DoorState> DigitalStateToDoorState;
        private Dictionary<Support.Enumerations.DoorState, DigitalState> DoorStateToDigitalState;

        public IoBoardDoorBase(GatedEventWithArgs<DigitalStateArgs> eventToSend)
        {
            EventToSend = eventToSend;
            _device = IoBoardV1.Instance;

            DigitalStateToDoorState = new Dictionary<DigitalState, Support.Enumerations.DoorState>()
            {
                [DigitalState.Unknown] = Support.Enumerations.DoorState.Unknown,
                [DigitalState.High] = Support.Enumerations.DoorState.Open,
                [DigitalState.Low] = Support.Enumerations.DoorState.Closed,
            };

            DoorStateToDigitalState = new Dictionary<Support.Enumerations.DoorState, DigitalState>()
            {
                [Support.Enumerations.DoorState.Unknown] = DigitalState.Unknown,
                [Support.Enumerations.DoorState.Open] = DigitalState.High,
                [Support.Enumerations.DoorState.Closed] = DigitalState.Low,
            };

            CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, EventToSend, new DigitalStateArgs() { State = eDigitalState.Unknown },
                                           new TaskEvent<MonitorActionArgs>(this, CommonEvents.MonitorAction, new MonitorActionArgs(() => GetState()))));

            GatedEventBase.Subscribe(CommonEvents.BuildVolumeDoorOpen, BuildVolumeDoorOpenHandler);
        }

        private void BuildVolumeDoorOpenHandler(IDescribe Sender, GatedEventBase ThisEvent,  DigitalStateArgs Args)
        {
            if (Sender != this)
                SetState((DigitalState) Args.State);
        }

        public Support.Enumerations.DoorState ToDoorState(DigitalState state)
        {
            return DigitalStateToDoorState[state];
        }

        public DigitalState FromDoorState(Support.Enumerations.DoorState state)
        {
            return DoorStateToDigitalState[state];
        }

        public override void SetState(DigitalState state)
        {
            var ds = ToDoorState(state);

            SetDoorState(ds);
        }

        private DigitalState LastState = DigitalState.Unknown;
        public override DigitalState GetState()
        {
            var ds = FromDoorState(GetDoorState());

            if (ds != LastState)
            {
                CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, EventToSend, new DigitalStateArgs() { State = (eDigitalState)ds }));
                LastState = ds;
            }

            return ds;
        }

        protected sealed override void SetDoorState(Support.Enumerations.DoorState state)
        {
            switch (state)
            {
                case Support.Enumerations.DoorState.Open:
                    {
                        _device.SetDoorPinState(IOBoard.IOBoardLib.Enums.DoorState.HIGH);

                        if (LastState != DigitalState.High)
                            CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, EventToSend, new DigitalStateArgs() { State = eDigitalState.True }));

                        break;
                    }
                case Support.Enumerations.DoorState.Closed:
                    {
                        _device.SetDoorPinState(IOBoard.IOBoardLib.Enums.DoorState.LOW);

                        if (LastState != DigitalState.Low)
                            CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, EventToSend, new DigitalStateArgs() { State = eDigitalState.False }));
                        break;
                    }
                default:
                    {
                        throw new ArgumentException($"Encountered invalid state {state}");
                    }
            }
        }

        protected override Support.Enumerations.DoorState GetDoorState()
        {
            var state = _device.GetDoorPinState();

            switch (state)
            {
                case IOBoard.IOBoardLib.Enums.DoorState.LOW: return Support.Enumerations.DoorState.Closed;
                case IOBoard.IOBoardLib.Enums.DoorState.HIGH: return Support.Enumerations.DoorState.Open;
                default: return Support.Enumerations.DoorState.Unknown;
            }
        }
    }
}