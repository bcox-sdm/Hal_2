using System.Threading.Tasks;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using Essentium3D.HAL.Builder.Interfaces;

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
                .OnActivateAsync(OnActivate)
                .OnExit(OnExit);
        }

        private static void OnEntry()
        {
            try
            {
                _product.Park();
            }
            catch (System.Exception)
            {

                _machine.Fire(MainTrigger.Abort);
            }
        }
        private static async Task OnActivate()
        {

            await StartCheckTask(); //Wait for routine to be completed

        }

        public static async Task StartCheckTask()
        {
            await Task.Run(() => {
                while (_product.IsMoving)
                {

                }
                _machine.Fire(MainTrigger.Halt);
            });
        }

        private static void OnExit()
        {
            _product.Halt();
        }

    }
}
