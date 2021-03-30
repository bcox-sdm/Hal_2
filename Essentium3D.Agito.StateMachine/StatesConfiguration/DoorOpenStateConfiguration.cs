using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;
using Stateless;
using System;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;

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
                .Permit(MainTrigger.JogDist, MainState.JOGGING_DIST_DOOR_OPEN)
                .Permit(MainTrigger.JogVel, MainState.JOGGING_VEL_DOOR_OPEN)
                .OnEntry(OnEntry)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In DoorOpen OnEntry");

            Task.Run(OpenDoor);
        }

        private static void OpenDoor()
        {
            try
            {
                _product.ToolHeads[0].Heater.Disable();
                _product.ToolHeads[1].Heater.Disable();
                _product.HAL_EventHandler.DisableEvents |= HSE_Events.CRITICAL_EVENT;
                _product.HAL_EventHandler.DisableEvents |= HSE_Events.SAFETY_SYSTEM;
                _product.HAL_EventHandler.DisableEvents |= HSE_Events.SYNC_AXES_ERROR;
                (_product as DualHeadHSE)?.Park(ParkOptions.Door);

                while (_product.IsMoving)
                {
                    Thread.Sleep(100);
                }
            }
            catch (Exception e)
            {
                Logger.WriteLine("Error OnEntry of OpenDoor Routine");
                _product.Halt();
                if (!_machine.IsInState(MainState.RECOVER) && _machine.CanFire(MainTrigger.CriticalError))
                {
                    _machine.Fire(MainTrigger.CriticalError);
                }
            }
        }


        private static void OnExit()
        {
            Logger.WriteLine("In OpenDoor OnExit");

            _product.Halt();

            Thread.Sleep(2000);

            _product.RecoverMachine();
            _product.ResetLatchedErrors();
            _product.CheckSystem();

            _product.HAL_EventHandler.DisableEvents &= ~HSE_Events.SYNC_AXES_ERROR;
            _product.HAL_EventHandler.DisableEvents &= ~HSE_Events.SAFETY_SYSTEM;
            _product.HAL_EventHandler.DisableEvents &= ~HSE_Events.CRITICAL_EVENT;
        }
    }
}
