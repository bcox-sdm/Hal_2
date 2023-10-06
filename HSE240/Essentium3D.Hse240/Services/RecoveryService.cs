using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.Error;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DB = Essentium3D.Storage.Model.MaterialManagment;

namespace Essentium3D.Hse240.Services
{
    public class RecoveryService : ServiceValidator, IRecoveryService
    {
        private readonly IRepository<PreHeatRanges> _repository;
        private readonly IObserver<PreHeatStatus> _observer;
        private readonly IObserver<PrintStatus> _observerPrintStatus;
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly IHse240Peripherals _ioBoardService;
        private readonly IWorkflowFlags _workflowFlags;
        private readonly IHse240 _controller;
        private readonly IObserver<PreHeatStatus> _observerPrinterStatus;
        private readonly IMaterialManagmentService _materialManagmentService;
        private readonly IRepository<DB.PrinterModel> _repositoryPrinterModel;
        private readonly IPrinterStartupService _printerStartupService;
        private readonly TokenHandler _cancellationTokenSource;
        public RecoveryService(IRepository<PreHeatRanges> repository,
               ObserversList observersList,
               StateMachine<MainState, MainTrigger> stateMachine,
               IRepository<LastExecutedStatus> repositoryLastExecution,
               IHse240Peripherals ioBoardService,
               IWorkflowFlags workflowFlags,
               IHse240 controller,
               IMaterialManagmentService materialManagmentService,
               IRepository<DB.PrinterModel> repositoryPrinterModel,
               IPrinterStartupService printerStartupService,
                TokenHandler cancellationTokenSource
               )
         : base(stateMachine, repositoryLastExecution, observersList)
        {
            _repository = repository;
            _observer = observersList.GetObserver<PreHeatStatus>();
            _observerPrintStatus = observersList.GetObserver<PrintStatus>();
            _ioBoardService = ioBoardService;
            _workflowFlags = workflowFlags;
            _controller = controller;
            _materialManagmentService = materialManagmentService;
            _repositoryPrinterModel = repositoryPrinterModel;
            _printerStartupService = printerStartupService;
            _cancellationTokenSource = cancellationTokenSource;
        }

        public async Task ResetAxes()
        {
            _controller.ResetAxes();
            _controller.ResetLatchedErrors();
        }

        public async Task TryRecover(bool Complete)
        {
            
            if (GetCurrentState() != MainState.RECOVERING && Complete)
                throw new EssentiumHSE240Exception(70001);

            IAutoFilamentSwap autoFilamentSwap = (_controller as IAutoFilamentSwap);


            _controller.Recover();
            var index = 0;
            for (index = 0; index < autoFilamentSwap.GetCanisterNumber(); index++)
            {
                autoFilamentSwap.RecoverCanisters(index);
            }

             (_controller as ISafetyDoor).CloseDoor();


            _controller.EnableHighVoltage();
            await Task.Delay(1000);
            _controller.ResetAxes();
            CommonEvents.Processor.AddTask(new TaskEvent(this, CommonEvents.ResetEventLatch));


            if (!Complete) {
                return;
            }

            await Task.Delay(1000);
            var result = _controller.GetAxisFault();
           

            if (_controller.GetAxisFault())
            {
                return;
            }

            var machine =_controller as Essentium3D.Hse240.Models.Hse240;
            machine.CloseStream();

            _printerStartupService.ContinueConnecting();
        }
    }
}
