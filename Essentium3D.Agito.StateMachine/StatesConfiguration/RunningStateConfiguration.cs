using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.Framework.ModelLibrary.Printer;
using Essentium3D.Framework.ModelLibrary.Printer.Client;
using Essentium3D.Framework.ModelLibrary.Printer.Interface;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.ModelLibrary.Printer.Client;
using Stateless;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.StateMachine.Process;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class RunningStateConfiguration : IStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;
        private static IIOBoardHandler _ioboard;

        private static bool ThalesBedRequestToggleLatch = false;
        private static bool ThalesIR1RequestToggleLatch = false;
        private static bool ThalesIR2RequestToggleLatch = false;
        private static bool ThalesFFRequestToggleLatch = false;

        public static bool ThalesBedRequestToggle = false;
        public static bool ThalesIR1RequestToggle = false;
        public static bool ThalesIR2RequestToggle = false;
        public static bool ThalesFFRequestToggle = false;

        public static double ThalesBedTarget = 0.0;
        public static double ThalesIR1Target = 0.0;
        public static double ThalesIR2Target = 0.0;
        public static double ThalesFFTarget = 0.0;
        public static double ThalesFFPotTarget = 0.0;

        private static double zOffset;

        public static bool PauseReady = false;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine, IIOBoardHandler ioboard)
        {
            _product = routines;
            _machine = machine;
            _ioboard = ioboard;
            _machine.Configure(MainState.RUNNING)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.NonCriticalError, MainState.STANDBY)
                .Permit(MainTrigger.PrintDone, MainState.STANDBY)
                .Permit(MainTrigger.Pause, MainState.PAUSING)
                .OnEntryFrom(MainTrigger.Resume, OnResumeEntry)
                .OnEntryFrom(MainTrigger.Run, OnEntry)
                .OnExit(OnExit);
            zOffset = _product.ToolHeads[1].Offsets[2];
        }

        private static void PauseHandler(object s, EventArgs e)
        {
            Logger.WriteLine("Print Jam Pause Handler");
            _machine.Fire(MainTrigger.Pause);
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In Running OnEntry");

            (_product as SingleHeadHSE)?.ReloadOffsets();
            _product.ToolHeads.ForEach(t => t.Heater.Enable());

            PauseReady = false;

            // Start print thread
            Task.Run(() => Print());
        }

        private static void OnResumeEntry()
        {
            Logger.WriteLine("In Running OnResumeEntry");

            _product.ToolHeads.ForEach(t => t.Heater.Enable());

            PauseReady = false;

            // Start print thread
            Task.Run(() => Print(true));
        }

        private static void Print(bool resume=false)
        {
            try
            {
                try
                {
                    // If Topo is enabled zero out the Z cal parameter for T1.
                    if (_product.TopoEnable == TopoState.Enabled)
                    {
                        _product.ToolHeads[1].Offsets[2] = 0;
                    }
                    else
                    {
                        _product.ToolHeads[1].Offsets[2] = zOffset;
                    }

                    // set printing position error limit
                    _product.ToolHeads.ForEach(t => t.Extruder.SetMaxPositionError(t.MaxExtruderErrorMMPrinting));
                }
                catch (Exception ex)
                {
                    Logger.WriteLine("Error on offsets of T1");
                    _machine.Fire(MainTrigger.CriticalError);
                    return;
                }

                // Different start and resume sequences
                if (resume)
                {
                    Logger.WriteLine($"PreRestored: {(_product as IAgitoProduct)?.ReportExtruderRegisters(0)}");
                    Logger.WriteLine($"PreRestored: {(_product as IAgitoProduct)?.ReportExtruderRegisters(1)}");
                    lock (PrintProcess.PauseLock)
                    {
                        _product.RestartCNC();
                    }
                    Logger.WriteLine($"Restored: {(_product as IAgitoProduct)?.ReportExtruderRegisters(0)}");
                    Logger.WriteLine($"Restored: {(_product as IAgitoProduct)?.ReportExtruderRegisters(1)}");
                }
                else
                {
                    _product.StartCNC();
                }


                SpinWait.SpinUntil(() => _product.IsPrinting, 200);

                _product.ResetLatchedErrors();

                _product.HAL_EventHandler.NonCriticalEvent += PauseHandler;

                Thread.Sleep(100);

                _product.ResetLatchedErrors();

                PauseReady = true;

                // Launch after StartCNC so printing flags stabilize
                Task.Run(PrintIOBoardMCodeHandling);

                bool segmentsRemain = true;
                bool isPrinting = true;

                while (isPrinting)
                {
                    try
                    {
                        if (segmentsRemain)
                        {
                            if (_product is IAgitoProduct)
                            {
                                segmentsRemain = (_product as IAgitoProduct).FillBuffer(1000);
                            }
                            else
                            {
                                throw new Exception("Failed to print. Product is not an Agito Product.");
                            }
                        }

                        Logger.WriteLine($"{_product.ReportPrintProgress()}");
                        Thread.Sleep(_product.CNCParameters.PrintLoopPeriod ?? 100);
                        if (_product.IsAborted)
                        {
                            break;
                        }

                        isPrinting = _product.IsPrinting;
                    }
                    catch (AgitoException aex)
                    {
                        Logger.WriteLine($"Print Loop Agito Exception Caught: {aex} {aex.StackTrace}");
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteLine($"Print Loop Exception Caught: {ex} {ex.StackTrace}");
                    }
                }

                PauseReady = false;

                if (!_product.IsAborted && !_product.IsPrintPaused)
                {
                    _product.ResetLatchedErrors();

                    if (_product.CheckAxesErrors())
                    {
                        if (_machine.CanFire(MainTrigger.NonCriticalError))
                        {
                            _machine.Fire(MainTrigger.NonCriticalError);
                        }

                        Logger.WriteLine($"NonCriticalError: {_product.HAL_EventHandler.ReportVendorSpecificError()}");
                    }
                    else
                    {
                        if (_machine.CanFire(MainTrigger.PrintDone))
                        {
                            _machine.Fire(MainTrigger.PrintDone);
                        }
                    }

                }
            }
            catch (Exception e)
            {
                Logger.WriteLine($"NonCriticalError: {e}");
                Logger.WriteLine($"NonCriticalError: {_product.HAL_EventHandler.ReportVendorSpecificError()}");
                _machine.Fire(MainTrigger.NonCriticalError);
            }
        }

        private static void PrintIOBoardMCodeHandling()
        {
            while (_product.IsPrinting && !_product.IsAborted)
            {
                // Logic for IOBoard MCodes
                if (_product.MCodeBedRequest || _product.MCodeIR1Request || _product.MCodeIR2Request)
                {
                    IOBoardStatus status = new IOBoardStatus();

                    _ioboard?.UpdateValues(ref status, (IPrinterStatus)_product.GetStatus());

                    if (_product.MCodeBedRequest)
                    {
                        // if not equal accounting for double/float weirdness
                        if (Math.Abs(ThalesBedTarget - _product.MCodeBedSetpoint) > 0.1)
                        {
                            ThalesBedRequestToggleLatch = false;
                        }

                        ThalesBedTarget = _product.MCodeBedSetpoint;

                        if (!ThalesBedRequestToggleLatch)
                        {
                            ThalesBedRequestToggle = !ThalesBedRequestToggle;
                            ThalesBedRequestToggleLatch = true;
                        }

                        if ((_product.MCodeBedSetpoint - status?.BedInTemperature) <= 1.0)
                        {
                            _product.MCodeBedRequest = false;
                            ThalesBedRequestToggleLatch = false;
                        }
                    }

                    if (_product.MCodeIR1Request)
                    {
                        // if not equal accounting for double/float weirdness
                        if (Math.Abs(ThalesIR1Target - _product.MCodeIR1Setpoint) > 0.1)
                        {
                            ThalesIR1RequestToggleLatch = false;
                        }

                        ThalesIR1Target = _product.MCodeIR1Setpoint;

                        if (!ThalesIR1RequestToggleLatch)
                        {
                            ThalesIR1RequestToggle = !ThalesIR1RequestToggle;
                            ThalesIR1RequestToggleLatch = true;
                        }

                        if ((_product.MCodeIR1Setpoint - status?.IR1Temperature) <= 1.0)
                        {
                            _product.MCodeIR1Request = false;
                            ThalesIR1RequestToggleLatch = false;
                        }
                    }

                    if (_product.MCodeIR2Request)
                    {
                        // if not equal accounting for double/float weirdness
                        if (Math.Abs(ThalesIR2Target - _product.MCodeIR2Setpoint) > 0.1)
                        {
                            ThalesIR2RequestToggleLatch = false;
                        }

                        ThalesIR2Target = _product.MCodeIR2Setpoint;

                        if (!ThalesIR2RequestToggleLatch)
                        {
                            ThalesIR2RequestToggle = !ThalesIR2RequestToggle;
                            ThalesIR2RequestToggleLatch = true;
                        }
                        
                        // if not equal accounting for double/float weirdness
                        if ((_product.MCodeIR2Setpoint - status?.IR2Temperature) <= 1.0)
                        {
                            _product.MCodeIR2Request = false;
                            ThalesIR2RequestToggleLatch = false;
                        }
                    }
                }
                else
                {
                    ThalesBedRequestToggleLatch = false;
                    ThalesIR1RequestToggleLatch = false;
                    ThalesIR2RequestToggleLatch = false;
                }

                if (_product.MCodeFFRequest)
                {
                    if (_product.MCodeFFRequest)
                    {
                        // if not equal accounting for double/float weirdness
                        if ((Math.Abs(ThalesFFTarget - _product.MCodeFFSetpoint) > double.Epsilon) ||
                            (Math.Abs(ThalesFFPotTarget - _product.MCodeFFPotSetpoint) > double.Epsilon))
                        {
                            ThalesFFRequestToggleLatch = false;
                        }

                        ThalesFFTarget = _product.MCodeFFSetpoint;
                        ThalesFFPotTarget = _product.MCodeFFPotSetpoint;

                        if (!ThalesFFRequestToggleLatch)
                        {
                            ThalesFFRequestToggle = !ThalesFFRequestToggle;
                            ThalesFFRequestToggleLatch = true;
                        }

                        _product.MCodeFFRequest = false;
                    }
                }
                else
                {
                    ThalesFFRequestToggleLatch = false;
                }
            }
        }

        private static void OnExit()
        {
            _product.HAL_EventHandler.NonCriticalEvent -= PauseHandler;

            TimeTrackerSingleton.Instance.Pause();

            PauseReady = false;

            // set regular position error limit
            _product.ToolHeads.ForEach(t => t.Extruder.SetMaxPositionError(t.MaxExtruderErrorMMDefault));

            //_product.ToolHeads[0].Extruder.Enable();
            //_product.ToolHeads[1].Extruder.Enable();
            Logger.WriteLine("In Running OnExit");
        }

    }
}
