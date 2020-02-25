using System;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;

namespace Essentium3D.AgitoController.StatesConfiguration
{
    class JogDistStateConfiguration
    {
        private static IRoutines _routine;
        private static StateMachine<MainState, MainTrigger> _machine;

        private static string _axisId;

        public static void Configure(IRoutines routines, StateMachine<MainState, MainTrigger> machine,
            StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<string, Directions>> jogDistTrigger)
        {
            _routine = routines;
            _machine = machine;
            _machine.Configure(MainState.JOGGING_DIST)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.Halt, MainState.READY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.NonCriticalError, MainState.READY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.CriticalError, MainState.RECOVER) // User HME, Software limits and end routine.
                .OnEntryFrom(jogDistTrigger, OnEntry)
                .OnActivate(OnActivate)
                .OnExit(OnExit);
        }


        private static void OnEntry(Tuple<string, Directions> jogCommand)
        {
            _axisId = jogCommand.Item1;
            _routine.Jog(jogCommand.Item1, JogType.DISTANCE, jogCommand.Item2);

        }

        
        private static void OnActivate()
        {
            StartCheckTask();
        }

        public static void StartCheckTask()
        {
            
                do
                {
                    Thread.Sleep(1000);
                } while (_routine.IsJogging(_axisId));
                _machine.Fire(MainTrigger.Halt);
            

        }

        private static void OnExit()
        {
            _routine.Halt();
        }

    }
}
