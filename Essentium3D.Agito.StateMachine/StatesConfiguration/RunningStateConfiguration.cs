using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.HAL;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;
using System.Threading.Tasks;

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
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.NonCriticalError, MainState.READY)
                .Permit(MainTrigger.PrintDone, MainState.READY)
                .OnEntry(OnEntry)
                .OnActivateAsync(OnActivate)
                .OnDeactivate(OnDeactivate)
                .OnExit(OnExit);
        }

        private static async Task OnActivate()
        {
            
            await StartCheckTask();

        }

        public static async Task StartCheckTask()
        {
            await Task.Run(() => {
                while (_routine.IsPrinting)
                {

                }
                _machine.Fire(MainTrigger.PrintDone);
            });
        }
        

        private static void OnEntry()
        {
            _routine.StartCNC();
        }

        private static void OnDeactivate()
        {
        }

        private static void OnExit()
        {
           
        }

    }
}
