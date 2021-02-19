using System;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Stateless;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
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
                .Permit(MainTrigger.NonCriticalError, MainState.STANDBY)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.GoToStandby, MainState.STANDBY)
                .Permit(MainTrigger.Halt, MainState.STANDBY)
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
                    _machine.Fire(MainTrigger.CriticalError);
                    return;
                }

                _product.SetHomePositions();
                bool stat = _product.CheckAxesErrors();
                _product.ResetAxes();

                // TODO: EventHandler will drive this part
                if (stat)
                {
                    _machine.Fire(MainTrigger.NonCriticalError);
                    Logger.WriteLine($"NonCriticalError: {_product.HAL_EventHandler.ReportVendorSpecificError()}");
                }
            }
            catch (Exception e)
            {
                Logger.WriteLine("Error OnEntry of Homing Routine");
                _product.Halt();
                _machine.Fire(MainTrigger.CriticalError);
            }

            _machine.Fire(MainTrigger.GoToStandby);
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Homing OnExit");
            
            _product.Halt();
        }
    }
}
