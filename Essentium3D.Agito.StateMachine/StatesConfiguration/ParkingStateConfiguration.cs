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
                //.Permit(MainTrigger.Abort, MainState.RECOVER)
                .Permit(MainTrigger.NonCriticalError, MainState.READY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.CriticalError, MainState.RECOVER) // User HME, Software limits and end routine.
                .OnEntry(OnEntry)
                .OnActivate(OnActivate)
                .OnDeactivate(OnDeactivate)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            Logger.WriteLine("In Parking OnEntry");

            try
            {
                _product.Park();
                StartCheckTask();
                
            }
            catch (System.Exception)
            {

                _machine.Fire(MainTrigger.Abort);
            }
        }
        private static void OnActivate()
        {
            Logger.WriteLine("In Parking OnActivate");

            try
            {
                StartCheckTask();

            }
            catch (System.Exception)
            {

                _machine.Fire(MainTrigger.Abort);
            }
        }

        private static void StartCheckTask()
        {
            while (_product.IsMoving)
            {
                Thread.Sleep(100);
            }
            _machine.Fire(MainTrigger.Halt);
        }

        private static void OnDeactivate()
        {
            Logger.WriteLine("In Parking OnDeactivate");

            _product.Halt();
        }

        private static void OnExit()
        {
            Logger.WriteLine("In Parking OnExit");

            _product.Halt();
        }

    }
}
