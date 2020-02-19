using System;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    class JogVelStateConfiguration
    {
        private static IRoutines _routine;
        private static StateMachine<MainState, MainTrigger> _machine;

        public static void Configure(IRoutines routines, StateMachine<MainState, MainTrigger> machine,
            StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<string, Directions>> jogVelTrigger)
        {
            _routine = routines;
            _machine = machine;
            _machine.Configure(MainState.JOGGING_VEL)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.Halt, MainState.READY)
                .Permit(MainTrigger.NonCriticalError, MainState.READY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.CriticalError, MainState.RECOVER) // User HME, Software limits and end routine.
                                                                      //.PermitReentry()
                .OnEntryFrom(jogVelTrigger, OnEntry)
                .OnExit(OnExit);
        }

        private static void OnEntry(Tuple<string, Directions> jogCommand)
        {
            _routine.Jog(jogCommand.Item1, JogType.VELOCITY, jogCommand.Item2);
        }

        private static void OnExit()
        {
            _routine.Halt();

        }

    }
}
