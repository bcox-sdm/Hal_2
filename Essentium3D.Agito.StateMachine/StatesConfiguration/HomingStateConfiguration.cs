using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.HAL;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;
using System;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class HomingStateConfiguration : IStateConfiguration
    {
        private static IRoutines _routine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRoutines routines, StateMachine<MainState, MainTrigger> machine)
        {
            _routine = routines;
            _machine = machine;
            _machine.Configure(MainState.HOMING)
                .Permit(MainTrigger.NonCriticalError, MainState.READY)
                .Permit(MainTrigger.CriticalError, MainState.RECOVER)
                .Permit(MainTrigger.GoToReady, MainState.READY)
                .OnEntry(() => OnEntry())
                .OnActivate(() => OnActivate())
                .OnDeactivate(() => OnDeactivate())
                .OnExit(() => OnExit());
        }

        private static void OnActivate()
        {
            Console.WriteLine("Homing Activated");
            try
            {
                _routine.Home();
                _machine.Fire(MainTrigger.GoToReady);

            }
            catch (Exception)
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
