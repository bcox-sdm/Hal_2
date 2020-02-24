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

        //TODO Check with ITEXICO
        private static CancellationTokenSource _tokenSource;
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

        //TODO Check with ITEXICO
        private static void OnActivate()
        {
            //Not Sure of this code:
            _tokenSource = new CancellationTokenSource();
            var ct = _tokenSource.Token;

            StartCheckTask(ct);
        }

        //TODO Check with ITEXICO
        public static void StartCheckTask(CancellationToken ct)
        {
            
            //Task.Run(() => {
            //    // Were we already canceled?
            //    ct.ThrowIfCancellationRequested();

            //    while (_routine.IsJogging)
            //    {
            //        if (ct.IsCancellationRequested)
            //        {
            //            ct.ThrowIfCancellationRequested();
            //        }
            //    }
            //    _machine.Fire(MainTrigger.Halt);
            //}, _tokenSource.Token);

            do
            {

            } while (_routine.IsJogging(_axisId));
            _machine.Fire(MainTrigger.Halt);

        }

        private static void OnExit()
        {
            //TODO Check with ITEXICO
            _tokenSource.Cancel();
            _routine.Halt();
        }

    }
}
