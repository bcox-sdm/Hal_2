using Essentium3D.Agito.PrintControllers;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using Stateless.Graph;
using System;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class OffStateConfiguration : IStateConfiguration
    {
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(StateMachine<MainState, MainTrigger> machine)
        {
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
