using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using CommonApp;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Microsoft.Extensions.DependencyInjection;
using Stateless;
using System.Threading;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Error;

namespace Essentium3D.Hse240.Services.EventProcessors
{
    public class CriticalProcessor : IEventProcessor, IDescribe
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly IObserver<StatusUpdate> _observableStatus;
        private readonly IHse240 _controller;
        private readonly TokenHandler _cancellationTokenSource;

        public CriticalProcessor(
               IServiceProvider serviceProvider,
               StateMachine<MainState, MainTrigger> stateMachine,
               ObserversList observersList,
               IHse240 controller,
               TokenHandler cancellationTokenSource
                         )
        {
            _stateMachine = stateMachine;
            _serviceProvider = serviceProvider;
            _observableStatus = observersList.GetObserver<StatusUpdate>();
            _controller = controller;
            _cancellationTokenSource = cancellationTokenSource;
        }
     

        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "")
        {
            return $"{Preface}_CriticalProcessor";
        }

        public async Task ProcessEvent(HseEventArgs args)
        {

            GoToRecoveryState(args);
        }


        private void GoToRecoveryState(HseEventArgs args)
        {
            if (!_stateMachine.CanFire(MainTrigger.GO_TO_RECOVERY))
                return;

            _controller.AbortAll();
            _controller.DisableAll();
            _cancellationTokenSource.GetValidToken().Cancel();

            int CanisterIndex = 0;
            for (CanisterIndex = 0; CanisterIndex < 4; CanisterIndex++)
            {
                _controller.CanisterStop(CanisterIndex);
            }

            int prevState = (int)_stateMachine.State;

            _stateMachine.Fire(MainTrigger.GO_TO_RECOVERY);

            _observableStatus.OnNext(new StatusUpdate
            {
                PreviousState = prevState,
                NewState = (int)_stateMachine.State,
                EventDate = DateTime.UtcNow,
            });

            var dbUpdate = new LastExecutedStatus()
            {
                LastStatus = (int)_stateMachine.State,
                ExceutionTime = DateTime.UtcNow,
                PreviousStatus = prevState
            };
            //create scope to update the DB with the new state
            using (IServiceScope scope = _serviceProvider.CreateScope())
            {
                IRepository<LastExecutedStatus> scopedRepository =
                    scope.ServiceProvider.GetRequiredService<IRepository<LastExecutedStatus>>();

                scopedRepository.DeleteAll();
                scopedRepository.Add(dbUpdate);
            }
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));
        }
    }
}
