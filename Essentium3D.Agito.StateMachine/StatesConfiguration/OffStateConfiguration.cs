using System;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    public class OffStateConfiguration : IStateConfiguration
    {
        private static IRoutines _routine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRoutines routines, StateMachine<MainState, MainTrigger> machine)
        {
            _routine = routines;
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
            //if(_routine.Connect())
            Logger.WriteLine($"Turning TurnOff....");
            _routine.TurningOff();
            Logger.WriteLine($"Disconnecting....");
            _routine.Disconnect();
        }

        private static void OnActivate()
        {
        }

        private static void OnExit()
        {
        }

        private static void OnDeactivate()
        {
        }
    }
}
