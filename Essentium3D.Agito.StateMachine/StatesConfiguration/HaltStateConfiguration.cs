using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.HAL;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    class HaltStateConfiguration
    {
        private static IRutines _rutine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRutines rutines, StateMachine<MainState, MainTrigger> machine)
        {
            _rutine = rutines;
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
            _rutine.Stop();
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
