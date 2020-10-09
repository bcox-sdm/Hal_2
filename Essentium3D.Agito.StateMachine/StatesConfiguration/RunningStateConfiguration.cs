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
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In Running OnEntry");

            Task.Run(() =>
            {
                try
                {
                    Print();
                    _product.CheckSystem();
                    if (!_product.IsAborted)
                    {
                        if (_product.CheckAxesErrors())
                            _machine.Fire(MainTrigger.NonCriticalError);
                        else
                        {
                            _machine.Fire(MainTrigger.PrintDone);
                        }
                    }
                }
                catch (Exception e)
                {
                    Logger.WriteLine($"NonCriticalError: {e}");
                    _machine.Fire(MainTrigger.NonCriticalError);
                }
            });
        }

        private static void Print()
        {
            _product.StartCNC();
            while (_product.IsPrinting)
            {
                _product.FillBuffer();
                Thread.Sleep(100);
                if (_product.IsAborted)
                {
                    break;
                }
            }

        }

        private static void OnExit()
        {
            Logger.WriteLine("In Running OnExit");

            // Deactivate heaters? deactivate the whole thing?
        }

    }
}
