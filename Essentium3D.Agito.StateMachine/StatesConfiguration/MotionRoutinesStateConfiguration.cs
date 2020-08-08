using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using Essentium3D.HAL.Builder.Interfaces;

namespace Essentium3D.AgitoController.StatesConfiguration { 
    class MotionRoutinesStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.MOTION_product)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.Halt, MainState.READY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.NonCriticalError, MainState.READY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.CriticalError, MainState.RECOVER) // User HME, Software limits and end routine.
                .OnEntry(OnEntry)
                .OnActivate(OnActivate)
                .OnDeactivate(OnDeactivate)
                .OnExit(OnExit);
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
