using System;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Stateless;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class ConnectStateConfiguration : IStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.CONNECTING)
                .Permit(MainTrigger.Start, MainState.STARTED)
                .Permit(MainTrigger.GoToReady, MainState.READY)
                .Permit(MainTrigger.TurnOff, MainState.OFF)
                .OnEntry(OnEntry)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In Connect OnEntry");

            // Start thread handling connection
            Task.Run(() => Connect());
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
                    //return;
                }

                _product.StartRefreshData();

                //if (_product.CheckFaults()) //if Error: UnderVoltage, Commutation, Etc.
                //{
                //    //Notify Error to user
                //    _machine.Fire(MainTrigger.TurnOff);
                //}

                // TODO: Load Parameters to Axis
                // _product.DownloadConfiguration(); //This are modified on each session and they should be persistent for the next session
                //          Software limits.
                //          Homing values.


                //{
                //    // TODO: Automatic Handling of KNOWN ERROR 
                //    // if x y under-voltage throw exception with fuse error
                //    // if all axes under-voltage throw exception estop press 
                //    // if known error is abort, if not is turning off
                //    //var errorList = JALOPYPrintController.ReadFaults();
                //    //if (errorList.Count == 0) {}
                //    _machine.Fire(MainTrigger.Abort);
                //}

                Logger.WriteLine("Connected");
                _machine.Fire(MainTrigger.Start);

            }
            catch (Exception ex)
            {
                //Logger.WriteLine(ex.ToString());
                _machine.Fire(MainTrigger.TurnOff);
            }
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Connect OnExit");
        }

    }
}