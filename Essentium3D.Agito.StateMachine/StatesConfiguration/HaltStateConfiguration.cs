using Essentium3D.Agito.PrintControllers;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    class HaltStateConfiguration
    {
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(StateMachine<MainState, MainTrigger> machine)
        {
            _machine = machine;
            _machine.Configure(MainState.HALT)
                .SubstateOf(MainState.READY)
                    .Permit(MainTrigger.Abort, MainState.ABORTING)
                    .Permit(MainTrigger.Ready, MainState.READY)
                    .OnEntry(() => OnEntry())
                    .OnActivate(() => OnActivate())
                    .OnDeactivate(() => OnDeactivate())
                    .OnExit(() => OnExit());
        }

        private static void OnActivate()
        {
            JALOPYPrintController.Instance.StopAll();
            _machine.Fire(MainTrigger.Ready);

        }

        private static void OnEntry()
        {
            Console.WriteLine($"Halt is starting.......");
        }

        private static void OnDeactivate()
        {
        }

        private static void OnExit()
        {
        }
    }
}
