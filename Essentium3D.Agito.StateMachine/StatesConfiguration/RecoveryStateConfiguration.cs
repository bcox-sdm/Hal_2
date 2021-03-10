using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.StateMachine.States;
using Essentium3D.Agito.StateMachine.Triggers;
using Essentium3D.AgitoController;
using Essentium3D.HAL.Builder.Interfaces;
using Stateless;
using System.Threading;

namespace Essentium3D.Agito.StateMachine.StatesConfiguration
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
            _product.ResetLatchedErrors();
            _product.RecoverMachine();
            Thread.Sleep(500);
            Logger.WriteLine("In Recovery OnExit");
        }
    }
}


