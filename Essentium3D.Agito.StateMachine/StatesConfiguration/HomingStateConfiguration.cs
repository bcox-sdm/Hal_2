using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;
using System.Threading;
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
                .OnActivate(OnActivate)
                .OnExit(OnExit);
        }

        private static void OnActivate()
        {
            try
            {
                _routine.HomeAll();
                //Wait for the messages to be received
                Thread.Sleep(500);
                //Start monitoring the routine
                StartCheckTask();
                _routine.ResetAllAxes();
                _machine.Fire(MainTrigger.Halt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error OnActivate of Homing Routing");
                _routine.Halt();
                _machine.Fire(MainTrigger.CriticalError);
            }
           
        }

        public static void StartCheckTask()
        {
            TimeSpan homingTimeOut = TimeSpan.FromSeconds(10);
            while (_routine.IsHoming)
            {
            }

            /*

            if (TimeoutRetryHandler.RetryUntilSuccessOrTimeout(() => _routine.IsHoming,
                homingTimeOut))
            {
                _routine.ResetAllAxes();
                _machine.Fire(MainTrigger.Halt);
                return;
            }
            _routine.Halt();
            Console.WriteLine($"Homing routine Timeout after: {homingTimeOut} seconds");
            _machine.Fire(MainTrigger.NonCriticalError);
            */
        }

        private static void OnExit()
        {
            _routine.Halt();
        }
    }
}
