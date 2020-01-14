using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    class JogVelStateConfiguration
    {
        private static IRutines _rutine;

        public static void Configure(IRutines rutines, StateMachine<MainState, MainTrigger> _machine)
        {
            _rutine = rutines;
            _machine.Configure(MainState.JOG_VEL)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.Halt, MainState.HALT)
                .Permit(MainTrigger.Abort, MainState.ABORTING)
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
