using Essentium3D.Hse240.StateMachine;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model.PrinterStatus;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public class ServiceValidator
    {
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly IRepository<LastExecutedStatus> _repository;
        public ServiceValidator(StateMachine<MainState, MainTrigger> stateMachine, IRepository<LastExecutedStatus> repository) {
            _stateMachine = stateMachine;
            _repository = repository;
        }

        public bool CanTriggerState(MainTrigger trigger) => _stateMachine.CanFire(trigger);

        public void TriggerState(MainTrigger trigger)
        {
            
            _stateMachine.Fire(trigger);

            var dbUpdate = new LastExecutedStatus() { 
                LastStatus = (int)_stateMachine.State,
                ExceutionTime= DateTime.UtcNow,
            };

            _repository.DeleteAll();
            _repository.Add(dbUpdate); 
        }


    }
}
