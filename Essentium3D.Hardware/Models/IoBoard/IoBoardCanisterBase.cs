using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Models;
using System;

namespace Essentium3D.Hardware.Models
{
    public abstract class IoBoardCanisterBase : DigitalInputBase
    {
        protected static int[] CanisterValues = (int[]) Enum.GetValues(typeof(CanisterEnum));

        // Note there is no relationship between the ioboard
        // pin connection and the physical canister order. i.e. pin 4 doesnt necessarily
        // mean canister 4 at the moment. 

        private IoBoardV1 _device;
        protected CanisterEnum mask;

        public IoBoardCanisterBase(int id)
        {
            _device = IoBoardV1.Instance;
            mask = (CanisterEnum) CanisterValues[id];
            CommonEvents.Processor.AddTask(new TaskEvent(this, EventToSend, new DigitalStateArgs() { State = eDigitalState.Unknown },
                                           new TaskEvent(this, AppEvents.MonitorAction, new MonitorActionArgs(() => GetState()))));
        }

        protected DigitalState LastValue = DigitalState.Unknown;
        public sealed override DigitalState GetState()
        {
            var canisters = _device.GetCanisters();
            var NewState = DigitalInputOutputBase.FromLogicalState(canisters.HasFlag(mask));

            if (NewState != LastValue)
            {
                CommonEvents.Processor.AddTask(new Common.GatedEvents.TaskEvent(this, EventToSend, new DigitalStateArgs() { State = (eDigitalState) NewState }));
                LastValue = NewState;
            }

            return NewState;
        }
    }
}