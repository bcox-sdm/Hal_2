using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.HAL;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class RunningStateConfiguration : IStateConfiguration
    {
        private static IRutines _rutine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRutines rutines, StateMachine<MainState, MainTrigger> machine)
        {
            _rutine = rutines;
            _machine = machine;
            _machine.Configure(MainState.RUNNING)
                    .PermitReentry(MainTrigger.Run)
                    .Permit(MainTrigger.Ready, MainState.READY)
                    .Permit(MainTrigger.Abort, MainState.ABORTING)
                    .OnEntry(() => OnEntry())
                    .OnActivate(() => OnActivate())
                    .OnDeactivate(() => OnDeactivate())
                    .OnExit(() => OnExit());
        }

        private static void OnActivate()
        {
            Console.WriteLine($"Running is actived :D");
            _rutine.StartCNC();

            //_machine.Fire(MainTrigger.Init);


            //// TODO: Validar si regresa al OnActive o al OnEntry
            //_machine.Fire(MainTrigger.Run);
        }

        private static void OnEntry()
        {
            


            //_machine.Fire(MainTrigger.Ready);

        }

        private static void OnDeactivate()
        {
        }

        private static void OnExit()
        {
        }
    }
}
