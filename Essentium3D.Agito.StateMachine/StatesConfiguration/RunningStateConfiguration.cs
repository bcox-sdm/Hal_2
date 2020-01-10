using Essentium3D.Agito.PrintControllers;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class RunningStateConfiguration : IStateConfiguration
    {
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(StateMachine<MainState, MainTrigger> machine)
        {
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
            JALOPYPrintController.Instance.StartCNC();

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
