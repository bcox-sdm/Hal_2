using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.Error;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Newtonsoft.Json.Schema;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public class PrinterStartupService : ServiceValidator, IPrinterStartupService
    {
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly IRepository<LastExecutedStatus> _repository;
        private readonly IProductBase _productBase;
        private readonly IObserver<StatusUpdate> _observer;
        private readonly IWorkflowFlags _workflowFlags;
        
        public PrinterStartupService(StateMachine<MainState, MainTrigger> stateMachine
                                     , IRepository<LastExecutedStatus> repository
                                     , IProductBase productBase
                                     , IObserver<StatusUpdate> observer
                                     , IWorkflowFlags workflowFlags  
                        )
            : base(stateMachine, repository, observer)
        {
            _stateMachine = stateMachine;
            _repository = repository;
            _productBase= productBase;
            _observer = observer;
            _workflowFlags = workflowFlags; 
        }

        public void Connect()
        {
            if (!CanTriggerState(MainTrigger.CONNECT))
                throw new EssentiumHSE240Exception(70001);
            var lastState = GetLastStoredState();

            TriggerState(MainTrigger.CONNECT);
            try
            {
                _productBase.Connect();
                TriggerState(MainTrigger.ENABLE_HV);
            }
            catch (Exception ex)
            {
                TriggerState(MainTrigger.CONNECT_ERROR);
                throw new EssentiumHSE240Exception(99999);
            }

            if (lastState == MainState.PRINTING)
            {
                throw new EssentiumHSE240Exception(70002);
            }
            if (_workflowFlags.IsPrintDisconnected)
            {
                throw new EssentiumHSE240Exception(70002);
            }

        }

        public int GetCurrentStatus()
        {
            return (int)_stateMachine.State;
        }
    }
}
