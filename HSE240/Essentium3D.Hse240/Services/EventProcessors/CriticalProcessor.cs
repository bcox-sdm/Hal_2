using Common;
using Common.Events;
using Common.GatedEvents;
using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Model.MaterialManagment;
using Stateless;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Essentium3D.Hse.Enumerations;
using System.Diagnostics;

namespace Essentium3D.Hse240.Services.EventProcessors
{
    public class CriticalProcessor : DeviceBase, IEventProcessor, IDescribe
    {

        private readonly IStateMachineIsolated _stateMachine;
        private readonly IObserver<StatusUpdate> _observableStatus;
        private readonly IHse240 _controller;
        private readonly TokenHandler _cancellationTokenSource;
        private readonly IPrintService _PrinteService;
        private readonly IMaintenanceService _maintenanceService;
        private readonly IRepository<PrinterModel> _repository;
        private readonly IRepository<LastExecutedStatus> _repositoryLastStatus;
        public CriticalProcessor(
               IStateMachineIsolated stateMachine,
               ObserversList observersList,
               IHse240 controller,
               TokenHandler cancellationTokenSource,
               IPrintService printeService,
               IMaintenanceService maintenanceService,
               IRepository<PrinterModel> repository,
               IRepository<LastExecutedStatus> repositoryLastStatus)
        {
            _stateMachine = stateMachine;
            _observableStatus = observersList.GetObserver<StatusUpdate>();
            _controller = controller;
            _cancellationTokenSource = cancellationTokenSource;
            _PrinteService = printeService;
            _maintenanceService = maintenanceService;
            _repository = repository;
            _repositoryLastStatus = repositoryLastStatus;
        }

        public string Describe(string Preface = "")
        {
            return $"{Preface}_CriticalProcessor";
        }


        private List<uint> GoToPauseOnPrinting { get; set; } = new List<uint>() {
                                                            (uint) HseEvents.HOZZLE_SAFETY_BOARD ,
                                                            (uint) HseEvents.VACUUM_BED_PRESSURE ,
                                                            (uint) HseEvents.SOFTWARE_ERROR ,
                                                            (uint) HseEvents.USER_PROGRAM_ERROR ,
                                                            (uint) HseEvents.EXTRUDER_CURRENT_SATURATION ,
                                                            (uint) HseEvents.EXTRUDER_JAM_DETECTION ,
                                                            (uint) HseEvents.AMPLIFIER_OVERHEAT ,
                                                            (uint) HseEvents.AXES_CALIBRATION_ERROR ,
                                                            (uint) HseEvents.FILAMENT_RUNOUT ,
                                                            (uint) HseEvents.FILAMENT_LOAD_TIMEOUT ,
                                                            (uint) HseEvents.FILAMENT_UNLOAD_TIMEOUT ,
                                                            (uint) HseEvents.THERMAL_RUNAWAY ,
                                                            (uint) HseEvents.SMARTFEEDER_TORQUE_ERROR ,

        };

        private List<uint> AxisErrors { get; set; } = new List<uint>() {
                                                            (uint) HseEvents.AXES_CRITICAL_ERRORS ,
                                                            (uint) HseEvents.AXES_NON_CRITICAL_ERROR ,
                                                            (uint) HseEvents.SYNC_AXES_ERROR ,
                                                            (uint) HseEvents.HOME_ERROR ,
                                                            (uint) HseEvents.AXES_CALIBRATION_ERROR
        };


        private List<uint> HadIsHowBehavior { get; set; } = new List<uint>() {
                                                            (uint) HseEvents.FILAMENT_RUNOUT
        };

        public async Task ProcessEvent(HseEventArgs args)
        {
            // RULE: convert critical errors to informational during initialization: Connection -> Enabling -> Commutating -> Homing
            if (_stateMachine.State < MainState.HOMING && AxisErrors.Contains(args.ErrorCode))
            {
                args.Severity = ErrorSeverity.Information;
                CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, args,
                                               new TaskEvent<BaseArgs>(this, CommonEvents.ResetEventLatch)));
                return;
            }

            GoToRecoveryState(args);
        }

        private void GoToRecoveryState(HseEventArgs args)
        {
            if (!_stateMachine.CanFire(MainTrigger.GO_TO_RECOVERY))
            {
                CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, args));
                return;
            }


            int prevState = (int)_stateMachine.State;

            // Create snapshot an measure execution time
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            var snapshot = _controller.GetSnapshot();
            stopwatch.Stop();
            TimeSpan ts = stopwatch.Elapsed;
            var elapsedTimeInMilliseconds = (int)ts.TotalMilliseconds;

            snapshot.AddRange(new List<CommonNet6.Models.Monitoring.ReportItem>(){
                new CommonNet6.Models.Monitoring.ReportItem()
                    {
                        Name = "CriticalEventCode",
                        Value = (int)args.ErrorCode
                    },
                new CommonNet6.Models.Monitoring.ReportItem()
                    {
                        Name = "CriticalEventModel",
                        Value = (int)args.Model
                    },
                new CommonNet6.Models.Monitoring.ReportItem()
                    {
                        Name = "LastState",
                        Value = prevState
                    },
                new CommonNet6.Models.Monitoring.ReportItem()
                    {
                        Name = "ReportExecutionTime",
                        Value = elapsedTimeInMilliseconds
                    },
            });

            _controller.AbortAll();
            _controller.DisableAll();
            _controller.TopoEnable = TopoState.Disabled;
            _controller.StopDataLogging();
            _cancellationTokenSource.GetValidToken().Cancel();

            int CanisterIndex = 0;
            for (CanisterIndex = 0; CanisterIndex < 4; CanisterIndex++)
            {
                _controller.CanisterStop(CanisterIndex);
            }


            _stateMachine.Fire(MainTrigger.GO_TO_RECOVERY);
            if (CommonEvents.PrinterState != null)
            {
                System.Diagnostics.Debug.WriteLine($"New State: {_stateMachine.State}");
                CommonEvents.Processor.DoTask(new TaskEvent<PrinterStateArgs>(this, CommonEvents.PrinterState, new PrinterStateArgs(_stateMachine.State)));
            }
            _observableStatus.OnNext(new StatusUpdate
            {
                PreviousState = prevState,
                NewState = (int)_stateMachine.State,
                EventDate = DateTime.UtcNow,
            });

            var dbUpdate = new LastExecutedStatus()
            {
                LastStatus = (int)_stateMachine.State,
                ExceutionTime = DateTime.UtcNow,
                PreviousStatus = prevState
            };

            _repositoryLastStatus.DeleteAll();
            _repositoryLastStatus.Add(dbUpdate);

            CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, args));


            //TODO: Report snapshot to DataBase for showing information
            _controller.LogSnapshot(snapshot);
        }
    }
}
