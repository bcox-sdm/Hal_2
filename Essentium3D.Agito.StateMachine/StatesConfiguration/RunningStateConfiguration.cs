using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Interfaces;
using System.Threading;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class RunningStateConfiguration : IStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.RUNNING)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.NonCriticalError, MainState.READY)
                .Permit(MainTrigger.PrintDone, MainState.READY)
                .OnEntry(OnEntry)
                .OnActivate(OnActivate)
                .OnDeactivate(OnDeactivate)
                .OnExit(OnExit);
        }

        private static void OnActivate()
        {
            // Have here or more to OnEntry()?
            try
            {
                _product.StartCNC();
                StartCheckTask();
            }
            catch (Exception e)
            {
                Logger.WriteLine($"NonCriticalError: {e}");
                _machine.Fire(MainTrigger.NonCriticalError);
            }
           

        }

        public static void StartCheckTask()
        {
            while (_product.IsPrinting)
            {
                Thread.Sleep(500);
            }
            _machine.Fire(MainTrigger.PrintDone);

        }


        private static void OnEntry()
        {
            try
            {
                
            }
            catch (Exception e)
            {
                _machine.Fire(MainTrigger.NonCriticalError);
            }
           
        }

        private static void OnDeactivate()
        {
        }

        private static void OnExit()
        {

        }

    }
}
