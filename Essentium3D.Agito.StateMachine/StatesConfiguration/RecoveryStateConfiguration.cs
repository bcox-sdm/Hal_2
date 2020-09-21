using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Interfaces;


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



        private static void OnActivate()
        {
        }

        private static void OnEntry()
        {
            _product.AbortAll();
            _product.DisableAll();
        }

        private static void OnDeactivate()
        {
        }

        private static void OnExit()
        {
        }
    }
}


