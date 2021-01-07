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
using Essentium3D.Framework.ModelLibrary.Printer.Client;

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

        private static bool ThalesBedRequestToggleLatch = false;
        private static bool ThalesIR1RequestToggleLatch = false;
        private static bool ThalesIR2RequestToggleLatch = false;
        //private static bool ThalesFFRequestToggleLatch = false;

        public static bool ThalesBedRequestToggle = false;
        public static bool ThalesIR1RequestToggle = false;
        public static bool ThalesIR2RequestToggle = false;
        //public static bool ThalesFFRequestToggle = false;

        public static double ThalesBedTarget = 0.0;
        public static double ThalesIR1Target = 0.0;
        public static double ThalesIR2Target = 0.0;
        //public static double ThalesFFTarget = 0.0;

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
                    if (_product.MCodeBedRequest || _product.MCodeIR1Request || _product.MCodeIR2Request || _product.MCodeFFRequest)
                    {
                        try
                        {

                            IOBoardStatus status = new IOBoardStatus();
                            _ioboard.UpdateValues(ref status, (IPrinterStatus)_product.GetStatus());

                            if (_product.MCodeBedRequest)
                            {
                                if (ThalesBedTarget != _product.MCodeBedSetpoint)
                                {
                                    ThalesBedRequestToggleLatch = false;
                                }

                                ThalesBedTarget = _product.MCodeBedSetpoint;

                                if (!ThalesBedRequestToggleLatch)
                                {
                                    ThalesBedRequestToggle = !ThalesBedRequestToggle;
                                    ThalesBedRequestToggleLatch = true;
                                }

                                if ((_product.MCodeBedSetpoint - status.BedInTemperature) <= 1.0)
                                {
                                    _product.MCodeBedRequest = false;
                                    ThalesBedRequestToggleLatch = false;
                                }
                            }

                            if (_product.MCodeIR1Request)
                            {
                                if (ThalesIR1Target != _product.MCodeIR1Setpoint)
                                {
                                    ThalesIR1RequestToggleLatch = false;
                                }

                                ThalesIR1Target = _product.MCodeIR1Setpoint;

                                if (!ThalesIR1RequestToggleLatch)
                                {
                                    ThalesIR1RequestToggle = !ThalesIR1RequestToggle;
                                    ThalesIR1RequestToggleLatch = true;
                                }

                                if ((_product.MCodeIR1Setpoint - status.IR1Temperature) <= 1.0)
                                {
                                    _product.MCodeIR1Request = false;
                                    ThalesIR1RequestToggleLatch = false;
                                }
                            }

                            if (_product.MCodeIR2Request)
                            {
                                if (ThalesIR2Target != _product.MCodeIR2Setpoint)
                                {
                                    ThalesIR2RequestToggleLatch = false;
                                }

                                ThalesIR2Target = _product.MCodeIR2Setpoint;

                                if (!ThalesIR2RequestToggleLatch)
                                {
                                    ThalesIR2RequestToggle = !ThalesIR2RequestToggle;
                                    ThalesIR2RequestToggleLatch = true;
                                }

                                if ((_product.MCodeIR2Setpoint - status.IR2Temperature) <= 1.0)
                                {
                                    _product.MCodeIR2Request = false;
                                    ThalesIR2RequestToggleLatch = false;
                                }
                            }

                            if (_product.MCodeFFRequest)
                            {
                                /*
                                 * I assume the plan is to have code similar to the abolve if statements
                                 * if not my comments are easy enough to delete
                                 * 
                                if (ThalesFFTarget != _product.MCodeFFSetpoint)
                                {
                                    ThalesFFRequestToggleLatch = false;
                                }

                                ThalesFFTarget = _product.MCodeFFSetpoint;

                                if (!ThalesFFRequestToggleLatch)
                                {
                                    ThalesFFRequestToggle = !ThalesFFRequestToggle;
                                    ThalesFFRequestToggleLatch = true;
                                }
                                
                                if ((_product.MCodeFFSetpoint - status.FFTemperature) <= 1.0)
                                {
                                    _product.MCodeFFRequest = false;
                                    ThalesFFRequestToggleLatch = false;
                                }
                                */
                                int temp = _product.MCodeFFSetpoint;
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteLine($"Exception in IOBoard MCode Handler in Print Loop: {ex.Message} {ex.StackTrace}");
                        }
                    }
                    else
                    {
                        ThalesBedRequestToggleLatch = false;
                        ThalesIR1RequestToggleLatch = false;
                        ThalesIR2RequestToggleLatch = false;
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
