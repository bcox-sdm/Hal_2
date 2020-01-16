using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.HAL;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;
using System.Threading.Tasks;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class HomingStateConfiguration : IStateConfiguration
    {
        private static IRoutines _routine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRoutines routines, StateMachine<MainState, MainTrigger> machine)
        {
            _routine = routines;
            _machine = machine;
            _machine.Configure(MainState.HOMING)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.NonCriticalError, MainState.READY)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.GoToReady, MainState.READY)
                .OnEntry(OnEntry)
                .OnActivateAsync(OnActivate)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            Console.WriteLine("Homing Started");
            try
            {
                _routine.Home();
            }
            catch (Exception)
            {

                _machine.Fire(MainTrigger.Abort);
            }

        }
        private static async Task OnActivate()
        {

            await StartCheckTask();

        }

        public static async Task StartCheckTask()
        {
            await Task.Run(() => {
                while (_routine.IsHoming)
                {

                }
                _machine.Fire(MainTrigger.Halt);
            });
        }
        private static void OnExit()
        {
            _routine.Halt();
        }
    }
}
