using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Stateless;
using System;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse280.Settings;
using Essentium3D.Hse280.Models;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class DoorOpenStateConfiguration : IStateConfiguration
    {
        private static IHse _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static bool ActiveTouchDone = false;

        private static bool _exited = false;
        public static void Configure(IHse routines, StateMachine<MainState, MainTrigger> machine)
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
                _product.DisableEvents |= Events.CRITICAL_EVENT;
                _product.DisableEvents |= Events.SAFETY_SYSTEM;
                _product.DisableEvents |= Events.SYNC_AXES_ERROR;
                (_product as Hse280iProduct)?.Park(ParkOptions.Door);

                while (_product.IsMoving)
                {
                    Thread.Sleep(100);
                }

                if ((_product.UserSettings as UserSettings)?.BypassOpenDoorZPrimeCheck ?? false)
                {
                    ActiveTouchDone = true;
                }
                else
                {
                    if (!ActiveTouchDone)
                    {
                        Task.Run(TouchTask);
                    }
                }
            }
            catch (Exception e)
            {
                Logger.WriteLine("Error OnEntry of OpenDoor Routine");
                _product.StopAll();
                if (!_machine.IsInState(MainState.RECOVER) && _machine.CanFire(MainTrigger.CriticalError))
                {
                    _machine.Fire(MainTrigger.CriticalError);
                }
            }
        }

        private static void TouchTask()
        {
            Logger.WriteLine($"Open Door Touch Sensor Check Started {(_product.ToolHeadStatusList[0] as IHSEToolStatus).TouchSensor.Value}");

            // loop while the sensor is false, we haven't exited the state (critical error or abort), or done it already
            while (!(_product.ToolHeadStatusList[0] as IHSEToolStatus).TouchSensor.Value && !_exited && !ActiveTouchDone)
            {
                Thread.Sleep(100);
            }
            if ((_product.ToolHeadStatusList[0] as IHSEToolStatus).TouchSensor.Value)
            {
                ActiveTouchDone = true;
            }

            Logger.WriteLine($"Open Door Touch Sensor Check Done {(_product.ToolHeadStatusList[0] as IHSEToolStatus).TouchSensor.Value}");
        }


        private static void OnExit()
        {
            Logger.WriteLine("In OpenDoor OnExit");

            _exited = false;

            _product.StopAll();

            Thread.Sleep(2000);

            _product.Recover();
            _product.ResetLatchedErrors();
            _product.CheckSystem();

            _product.DisableEvents &= ~Events.SYNC_AXES_ERROR;
            _product.DisableEvents &= ~Events.SAFETY_SYSTEM;
            _product.DisableEvents &= ~Events.CRITICAL_EVENT;
        }
    }
}
