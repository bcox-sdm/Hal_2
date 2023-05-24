using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Model;
using MongoDB.Bson;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Internal.Domain.Model;
using Microsoft.Extensions.DependencyInjection;
using Essentium3D.Storage.Context;

namespace Essentium3D.Hse240.Services
{
    public class CriticalEventProcessor 
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly IObserver<StatusUpdate> _observableStatus;
        private readonly IHse240 _controller;
        public CriticalEventProcessor(
               IServiceProvider serviceProvider,
               StateMachine<MainState, MainTrigger> stateMachine,
               ObserversList observersList,
               IHse240 controller
              )
        { 
            AppEvents.HseEvent.Event += Process;
            _stateMachine = stateMachine;
            _serviceProvider=serviceProvider;
            _observableStatus = observersList.GetObserver<StatusUpdate>();
            _controller = controller;
        }

        public void Process(IDescribe sender, GatedEventBase ThisEvent, HseEventArgs args)
        {
            if (args.Severity == ErrorSeverity.Critical)
            {
                //for now always go to error state
                if (!_stateMachine.CanFire(MainTrigger.GO_TO_RECOVERY))
                    return;

                _controller.AbortAll();
                _controller.DisableAll();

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
            }
        }
    }
}
