using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.Agito.Domain.Utilities;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class RecoveryStateConfiguration : IStateConfiguration
    {

        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.RECOVER)
                .Permit(MainTrigger.TurnOff, MainState.OFF)
                .Permit(MainTrigger.GoToReady, MainState.READY)
                .OnEntry(OnEntry)
                .OnActivate(OnActivate)
                .OnDeactivate(OnDeactivate)
                .OnExit(OnExit);
        }


        private static void OnEntry()
        {
            Logger.WriteLine("In Recovery OnEntry");

            // Disable before abort to prevent hanging on disabling sync
            _product.DisableAll();
            _product.AbortAll();
        }

        private static void OnActivate()
        {
            Logger.WriteLine("In Recovery OnActivate");
        }

        private static void OnDeactivate()
        {
            Logger.WriteLine("In Recovery OnDeactivate");
        }

        private static void OnExit()
        {
            _product.ResetAxes();
            _product.RecoverMachine();
            _product.ResetLatchedErrors();
            Logger.WriteLine("In Recovery OnExit");
        }
    }
}


