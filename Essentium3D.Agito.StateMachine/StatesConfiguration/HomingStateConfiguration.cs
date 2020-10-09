using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.ModelLibrary.Printer;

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
            Logger.WriteLine("In Homing OnEntry");

            // Start homing thread
            Task.Run(() => Home());
        }

        private static void Home()
        {
            try
            {
                _product.HomeAll();

                while (_product.IsHoming)
                {
                    Thread.Sleep(100);
                }

                if (!_product.IsHomeSuccessful)
                {
                    Logger.WriteLine("Homing Sequence was not successful!");
                    _machine.Fire(MainTrigger.NonCriticalError);
                    return;
                }

                _product.SetHomePositions();
                _product.ResetAxes();

            }
            catch (Exception ex)
            {
                Logger.WriteLine("Error OnEntry of Homing Routing");
                _product.Halt();
                _machine.Fire(MainTrigger.CriticalError);
            }

            _machine.Fire(MainTrigger.GoToReady);
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Homing OnExit");
            
            _product.Halt();
        }
    }
}
