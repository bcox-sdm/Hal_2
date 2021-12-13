using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.Agito.StateMachine.Extensions;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i;
using Stateless;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class HomingStateConfiguration : IStateConfiguration
    {
        private static IHseBase _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IHseBase routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.HOMING)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.NonCriticalError, MainState.STANDBY)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.GoToStandby, MainState.STANDBY)
                .Permit(MainTrigger.Halt, MainState.STANDBY)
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
                ((HSE280iBase)_product).GoodStateFlag = false;

                if (!_product.IsSynchronized())
                {
                    Logger.WriteLine("Homing Sequence was not successful! Axes not synced");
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
                    if (!_machine.IsInState(MainState.RECOVER) && _machine.CanFire(MainTrigger.CriticalError))
                    {
                        _machine.Fire(MainTrigger.CriticalError);
                    }
                    return;
                }

                _product.SetHomePositions();
                _product.CheckSystem();
            }
            catch (Exception e)
            {
                Logger.WriteLine("Error OnEntry of Homing Routine");
                _product.StopAll();
                if (!_machine.IsInState(MainState.RECOVER) && _machine.CanFire(MainTrigger.CriticalError))
                {
                    _machine.Fire(MainTrigger.CriticalError);
                }
            }

            _machine.Fire(MainTrigger.GoToStandby);
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Homing OnExit");

            _product.StopAll();
        }
    }
}
