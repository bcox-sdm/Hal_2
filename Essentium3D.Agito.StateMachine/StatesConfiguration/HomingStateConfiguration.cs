using Essentium3D.Agito.Domain.Interfaces;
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
                .Permit(MainTrigger.Halt, MainState.READY)
                .OnEntry(OnEntry)
                .OnActivate(OnActivate)
                .OnExit(OnExit);
        }

        private static void OnActivate()
        {
            StartCheckTask();
        }

        private static void OnEntry()
        {
            Console.WriteLine("Homing Started");
            try
            {
                _routine.Home();
            }
            catch (Exception ex)
            {

                _machine.Fire(MainTrigger.Abort);
            }

        }


        public static void StartCheckTask()
        {
            while (!_routine.IsHoming)
            {

            }
            _routine.ResetAllAxes();
            _machine.Fire(MainTrigger.Halt);
        }
        private static void OnExit()
        {
            _routine.Halt();
        }
    }
}
