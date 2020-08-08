using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Interfaces;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class HomingStateConfiguration : IStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.HOMING)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.NonCriticalError, MainState.READY)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.GoToReady, MainState.READY)
                .Permit(MainTrigger.Halt, MainState.READY)
                .OnEntry(OnEntry)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            try
            {
                _product.HomeAll();
                //Wait for the messages to be received
                Thread.Sleep(500);
                //Start monitoring the routine
                StartCheckTask();
                _product.ResetAllAxes();
                _machine.Fire(MainTrigger.Halt);
            }
            catch (Exception ex)
            {
                Logger.WriteLine("Error OnActivate of Homing Routing");
                _product.Halt();
                _machine.Fire(MainTrigger.CriticalError);
            }
           
        }

        public static void StartCheckTask()
        {
            TimeSpan homingTimeOut = TimeSpan.FromSeconds(10);
            while (_product.IsHoming)
            {
            }

            /*

            if (TimeoutRetryHandler.RetryUntilSuccessOrTimeout(() => _product.IsHoming,
                homingTimeOut))
            {
                _product.ResetAllAxes();
                _machine.Fire(MainTrigger.Halt);
                return;
            }
            _product.Halt();
            Logger.WriteLine($"Homing routine Timeout after: {homingTimeOut} seconds");
            _machine.Fire(MainTrigger.NonCriticalError);
            */
        }

        private static void OnExit()
        {
            _product.Halt();
        }
    }
}
