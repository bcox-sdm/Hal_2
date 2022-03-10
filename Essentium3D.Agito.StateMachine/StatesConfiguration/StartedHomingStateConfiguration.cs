using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.Agito.StateMachine.Extensions;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;
using Stateless;
using System;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Enumerations;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class StartedHomingStateConfiguration : IStateConfiguration
    {
        private static IHseBase _product;
        private static StateMachine<MainState, MainTrigger> _machine;
        public static bool InitialHomeComplete { get; set; }

        public static void Configure(IHseBase routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.STARTED_HOMING)
                .Permit(MainTrigger.NonCriticalError, MainState.STANDBY)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.DoorOpen, MainState.DOOR_OPEN)
                .OnEntry(OnEntry)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In Started Homing OnEntry");

            // Start homing thread
            Task.Run(() => Home());
        }

        private static void Home()
        {
            try
            {
                AgitoToolHeadAlarms thAlarm0 = ((AgitoToolHeadAlarms)_product.ToolHeadAlarmsList[0]);
                AgitoToolHeadAlarms thAlarm1 = ((AgitoToolHeadAlarms)_product.ToolHeadAlarmsList[1]);

                if (!thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE) ||
                    !thAlarm0.StatRegY.Value.HasFlag(StatReg.COMMUTATION_DONE) ||
                    !thAlarm1.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE) ||
                    !thAlarm1.StatRegY.Value.HasFlag(StatReg.COMMUTATION_DONE))
                {
                    Logger.WriteLine("Commutating Axes");

                    if (_product is IAgitoProduct)
                    {
                        (_product as IAgitoProduct).CommutateMainAxes(ComtMode.JUMP_TO_ZERO_PHASE);
                    }
                    else
                    {
                        throw new Exception("Failed to home. Product is not an Agito Product.");
                    }

                    while (((Hse280iProduct)_product).IsCommutating)
                    {
                        Thread.Sleep(500);
                    }
                }

                Thread.Sleep(1000);

                _product.DisableEvents &= ~HSE_Events.AXES_CRITICAL_ERRORS;
                _product.ResetLatchedErrors();
                _product.CheckSystem();

                if (!thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE) ||
                    !thAlarm0.StatRegY.Value.HasFlag(StatReg.COMMUTATION_DONE) ||
                    !thAlarm1.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE) ||
                    !thAlarm1.StatRegY.Value.HasFlag(StatReg.COMMUTATION_DONE) ||
                    _product.IsAborted)
                {
                    Logger.WriteLine("Commutation was not successful!");
                    _product.StopAll();
                    _machine.Fire(MainTrigger.CriticalError);
                    return;
                }
                
                Thread.Sleep(500);

                if (!_product.IsSynchronized())
                {
                    Logger.WriteLine("Homing Sequence was not successful! Axes not synced");
                    InitialHomeComplete = false;
                    if (!_machine.IsInState(MainState.RECOVER) && _machine.CanFire(MainTrigger.CriticalError))
                    {
                        _machine.Fire(MainTrigger.CriticalError);
                    }
                    return;
                }

                Thread.Sleep(500);

                bool isHomeRoutineSuccesful = _product.HomeAll();

                while (_product.IsHoming)
                {
                    Thread.Sleep(100);
                }

                if (!isHomeRoutineSuccesful)
                {
                    Logger.WriteLine("Homing Sequence was not successful!");
                    InitialHomeComplete = false;
                    if (!_machine.IsInState(MainState.RECOVER) && _machine.CanFire(MainTrigger.CriticalError))
                    {
                        _machine.Fire(MainTrigger.CriticalError);
                    }
                    return;
                }

                _product.SetHomePositions();
                _product.CheckSystem();

                InitialHomeComplete = true;
                _machine.Fire(MainTrigger.DoorOpen);
            }
            catch (Exception e)
            {
                Logger.WriteLine("Error OnEntry of Homing Routine");
                _product.StopAll();
                InitialHomeComplete = false;
                _machine.Fire(MainTrigger.CriticalError);
            }
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Started Homing OnExit");
            
            _product.StopAll();
        }
    }
}
