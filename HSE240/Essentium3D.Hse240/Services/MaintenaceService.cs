using EnumsNET;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model;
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
        private readonly IRepository<MaintenanceModeTable> _table;
        private readonly IProductBase _productBase;
        private readonly IObserver<StatusUpdate> _observer;
        private readonly IWorkflowFlags _workflowFlags;
        private CancellationTokenSource _cancelExit;

        public MaintenaceService(IProductBase productBase, StateMachine<MainState, MainTrigger> stateMachine, IRepository<LastExecutedStatus> repository, IRepository<MaintenanceModeTable> maintenanceTable, IObserver<StatusUpdate> observer, IWorkflowFlags workflowFlags) : base(stateMachine, repository, observer)
        {
            _stateMachine = stateMachine;
            _table = maintenanceTable;
            _repository = repository;
            _productBase = productBase;
            _observer = observer;
            _workflowFlags = workflowFlags;
        }

        public async Task Enter(MaintenanceModes mode)
        {
            //TODO: ADD state transitions and validations
            //TODO: Use storage or default files to get Park positions
            var values = await _table.Single(d => d.MaintenanceModeId == (int)mode);
            double x = values.PosX;
            double y = values.PosY;
            double z = values.PosZ;

            (_productBase as IHse240).MoveToPoint(x, y, z, safeZFirst: true);
            (_productBase as IHse240).DisableEvents.CombineFlags(Hse.Enumerations.Events.AXES_CRITICAL_ERRORS);
            (_productBase as IHse240).DisableEvents.CombineFlags(Hse.Enumerations.Events.SAFETY_SYSTEM);
            (_productBase as IHse240).OpenDoor();

    }

        public async Task Exit()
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

        public async Task CancelExit()
        {
            if(_cancelExit != null)
            {
                _cancelExit.Cancel();
            }
        }

        public async Task OpenDoor()
        {
            //TODO: Add state validation for InMaintenanceState
            (_productBase as IHse240).OpenDoor();
        }
        public async Task CloseDoor()
        {
            //TODO: Add state validation for InMaintenanceState
            (_productBase as IHse240).CloseDoor();
        }

        public int GetCurrentStatus()
        {
            return (int)_stateMachine.State;
        }
    }
}
