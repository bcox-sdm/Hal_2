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
using Essentium3D.Framework.ModelLibrary.Printer.Interface;
using Essentium3D.ModelLibrary.Printer.Client;
using Essentium3D.Agito.ErrorHandler;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class RunningStateConfiguration : IStateConfiguration
    {
        public class OffsetsConfig
        {
            public double x;
            public double y;
            public double z;
        }

        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;
        private static IIOBoardHandler _ioboard;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine, IIOBoardHandler ioboard)
        {
            _product = routines;
            _machine = machine;
            _ioboard = ioboard;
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

            // Start print thread
            Task.Run(() => Print());
        }

        private static void Print()
        {
            try
            {
                _product.StartCNC();
                bool SegmentsRemain = true;
                bool IsPrinting = true;
                while (IsPrinting)
                {
                    try
                    {
                        if (SegmentsRemain)
                        {
                            SegmentsRemain = _product.FillBuffer();
                        }
                        Logger.WriteLine($"{_product.ReportPrintProgress()}");
                        Thread.Sleep(_product.UserParameters.PrintLoopPeriod ?? 1000);
                        if (_product.IsAborted)
                        {
                            break;
                        }
                        IsPrinting = _product.IsPrinting;
                    }
                    catch (AgitoException aex)
                    {
                        Logger.WriteLine($"Print Loop Agito Exception Caught: {aex} {aex.StackTrace}");
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteLine($"Print Loop Exception Caught: {ex} {ex.StackTrace}");
                    }

                    // Logic for IOBoard MCodes
                    if (_product.MCodeBedRequest || _product.MCodeIR1Request || _product.MCodeIR2Request)
                    {
                        IOBoardStatus status = new IOBoardStatus();
                        _ioboard.UpdateValues(ref status, null);
                        if (_product.MCodeBedRequest)
                        {
                            _ioboard.SetBedOutput(true);
                            _ioboard.SetBedTemperature(_product.MCodeBedSetpoint);
                            if (Math.Abs(status.BedInTemperature - _product.MCodeBedSetpoint) <= 1.0)
                            {
                                _product.MCodeBedRequest = false;
                            }
                        }

                        if (_product.MCodeBedRequest)
                        {
                            _ioboard.SetIR1Output(true, null);
                            _ioboard.SetIR1Temperature(_product.MCodeIR2Setpoint);
                            if (Math.Abs(status.IR1Temperature - _product.MCodeIR1Setpoint) <= 1.0)
                            {
                                _product.MCodeIR1Request = false;
                            }
                        }

                        if (_product.MCodeBedRequest)
                        {
                            _ioboard.SetIR2Output(true);
                            _ioboard.SetIR2Temperature(_product.MCodeIR2Setpoint);
                            if (Math.Abs(status.IR2Temperature - _product.MCodeIR2Setpoint) <= 1.0)
                            {
                                _product.MCodeIR2Request = false;
                            }
                        }
                    }
                }

                if (!_product.IsAborted)
                {
                    if (_product.CheckAxesErrors())
                    {
                        _machine.Fire(MainTrigger.NonCriticalError);
                        Logger.WriteLine($"NonCriticalError: {_product.ReportAxisError()}");
                    }
                    else
                    {
                        _machine.Fire(MainTrigger.PrintDone);
                    }
                }
                _product.CheckSystem();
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

            //_product.ToolHeads[1].Offsets = new double[3] { 0, 0, 0 };
        }

    }
}
