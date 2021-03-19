using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;
using Newtonsoft.Json;
using Stateless;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class ConnectStateConfiguration : IStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;
        private static Process.PrintProcess _printProcess;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine, Process.PrintProcess printProcess)
        {
            _product = routines;
            _machine = machine;
            _printProcess = printProcess;
            _machine.Configure(MainState.CONNECTING)
                .Permit(MainTrigger.Start, MainState.STARTED)
                .Permit(MainTrigger.TurnOff, MainState.OFF)
                .OnEntry(OnEntry)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In Connect OnEntry");

            // Start thread handling connection
            Task.Run(Connect);
        }

        private static void Connect()
        {
            try
            {
                _product.Connect();

                if (!_product.IsConnected)
                {
                    Logger.WriteLine("Communication Failed - Connect Aborted");
                    throw new Exception("Communication Failed");
                }

                _product.StartRefreshData();
                Logger.WriteLine("Connected");

                if (_product.HAL_EventHandler.ControllerAlarmList.Any(p =>
                    p.ControllerErrorCode == HSE_ControllerErrorCodes.USER_PROGRAM_ERROR))
                {
                    Console.WriteLine("Resetting User Programs");

                    (_product as SingleHeadHSE)?.ResetControllerPrograms();

                    Thread.Sleep(6500);
                }

                _product.HAL_EventHandler.CriticalEvent += (e, s) =>
                {
                    Console.WriteLine($"{s.Event} {s.Location} {s.Message}");
                    _product.StopCNC();
                    _product.AbortAll();
                    if (!_machine.IsInState(MainState.RECOVER) && _machine.CanFire(MainTrigger.CriticalError))
                    {
                        _machine.Fire(MainTrigger.CriticalError);
                    }
                };

                Console.WriteLine("Added Handler");


                //if (File.Exists("save.json"))
                //{
                //    _printProcess.FromJson();
                //}
                //else
                //{
                //    _machine.Fire(MainTrigger.Start);
                //}

                _machine.Fire(MainTrigger.Start);
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
                _machine.Fire(MainTrigger.TurnOff);
            }
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Connect OnExit");
        }

    }
}