using System.Threading.Tasks;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.Agito.Domain.Utilities;
using System.Threading;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class ParkingStateConfiguration : IStateConfiguration
    {
        private static IProduct _product;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IProduct routines, StateMachine<MainState, MainTrigger> machine)
        {
            _product = routines;
            _machine = machine;
            _machine.Configure(MainState.PARKING)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.GoToStandby, MainState.STANDBY)
                .Permit(MainTrigger.NonCriticalError, MainState.STANDBY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.CriticalError, MainState.RECOVER) // User HME, Software limits and end routine.
                .OnEntry(OnEntry)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In Parking OnEntry");

            Task.Run(() => Park());
        }

        private static void Park()
        {
            try
            {
                _product.Park();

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

            _product.Halt();
        }

    }
}
