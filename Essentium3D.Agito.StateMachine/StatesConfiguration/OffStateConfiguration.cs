using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class OffStateConfiguration : IStateConfiguration
    {
        private static IRutines _rutine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRutines rutines, StateMachine<MainState, MainTrigger> machine)
        {
            _rutine = rutines;
            _machine = machine;
            _machine.Configure(MainState.OFF)
                    .Permit(MainTrigger.Connect, MainState.CONNECT)
                    .OnEntry(() => OnEntry())
                    .OnActivate(() => OnActivate())
                    .OnDeactivate(() => OnDeactivate())
                    .OnExit(() => OnExit());

            
        }

        private static void OnEntry()
        {
        }

        private static void OnActivate()
        {
        }

        private static void OnExit()
        {
        }

        private static void OnDeactivate()
        {
        }
    }
}
