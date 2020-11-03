using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Interfaces;
using System.Threading;
using System.IO;
using Newtonsoft.Json;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;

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
                .Permit(MainTrigger.Pause, MainState.PAUSING)
                .OnEntryFrom(MainTrigger.Resume, OnResumeEntry)
                .OnEntryFrom(MainTrigger.Run, OnEntry)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In Running OnEntry");

            // Start print thread
            Task.Run(() => Print());
        }

        private static void OnResumeEntry()
        {
            Logger.WriteLine("In Running OnResumeEntry");

            // Start print thread
            Task.Run(() => Print(true));
        }

        private static void Print(bool resume= false)
        {
            try
            {
                // Different start and resume sequences
                if (resume)
                {
                    //Logger.WriteLine($"PreRestored: {_product.ReportExtruderRegisters(0)}");
                    //Logger.WriteLine($"PreRestored: {_product.ReportExtruderRegisters(1)}");
                    _product.PopPrintState();
                    _product.PauseCNC();
                    _product.RestartCNC();
                    foreach (ToolHead t in _product.ToolHeads)
                    {
                        t.Extruder.PopRegisters();
                    }
                    Thread.Sleep(50);
                    //Logger.WriteLine($"Restored: {_product.ReportExtruderRegisters(0)}");
                    //Logger.WriteLine($"Restored: {_product.ReportExtruderRegisters(1)}");
                    _product.UnpauseCNC();
                }
                else
                {
                    _product.StartCNC();
                    SpinWait.SpinUntil(() => _product.IsPrinting, 200);
                }

                // Keep buffer full until print is ended or paused
                bool SegmentsRemain = true;
                do
                {
                    if (SegmentsRemain)
                    {
                        SegmentsRemain = _product.FillBuffer();
                    }
                    Logger.WriteLine($"{_product.ReportPrintProgress()}");
                    Thread.Sleep(5);
                } while (_product.IsPrinting && !_product.IsAborted);

                // Log any errors on exit
                if (_product.CheckAxesErrors())
                {
                    _machine.Fire(MainTrigger.NonCriticalError);
                    Logger.WriteLine($"NonCriticalError: {_product.ReportAxisError()}");
                }
                else if (!_product.IsPrintPaused)
                {
                    // If print is not paused, check system
                    // for faults and commutation errors
                    _product.CheckSystem();
                    _machine.Fire(MainTrigger.PrintDone);
                }
            }
            catch (Exception e)
            {
                Logger.WriteLine($"NonCriticalError: {e}");
                Logger.WriteLine($"NonCriticalError: {_product.ReportAxisError()}");
                _machine.Fire(MainTrigger.NonCriticalError);
            }
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Running OnExit");
        }

    }
}
