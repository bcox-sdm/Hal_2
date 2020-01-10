using Essentium3D.Agito.PrintControllers;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    class JogVelStateConfiguration
    {
        public static void Configure(StateMachine<MainState, MainTrigger> _machine)
        {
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
