using Common;
using Common.Events;
using Common.GatedEvents;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Stateless;
using System;
using System.Linq;

namespace Essentium3D.Hse240.Services
{
    public class ServiceValidator : DeviceBase, IDescribe
    {
        private readonly IStateMachineIsolated _stateMachine;
        private readonly IRepository<LastExecutedStatus> _repository;
        private readonly IObserver<StatusUpdate> _observableStatus;

        public ServiceValidator(IStateMachineIsolated stateMachine, IRepository<LastExecutedStatus> repository, ObserversList observableStatus) {
            _stateMachine = stateMachine;
            _repository = repository;
            _observableStatus = observableStatus.GetObserver<StatusUpdate>();
        }

        public bool CanTriggerState(MainTrigger trigger) => _stateMachine.CanFire(trigger);

        public void TriggerState(MainTrigger trigger)
        {
            if (!CanTriggerState(trigger))
            {
                System.Diagnostics.Debug.WriteLine($"Invalid State Transition. No specified trigger {trigger} for {_stateMachine.State}");
                return;
            }

            int prevState = (int)_stateMachine.State;
            _stateMachine.Fire(trigger);

            if (CommonEvents.PrinterState != null)
            {
                System.Diagnostics.Debug.WriteLine($"New State: {_stateMachine.State}");
                CommonEvents.Processor.DoTask(new TaskEvent<PrinterStateArgs>(this, CommonEvents.PrinterState, new PrinterStateArgs(_stateMachine.State)));
            }

            var dbUpdate = new LastExecutedStatus() { 
                LastStatus = (int)_stateMachine.State,
                ExceutionTime= DateTime.UtcNow,
                PreviousStatus = prevState
            };
            _observableStatus.OnNext(new StatusUpdate { 
                 PreviousState= prevState,
                 NewState= (int)_stateMachine.State,
                 EventDate= DateTime.UtcNow,
            });
            try
            {
                _repository.DeleteAll();
                _repository.Add(dbUpdate);
            }catch (Exception ex) { }
        }

        public MainState GetLastStoredState()
        {
            var lastState= _repository.All().FirstOrDefault();
            if (lastState == null)
                return MainState.INITIALIZING;
            return (MainState)lastState.LastStatus;
        }

        public MainState GetCurrentState() => _stateMachine.State;

        public string Describe(string Preface = "") { return Preface + GetType().Name; }
    }
}
