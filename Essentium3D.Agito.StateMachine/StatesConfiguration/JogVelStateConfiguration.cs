using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    class JogVelStateConfiguration
    {
        private static IRoutines _routine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRoutines routines, StateMachine<MainState, MainTrigger> machine)
        {
            _routine = routines;
            _machine = machine;
            _machine.Configure(MainState.JOGGING_VEL)
                //.SubstateOf(MainState.READY)
                .Permit(MainTrigger.Halt, MainState.READY)
                .Permit(MainTrigger.NonCriticalError, MainState.READY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.CriticalError, MainState.RECOVER) // User HME, Software limits and end routine.
                                                                       //.PermitReentry()
                .OnEntry(() => OnEntry())
                .OnActivate(() => OnActivate())
                .OnDeactivate(() => OnDeactivate())
                .OnExit(() => OnExit());
        }

        private static void OnActivate()
        {
        }

        private static void OnEntry()
        {
        }

        private static void OnDeactivate()
        {
        }

        private static void OnExit()
        {
        }
    }
}
