using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class ParkingStateConfiguration : IStateConfiguration
    {
        private static IRoutines _routine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRoutines routines, StateMachine<MainState, MainTrigger> machine)
        {
            _routine = routines;
            _machine = machine;
            _machine.Configure(MainState.PARKING)
                //.SubstateOf(MainState.READY)
                //.Permit(MainTrigger.Abort, MainState.RECOVER)
                .Permit(MainTrigger.NonCriticalError, MainState.READY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.CriticalError, MainState.RECOVER) // User HME, Software limits and end routine.
                .OnEntry(() => OnEntry())
                .OnActivate(() => OnActivate())
                .OnDeactivate(() => OnDeactivate())
                .OnExit(() => OnExit());
        }

        private static void OnActivate()
        {
            try
            {

            }
            catch (System.Exception)
            {

                _machine.Fire(MainTrigger.Abort);
            }
        }

        private static void OnEntry()
        {
        }

        private static void OnDeactivate()
        {
        }

        private static void OnExit()
        {
        }
    }
}
