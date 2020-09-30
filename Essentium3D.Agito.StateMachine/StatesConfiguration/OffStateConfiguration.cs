using System;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Essentium3D.HAL.Builder.Interfaces;
using Stateless;
using Essentium3D.HAL.Builder.Interfaces;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class OffStateConfiguration : IStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine = machine;
            _machine.Configure(MainState.OFF)
                .Permit(MainTrigger.Connect, MainState.CONNECTING)
                .OnEntry(OnEntry, "Shutdown all and disconnect")
                .OnActivate(OnActivate)
                .OnDeactivate(OnDeactivate)
                .OnExit(OnExit);
        }


        private static void OnEntry()
        {
            Logger.WriteLine("In Off OnEntry");

            //if(_product.Connect())
            //_product.AbortAll();
            Logger.WriteLine($"Turning TurnOff....");
            _product.DisableAll();
            Logger.WriteLine($"Disconnecting....");
            _product.Disconnect();
        }

        private static void OnActivate()
        {
            Logger.WriteLine("In Off OnActivate");
        }

        private static void OnDeactivate()
        {
            Logger.WriteLine("In Off OnDeactivate");
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Off OnExit");
        }
    }
}
