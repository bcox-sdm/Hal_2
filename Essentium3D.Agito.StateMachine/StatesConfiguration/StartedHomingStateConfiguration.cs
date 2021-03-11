using System;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;
using Stateless;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class StartedHomingStateConfiguration : IStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine)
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
                AgitoToolHeadAlarms thAlarm0 = ((AgitoToolHeadAlarms)_product.HAL_EventHandler.ToolHeadAlarmsList[0]);
                AgitoToolHeadAlarms thAlarm1 = ((AgitoToolHeadAlarms)_product.HAL_EventHandler.ToolHeadAlarmsList[1]);

                Console.WriteLine($"{thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE)}");

                if (!thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE) ||
                    !thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE) ||
                    !thAlarm1.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE) ||
                    !thAlarm1.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE))
                {
                    Logger.WriteLine("Commutating Axes");
                    _product.CommutateMainAxes(ComtMode.JUMP_TO_ZERO_PHASE);

                    while (((DualHeadHSE)_product).IsCommutating)
                    {
                        Thread.Sleep(500);
                    }

                    Console.WriteLine($"{thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE)}");
                }

                Thread.Sleep(1000);

                _product.CheckSystem();

                Console.WriteLine($"{thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE)}");

                if (!thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE) ||
                    !thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE) ||
                    !thAlarm1.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE) ||
                    !thAlarm1.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE))
                {
                    Logger.WriteLine("Commutation was not successful!");
                    _product.Halt();
                    _machine.Fire(MainTrigger.CriticalError);
                    return;
                }
                
                _product.HomeAll();

                while (_product.IsHoming)
                {
                    Thread.Sleep(100);
                }

                if (!_product.IsHomeSuccessful)
                {
                    Logger.WriteLine("Homing Sequence was not successful!");
                    _machine.Fire(MainTrigger.CriticalError);
                    return;
                }

                _product.SetHomePositions();
                bool stat = _product.CheckAxesErrors();
                _product.ResetAxes();

                if (stat)
                {
                    _machine.Fire(MainTrigger.NonCriticalError);
                    Logger.WriteLine($"NonCriticalError: {_product.HAL_EventHandler.ReportVendorSpecificError()}");
                }
            }
            catch (Exception e)
            {
                Logger.WriteLine("Error OnEntry of Homing Routine");
                _product.Halt();
                _machine.Fire(MainTrigger.CriticalError);
            }

            _machine.Fire(MainTrigger.DoorOpen);
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Started Homing OnExit");
            
            _product.Halt();
        }
    }
}
