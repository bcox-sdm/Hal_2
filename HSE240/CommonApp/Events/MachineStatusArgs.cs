using System;

using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public enum OperationStateBits
    {
        Startup = 0,
        Idle = 1,
        Available,
        Building,
        Warning,
        Faulted,
        Paused,
        LaserWarming,
        LaserActive,
        OperatingWithoutProtections,
        ShuttingDown,
        JobLoaded,
        LowerModuleLoaded,
        DayHopperLoaded,
        PauseRequested,
        NumberOfOperationStates,                                // Must be last, used for loop max counting over states
    }

    [Flags]
    public enum OperationStates
    {
        Undefined = 0,
        Startup = (1 << OperationStateBits.Startup),
        Idle = (1 << OperationStateBits.Idle),
        Available = (1 << OperationStateBits.Available),
        Building = (1 << OperationStateBits.Building),
        Warning = (1 << OperationStateBits.Warning),
        Faulted = (1 << OperationStateBits.Faulted),
        Paused = (1 << OperationStateBits.Paused),
        LaserWarmingUp = (1 << OperationStateBits.LaserWarming),
        LaserActive = (1 << OperationStateBits.LaserActive),
        OperatingWithoutProtections = (1 << OperationStateBits.OperatingWithoutProtections),
        ShuttingDown = (1 << OperationStateBits.ShuttingDown),
        JobLoaded = (1 << OperationStateBits.JobLoaded),
        LowerModuleLoaded = (1 << OperationStateBits.LowerModuleLoaded),
        DayHopperLoaded = (1 << OperationStateBits.DayHopperLoaded),
        PauseRequested = (1 << OperationStateBits.PauseRequested),
    }

    public class MachineStatusArgs : BaseArgs, IDescribe
    {
        public OperationStates State;   // Current machine state

        public MachineStatusArgs()
        {
            this.State = OperationStates.Undefined;
        }

        public MachineStatusArgs(OperationStates State)
        {
            this.State = State;
        }

        public string Describe(string Preface = "")
        {
            return Preface + "MachineStatus: " + State;
        }
    }
}
