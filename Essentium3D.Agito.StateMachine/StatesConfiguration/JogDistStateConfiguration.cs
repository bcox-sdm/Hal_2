using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;

namespace Essentium3D.AgitoController.StatesConfiguration { 
    class JogDistStateConfiguration
    {
        public static void Configure(StateMachine<MainState, MainTrigger> _machine)
        {
            _machine.Configure(MainState.JOG_DIST)
                .SubstateOf(MainState.READY)
                    .Permit(MainTrigger.Halt, MainState.HALT) // User HME, Software limits and end routine.
                    .Permit(MainTrigger.Abort, MainState.ABORTING)
                    .OnEntry(() => OnEntry())
                    .OnActivate(() => OnActivate())
                    .OnDeactivate(() => OnDeactivate())
                    .OnExit(() => OnExit());
        }

        private static void OnActivate()
        {
            // Monitor Status like PTP
            // monitor all axis are stop




        }

        private static void OnEntry()
        {
            // start timer 
            // JogDistance (PTP).
        }

        private static void OnDeactivate()
        {
        }

        private static void OnExit()
        { 
            // Stop Timer

        }
    }
}
