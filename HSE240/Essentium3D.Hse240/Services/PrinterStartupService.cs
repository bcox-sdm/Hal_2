using Common.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse.Interfaces.Peripherals;
using Essentium3D.Hse240.Enumerations;
using Essentium3D.Hse240.Error;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Internal.Domain.Model.Config;
using Essentium3D.Storage.Model.PrinterStatus;
using Newtonsoft.Json.Schema;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public class PrinterStartupService : ServiceValidator, IPrinterStartupService
    {
        private readonly IStateMachineIsolated _stateMachine;
        private readonly IRepository<LastExecutedStatus> _repository;
        private readonly IObserver<StatusUpdate> _observer;
        private readonly IWorkflowFlags _workflowFlags;
        private readonly IHse240 _controller;
        private readonly OverrideFlows _overrideFlows;


        public PrinterStartupService(IStateMachineIsolated stateMachine
                                     , IRepository<LastExecutedStatus> repository
                                     , ObserversList observer
                                     , IWorkflowFlags workflowFlags
                                     , IHse240 controller
                                     , OverrideFlows overrideFlows
                        )
            : base(stateMachine, repository, observer)
        {
            _stateMachine = stateMachine;
            _repository = repository;
            _observer = observer.GetObserver<StatusUpdate>();
            _workflowFlags = workflowFlags;
            _controller = controller;
            _overrideFlows= overrideFlows;
        }

        public void Connect()
        {
            if (!CanTriggerState(MainTrigger.CONNECT))
                throw new EssentiumHSE240Exception(70001);
            var lastState = GetLastStoredState();
            try
            {
                TriggerState(MainTrigger.CONNECT);
           
                _controller.Connect();
                if(_controller.IsConnected)
                {
                    DownloadConfigurations();
                    Task.Run(() => _controller.InitializeCanisters());
                }
                else
                {
                    TriggerState(MainTrigger.CONNECT_ERROR);
                    throw new EssentiumHSE240Exception(70000);
                }
            }
            catch (EssentiumHSE240Exception ex)
            {
                Logger.WriteError($"Print Connect Exception Caught: {ex} {ex.StackTrace}");
                throw ex;
            }
            catch (Exception ex)
            {
                Logger.WriteError($"Print Connect Exception Caught: {ex} {ex.StackTrace}");
                TriggerState(MainTrigger.CONNECT_ERROR);
                throw new EssentiumHSE240Exception(99999);
            }

            if (PrinterStates.TakeLikePrinting.HasFlag(lastState))
            {
                _workflowFlags.IsPrintDisconnected = false;
                // TODO: ABORT WHILE DEFINE RECOVERING PRINT ROUTINE
                _controller.AbortAll();
                throw new EssentiumHSE240Exception(70002);
            }
            if (_workflowFlags.IsPrintDisconnected)
            {
                _workflowFlags.IsPrintDisconnected = false;
                // TODO: ABORT WHILE DEFINE RECOVERING PRINT ROUTINE
                _controller.AbortAll();
                throw new EssentiumHSE240Exception(70002);
            }
            AutomaticConnectionRutines(AutomaticConnectionStep.EnableHV);

        }
        private void AutomaticConnectionRutines(AutomaticConnectionStep startIn,bool goToStandBy= false ) {

            (_controller as ISafetyRelay)?.CloseSafetyRelay();
            _controller.CloseDoor();

            if ( startIn <= AutomaticConnectionStep.EnableHV ) 
            {
                InternalEnableHV();
                if (GoToStandBy(goToStandBy)) {
                    return;
                }
            }
            if (startIn <= AutomaticConnectionStep.CommutateXY)
            {
                InternalCommutate();
                if (GoToStandBy(goToStandBy))
                {
                    return;
                }
            }
            if (startIn <= AutomaticConnectionStep.Home)
            {
                InternalHome();
            }

        }

        private bool GoToStandBy(bool GoToStandBy ) {
            if (GoToStandBy)
                TriggerState(MainTrigger.GO_TO_STANDBY);
            return GoToStandBy;
        }
        
        private void DownloadConfigurations() {
            if (_workflowFlags.IsControlConfigured)
            {
                _controller.SetFilamentFeederParameters();
                return;
            }
            _controller.DownloadConfigurations();

            _workflowFlags.IsControlConfigured = true;
        }

        private  void InternalEnableHV()
        {
            if( GetCurrentState() != MainState.ENABLING) 
                TriggerState(MainTrigger.ENABLE_HV);
            // bdc test
            if (_controller.SafetyStatus != IOBoard.IOBoardLib.Enums.SafetyStatus.Normal && !_overrideFlows.SerialPwmDeviceV1)
            {
                throw new EssentiumHSE240Exception(80004);
            }

            if (_workflowFlags.IsHVEnabled)
                return;
           var result =  _controller.EnableHighVoltage();
            if (!result)
            {
                 TryRecover();
            }
        }

        private void TryRecover() {
            
            _controller.Recover();
            /*if (!_controller.GetAxesFault())
            {
                return;
            }*/

            IFilamentFeeder autoFilamentSwap = (_controller as IFilamentFeeder);

           
            var index = 0;
            for (index = 0; index < autoFilamentSwap.GetCanisterNumber(); index++)
            {
                autoFilamentSwap.CanisterReset(index);
            }

            (_controller as ISafetyDoor).CloseDoor();

            var canEnable = _controller.EnableHighVoltage();
            if (!canEnable)
            {
                throw new EssentiumHSE240Exception(80002);
            }
           Thread.Sleep(1000);
            _controller.ResetAxes();
            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, CommonEvents.ResetEventLatch));

            Thread.Sleep(1000);

            if (_controller.GetAxesFault())
            {
                throw new EssentiumHSE240Exception(80002);
            }
        }

        private void InternalCommutate()
        {
            if (GetCurrentState() != MainState.COMMUTATING)
                TriggerState(MainTrigger.COMMUTATE);
            if (_workflowFlags.IsCommutated)
                return;
            var result = _controller.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE);
            if (!result)
                throw new EssentiumHSE240Exception(80001);
        }

        private void InternalHome()
        {
            if (GetCurrentState() != MainState.HOMING)
                TriggerState(MainTrigger.HOME);
            if (!_workflowFlags.IsHomed)
            {
                var result = _controller.HomeAll();
                if (!result)
                    throw new EssentiumHSE240Exception(80002);
            }
            TriggerState(MainTrigger.GO_TO_STANDBY);

        }


        public int GetCurrentStatus()
        {
            return (int)_stateMachine.State;
        }

        public void ContinueConnecting()
        {
            if (!CanTriggerState(MainTrigger.ENABLE_HV) && GetCurrentState()!= MainState.ENABLING)
                throw new EssentiumHSE240Exception(70001);
            _workflowFlags.IsPrintDisconnected = false; 
            AutomaticConnectionRutines(AutomaticConnectionStep.EnableHV);
        }

        public void EnableHV(bool GoToStandBy)
        {
            if (!CanTriggerState(MainTrigger.ENABLE_HV) && GetCurrentState() != MainState.ENABLING)
                throw new EssentiumHSE240Exception(70001);
            AutomaticConnectionRutines(AutomaticConnectionStep.EnableHV, GoToStandBy);
        }

        public void Commute(bool GoToStandBy)
        {
            if (!CanTriggerState(MainTrigger.COMMUTATE) && GetCurrentState() != MainState.COMMUTATING)
                throw new EssentiumHSE240Exception(70001);
            AutomaticConnectionRutines(AutomaticConnectionStep.CommutateXY, GoToStandBy);
        }

        public void Home()
        {
            if (!CanTriggerState(MainTrigger.HOME) && GetCurrentState() != MainState.HOMING )
                throw new EssentiumHSE240Exception(70001);
            AutomaticConnectionRutines(AutomaticConnectionStep.Home);
        }
    }
}
