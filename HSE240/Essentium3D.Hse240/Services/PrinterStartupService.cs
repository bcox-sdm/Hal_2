using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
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
    public class PrinterStartupService : ServiceValidator, IPrinterStartupService
    {
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly IRepository<LastExecutedStatus> _repository;
        private readonly IProductBase _productBase;
        public PrinterStartupService(StateMachine<MainState, MainTrigger> stateMachine
                                     , IRepository<LastExecutedStatus> repository
                                     , IProductBase productBase
                        )
            : base(stateMachine, repository)
        {
            _stateMachine = stateMachine;
            _repository = repository;
            _productBase= productBase;
        }

        public void Connect()
        {
            if (!CanTriggerState(MainTrigger.CONNECT))
                //TODO: NEED TO DEFINE ERROR MESSAGE STRUCTURE
                throw new EssentiumException(70001,string.Empty, "Invalid action for the current state");

            TriggerState(MainTrigger.CONNECT);
            try
            {
                _productBase.Connect();
            }
            catch (Exception ex)
            {
                TriggerState(MainTrigger.CONNECT_ERROR);
                throw new EssentiumException(99999, string.Empty, "Unknown Error");
            }
        }
    }
}
