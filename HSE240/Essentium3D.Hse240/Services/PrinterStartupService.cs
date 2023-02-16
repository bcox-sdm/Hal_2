using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.Enumerations;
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
        private readonly IObserver<StatusUpdate> _observer;
        private readonly IWorkflowFlags _workflowFlags;
        private readonly IHse240 _controller;
        

        public PrinterStartupService(StateMachine<MainState, MainTrigger> stateMachine
                                     , IRepository<LastExecutedStatus> repository
                                     , IObserver<StatusUpdate> observer
                                     , IWorkflowFlags workflowFlags
                                     , IHse240 controller
                        )
            : base(stateMachine, repository, observer)
        {
            _stateMachine = stateMachine;
            _repository = repository;
            _observer = observer;
            _workflowFlags = workflowFlags;
            _controller = controller;
        }

        public void Connect()
        {
            if (!CanTriggerState(MainTrigger.CONNECT))
                throw new EssentiumHSE240Exception(70001);
            var lastState = GetLastStoredState();

            TriggerState(MainTrigger.CONNECT);
            try
            {
                _controller.Connect();
                DownloadConfigurations();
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
            AutomaticConnectionRutines(AutomaticConnectionStep.EnableHV);

        }
        private void AutomaticConnectionRutines(AutomaticConnectionStep startIn ) {

            if ( startIn <= AutomaticConnectionStep.EnableHV ) 
            {
                EnableHV();
            }
            if (startIn <= AutomaticConnectionStep.CommutateXY)
            {
                Commutate();
            }
            if (startIn <= AutomaticConnectionStep.Home)
            {
                Home();
            }

        }
        private void DownloadConfigurations() {
            if (_workflowFlags.IsControlConfigured)
                return;
            _controller.DownloadConfigurations();
            _workflowFlags.IsControlConfigured = true;
        }

        private void EnableHV()
        {
            TriggerState(MainTrigger.ENABLE_HV);
            if (_workflowFlags.IsHVEnabled)
                return;
            _controller.EnableAll();
        }

        private void Commutate()
        {
            TriggerState(MainTrigger.COMMUTATE);
            if (_workflowFlags.IsCommutated)
                return;
            _controller.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE);
        }

        private void Home()
        {
            TriggerState(MainTrigger.HOME);
            if (!_workflowFlags.IsHomed)
                _controller.HomeAll();
            TriggerState(MainTrigger.GO_TO_STANDBY);

        }


        public int GetCurrentStatus()
        {
            return (int)_stateMachine.State;
        }
    }
}
