using Common.Events;
using Common.GatedEvents;

namespace Device_Controller_Agito.Events
{
    public static class AgitoEvents
    {
        // ControllerAgito Events

        public static GatedEventWithArgs<MessengerInfoArgs> MessengerInfo;              // Sent with list of initialized controllers
        public static GatedEventWithArgs<CNCStartArgs>      StartCNC;                   // Start CNC mode with the indicated GcodeSegmentStreamer
        public static GatedEvent                            RestartCNC;                 // Restart CNC mode
        public static GatedEventWithArgs<WaitForEventArgs>  WaitForCNC;                 // Wait for CNC printing to complete
        public static GatedEvent                            StopCNC;                    // Stop CNC mode
        public static GatedEventWithArgs<BoolArgs>          AgitoStepMode;              // true - Enable step mode
        public static GatedEventWithArgs<IntArgs>           AgitoFeedrateOverride;      // 0 - 100 percent feedrate override

        // Toolhead Events

        //public static GatedEventWithArgs<StringArgs>        RegisterPostAndWait;// Received. Post to a register and wait for register to zero
                                                                                        //      Used in controller user programs to initiate and wait for User Program coordinated
                                                                                        //      activities to occur
    }
}
