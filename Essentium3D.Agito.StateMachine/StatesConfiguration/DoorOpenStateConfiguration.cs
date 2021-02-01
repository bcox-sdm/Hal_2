using System;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Stateless;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class DoorOpenStateConfiguration : IStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.DOOR_OPEN)
                .Permit(MainTrigger.GoToReady, MainState.READY)
                .Permit(MainTrigger.NonCriticalError, MainState.READY)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.GoToStandby, MainState.STANDBY)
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
                MainAxis zAxisHSE = _product.ToolHeads[0].Z;
                if (zAxisHSE.Position + _product.MachineParameters.BedLevelingZSafeDistance <
                    zAxisHSE.InitialConfiguration.MaxPositionLimit)
                {

                    zAxisHSE.MoveRelative(Directions.POSITIVE, _product.MachineParameters.BedLevelingZSafeDistance, _product.MachineParameters.BedLevelingZSpeed);

                    while (zAxisHSE.IsInMotion)
                    {
                        Thread.Sleep(100);
                    }
                }

                _product.ToolHeads[0].X.MoveAbsolute(_product.ToolHeads[0].ParkXPosition, _product.MachineParameters.BedLevelingXYSpeed);
                _product.ToolHeads[0].Y.MoveAbsolute(_product.ToolHeads[0].ParkYPosition, _product.MachineParameters.BedLevelingXYSpeed);
                _product.ToolHeads[1].X.MoveAbsolute(_product.ToolHeads[1].ParkXPosition, _product.MachineParameters.BedLevelingXYSpeed);
                _product.ToolHeads[1].Y.MoveAbsolute(_product.ToolHeads[1].ParkYPosition, _product.MachineParameters.BedLevelingXYSpeed);

                while (_product.ToolHeads[0].X.IsInMotion || _product.ToolHeads[0].Y.IsInMotion || _product.ToolHeads[1].X.IsInMotion || _product.ToolHeads[1].Y.IsInMotion)
                {
                    Thread.Sleep(100);
                }
            }
            catch (Exception e)
            {
                Logger.WriteLine("Error OnEntry of Homing Routine");
                _product.Halt();
                _machine.Fire(MainTrigger.CriticalError);
            }
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Parking OnExit");
            
            _product.RecoverMachine();
            _product.Halt();
        }
    }
}
