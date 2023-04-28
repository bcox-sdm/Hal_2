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
            AppEvents.HseEventCritical.Event += Process;
            _stateMachine = stateMachine;
            _serviceProvider=serviceProvider;
            _observableStatus = observersList.GetObserver<StatusUpdate>();
        }

        public void Process(IDescribe sender, GatedEventBase ThisEvent, HseEventArgs args)
        {
            //for now always go to error state
            if (!_stateMachine.CanFire(MainTrigger.GO_TO_RECOVERY))
                return;

            _controller.AbortAll();
            _controller.DisableAll();

            _stateMachine.Fire(MainTrigger.GO_TO_RECOVERY);

            _observableStatus.OnNext(new StatusUpdate
            {
                PreviousState = 0,
                NewState = (int)_stateMachine.State,
                EventDate = DateTime.UtcNow,
            });
            //create scope to update the DB with the new state
        }
    }
}
