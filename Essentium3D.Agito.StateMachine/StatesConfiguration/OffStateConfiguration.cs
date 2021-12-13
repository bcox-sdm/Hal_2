using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Stateless;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
{
    public class OffStateConfiguration : IStateConfiguration
    {
        private static IHseBase _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IHseBase routines, StateMachine<MainState, MainTrigger> machine)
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
