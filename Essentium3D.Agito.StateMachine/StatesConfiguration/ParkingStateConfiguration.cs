using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.Agito.StateMachine.Extensions;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Models;
using Stateless;
using System.Threading;
using System.Threading.Tasks;
using System;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse280.Interfaces;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse280.Settings;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class ParkingStateConfiguration : IStateConfiguration
    {
        private static IHseBase _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IHseBase routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.PARKING)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.GoToStandby, MainState.STANDBY)
                .Permit(MainTrigger.NonCriticalError, MainState.STANDBY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.CriticalError, MainState.RECOVER) // User HME, Software limits and end routine.
                .OnEntryFrom(MainTrigger.Park, OnEntry)
                .OnEntryFrom(MainTrigger.ParkBellow, OnEntryBellows)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In Parking OnEntry");

            Task.Run(() => Park());
        }
        private static void OnEntryBellows()
        {
            Logger.WriteLine("In Parking OnEntryBellows");

            Task.Run(() => Park(ParkOptions.Bellows));
        }

        private static void Park(ParkOptions park = ParkOptions.Purge)
        {
            try
            {
                if (!_product.IsSynchronized())
                {
                    Logger.WriteLine("Axes not synced, error");
                    if (!_machine.IsInState(MainState.RECOVER) && _machine.CanFire(MainTrigger.CriticalError))
                    {
                        _machine.Fire(MainTrigger.CriticalError);
                    }
                    return;
                }

                (_product as Hse280iProduct)?.Park(park);

                while (_product.IsMoving)
                {
                    Thread.Sleep(100);
                }

                _machine.Fire(MainTrigger.GoToStandby);

            }
            catch (System.Exception)
            {

                _machine.Fire(MainTrigger.CriticalError);
            }
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Parking OnExit");

            _product.StopAll();

            Thread.Sleep(100);

            if (_product is IHse280)
            {
                _product.ToolHeads[0].X.SetPositionLimits(_product.ToolHeads[0].X.MinPositionLimit, _product.ToolHeads[1].X.Position - (_product.CncSettings as CncSettings280).ToolHeadSafeDistance);
                _product.ToolHeads[1].X.SetPositionLimits(_product.ToolHeads[0].X.Position + (_product.CncSettings as CncSettings280).ToolHeadSafeDistance, _product.ToolHeads[1].X.MaxPositionLimit);
            }
            else if (_product is IHse240)
            {
                _product.ToolHeads[0].X.SetPositionLimits(_product.ToolHeads[0].X.MinPositionLimit, _product.ToolHeads[1].X.Position);
                _product.ToolHeads[1].X.SetPositionLimits(_product.ToolHeads[0].X.Position, _product.ToolHeads[1].X.MaxPositionLimit);
            }
            else
            {
                throw new Exception($@"Encountered unsupported product {_product}");
            }
        }
    }
}
