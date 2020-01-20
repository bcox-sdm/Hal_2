using System;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Essentium3D.AgitoController.Triggers;
using Stateless;

namespace Essentium3D.AgitoController.StatesConfiguration { 
    class JogDistStateConfiguration
    {
        private static IRoutines _routine;
        private static StateMachine<MainState, MainTrigger> _machine;

        //TODO Check with ITEXICO
        private static CancellationTokenSource _tokenSource;


        public static void Configure(IRoutines routines, StateMachine<MainState, MainTrigger> machine,
            StateMachine<MainState, MainTrigger>.TriggerWithParameters<Tuple<char, Directions>> jogDistTrigger)
        {
            _routine = routines;
            _machine = machine;
            _machine.Configure(MainState.JOGGING_DIST)
                .SubstateOf(MainState.READY)
                .Permit(MainTrigger.Halt, MainState.READY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.NonCriticalError, MainState.READY) // User HME, Software limits and end routine.
                .Permit(MainTrigger.CriticalError, MainState.RECOVER) // User HME, Software limits and end routine.
                .OnEntryFrom(jogDistTrigger, OnEntry)
                .OnActivateAsync(OnActivate)
                .OnExit(OnExit);
        }


        private static void OnEntry(Tuple<char,Directions> jogCommand)
        {
            switch (jogCommand.Item1)
            {
                case 'X':
                    _routine.XJogDistance(jogCommand.Item2);
                    break;
                case 'Y':
                    _routine.YJogDistance(jogCommand.Item2);
                    break;
                case 'Z':
                    _routine.ZJogDistance(jogCommand.Item2);
                    break;
                case 'E':
                    _routine.EJogDistance(jogCommand.Item2);
                    break;

            }
        }

        //TODO Check with ITEXICO
        private static async Task OnActivate()
        {
            //Not Sure of this code:
            _tokenSource = new CancellationTokenSource(); 
            var ct = _tokenSource.Token;

            await StartCheckTask(ct);
        }

        //TODO Check with ITEXICO
        public static async Task StartCheckTask(CancellationToken ct)
        {
            await Task.Run(() => {
                // Were we already canceled?
                ct.ThrowIfCancellationRequested();

                while (_routine.IsJogging)
                {
                    if (ct.IsCancellationRequested)
                    {
                        ct.ThrowIfCancellationRequested();
                    }
                }
                _machine.Fire(MainTrigger.Halt);
            }, _tokenSource.Token);
        }

        private static void OnExit()
        {
            //TODO Check with ITEXICO
            _tokenSource.Cancel();
            _routine.Halt();
        } 

    }
}
