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
        private static IRoutines _routine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRoutines routines, StateMachine<MainState, MainTrigger> machine)
        {
            _routine = routines;
            _machine = machine;
            _machine.Configure(MainState.RUNNING)
                //.PermitReentry(MainTrigger.Run)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.NonCriticalError, MainState.READY)
                .Permit(MainTrigger.PrintDone, MainState.READY)
                .OnEntry(() => OnEntry())
                .OnActivate(() => OnActivate())
                .OnDeactivate(() => OnDeactivate())
                .OnExit(() => OnExit());
        }

        private static void OnActivate()
        {
            Console.WriteLine($"Running is activated :D");
            _routine.StartCNC();

            //_machine.Fire(MainTrigger.Init);


            //// TODO: Validar si regresa al OnActive o al OnEntry
            //_machine.Fire(MainTrigger.Run);
        }

        private static void OnEntry()
        {
            


            //_machine.Fire(MainTrigger.GoToReady);

        }

        private static void OnDeactivate()
        {
        }

        private static void OnExit()
        {
        }
    }
}
