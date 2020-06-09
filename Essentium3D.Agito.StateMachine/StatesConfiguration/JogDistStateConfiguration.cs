using System;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Utilities;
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
        private static Directions _direction;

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
            _direction = jogCommand.Item2;
            try
            {
                _routine.Jog(_axisId, JogType.DISTANCE, _direction);
                //Wait for the messages to be received
                Thread.Sleep(500);
                //Start monitoring the routine
                StartCheckTask();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error OnActivate of Homing Routing");
                _routine.Halt();
                _machine.Fire(MainTrigger.CriticalError);
            }

        }


        private static void OnActivate()
        {
            

        }

        public static void StartCheckTask()
        {
            while (_routine.IsJogging(_axisId))
            {
            }
            _machine.Fire(MainTrigger.Halt);

            /*
             TimeSpan homingTimeOut = TimeSpan.FromSeconds(30);
            if (TimeoutRetryHandler.RetryUntilSuccessOrTimeout(() => !_routine.IsJogging(_axisId),
                homingTimeOut))
            {
                _routine.ResetAllAxes();
                _machine.Fire(MainTrigger.Halt);
                return;
            }
            _routine.Halt();
            Console.WriteLine($"Homing routine Timeout after: {homingTimeOut} seconds");
            _machine.Fire(MainTrigger.NonCriticalError);
            */
        }

        private static void OnExit()
        {
            _routine.Halt();
        }

    }
}
