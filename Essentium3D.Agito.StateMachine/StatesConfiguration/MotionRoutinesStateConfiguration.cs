using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.HAL.Builder.Interfaces;
using Stateless;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration { 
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
                .Permit(MainTrigger.Halt, MainState.STANDBY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.NonCriticalError, MainState.STANDBY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.CriticalError, MainState.RECOVER) // User HME, Software limits and end routine.
                .OnEntry(OnEntry)
                .OnActivate(OnActivate)
                .OnDeactivate(OnDeactivate)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In MotionRoutines OnEntry");
        }

        private static void OnActivate()
        {
            Logger.WriteLine("In MotionRoutines OnActivate");
        }

        private static void OnDeactivate()
        {
            Logger.WriteLine("In MotionRoutines OnDeactivate");
        }

        private static void OnExit()
        {
            Logger.WriteLine("In MotionRoutines OnExit");
        }
    }
}
