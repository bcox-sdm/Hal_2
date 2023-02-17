using EnumsNET;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public class MaintenaceService : ServiceValidator, IMaintenanceService
    {

        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly IRepository<LastExecutedStatus> _repository;
        private readonly IProductBase _productBase;
        private readonly IObserver<StatusUpdate> _observer;
        private readonly IWorkflowFlags _workflowFlags;
        private CancellationTokenSource _cancelExit;

        public MaintenaceService(IProductBase productBase, StateMachine<MainState, MainTrigger> stateMachine, IRepository<LastExecutedStatus> repository, IObserver<StatusUpdate> observer, IWorkflowFlags workflowFlags) : base(stateMachine, repository, observer)
        {
            _stateMachine = stateMachine;
            _repository = repository;
            _productBase = productBase;
            _observer = observer;
            _workflowFlags = workflowFlags;
        }

        public void Enter(MaintenanceModes mode)
        {
            //TODO: ADD state transitions and validations
            //TODO: Use storage or default files to get Park positions
            double x = 0;
            double y = 0;
            double z = 300;
            switch (mode)
            {
                case MaintenanceModes.General:
                    x = 250;
                    y = 250;
                    z = 300;
                    break;
                case MaintenanceModes.NozzleSwap:
                    break;
                case MaintenanceModes.MaterialSwap:
                    break;
                case MaintenanceModes.BedPrepare:
                    break;
                case MaintenanceModes.WipeStation:
                    break;
                default:
                    break;
            }
            (_productBase as IHse240).MoveToPoint(x, y, z, safeZFirst: true);
            (_productBase as IHse240).DisableEvents.CombineFlags(Hse.Enumerations.Events.AXES_CRITICAL_ERRORS);
            (_productBase as IHse240).DisableEvents.CombineFlags(Hse.Enumerations.Events.SAFETY_SYSTEM);
            (_productBase as IHse240).OpenDoor();


    }

        public void Exit()
        {
            //TODO: ADD state transitions and validations
            (_productBase as IHse240).CloseDoor();

            _cancelExit = new CancellationTokenSource();
            var token = _cancelExit.Token;
            Task task = Task.Run(() =>
            {
                while ((_productBase as IHse240).SafetyStatus != IOBoard.IOBoardLib.Enums.SafetyStatus.Normal)
                {
                    Task.Delay(500);
                    if(token.IsCancellationRequested)
                    {
                        return;
                    }

                }
                _productBase.EnableHighVoltage();
            }, token);
        }

        public void CancelExit()
        {
            if(_cancelExit != null)
            {
                _cancelExit.Cancel();
            }
        }

        public void OpenDoor()
        {
            //TODO: Add state validation for InMaintenanceState
            (_productBase as IHse240).OpenDoor();
        }
        public void CloseDoor()
        {
            //TODO: Add state validation for InMaintenanceState
            (_productBase as IHse240).CloseDoor();
        }

        public int GetCurrentStatus()
        {
            //TODO: not sure if needed
            return 0;
        }
    }
}
