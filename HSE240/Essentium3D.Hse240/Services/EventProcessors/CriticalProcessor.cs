using Common;
using Common.Events;
using Common.GatedEvents;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Model.MaterialManagment;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Essentium3D.Hse.Enumerations;
using CommonNet6.Models.Monitoring;
using Essentium3D.Hse240.Models;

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


            // TODO: Encapsulate Create Snapshot

            var snapshotMsg = new HseEventArgs()
            {
                ErrorCode = (int)HseEvents.SOFTWARE_ERROR,
                Model = ModelNames.SafetyMonitor,
                Severity = ErrorSeverity.Information
            };
            var snapshot = new List<ReportItem>();
            try
            {
                // Create snapshot an measure execution time
                snapshot = _controller.GetSnapshot();
            }
            catch (Exception ex)
            {
                snapshotMsg.Message = $"Error Getting Snapshot from Controller, \n{ex.Message}";
                CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, snapshotMsg));
            }

            _controller.AbortAll();
            _controller.DisableAll();
            _controller.TopoEnable = TopoState.Disabled;
            _controller.StopDataLogging();
            _cancellationTokenSource.GetValidToken().Cancel();

            #region Peripherals Snapshot
            var snapshotItems = new List<ReportItem>();
            // TODO: MISSING TO IMPLEMENT GetCNCStopReason
            //allErrorItems.Add(new ReportItem()
            //{
            //    Name = "CNCA_StopReason",
            //    Value = (int)GetCNCStopReason(CNCModule.CNCA)
            //});

            #region IOBoard
            snapshotItems.Add(new ReportItem()
            {
                Name = "SafetyBoard",
                Value = (int)_controller.SafetyStatus,
            });

            var tempsStatus = _controller.IOBoardHeaterStatus;

            snapshotItems.Add(new ReportItem()
            {
                Name = "BedTemp",
                Value = (int)tempsStatus.BedInTemperature
            });
            snapshotItems.Add(new ReportItem()
            {
                Name = "Chamber1",
                Value = (int)tempsStatus.BedOutTemperature
            });
            snapshotItems.Add(new ReportItem()
            {
                Name = "Chamber2",
                Value = (int)tempsStatus.IR1Temperature
            });
            snapshotItems.Add(new ReportItem()
            {
                Name = "Chamber3",
                Value = (int)tempsStatus.IR2Temperature
            });
            #endregion
           
            if (_controller is Hse240.Models.Hse240)
            {
                var hse240 = _controller as Hse240.Models.Hse240;
                var SmartFeeder = hse240.SmartFeeder;

                snapshotItems.Add(new ReportItem()
                {
                    Name = "Canister_T0_A_State",
                    Value = (int)SmartFeeder.GetState(0)
                });


                snapshotItems.Add(new ReportItem()
                {
                    Name = "Canister_T0_B_State",
                    Value = (int)SmartFeeder.GetState(1)
                });


                snapshotItems.Add(new ReportItem()
                {
                    Name = "Canister_T1_A_State",
                    Value = (int)SmartFeeder.GetState(2)
                });


                snapshotItems.Add(new ReportItem()
                {
                    Name = "Canister_T1_B_State",
                    Value = (int)SmartFeeder.GetState(3)
                });


                snapshotItems.Add(new ReportItem()
                {
                    Name = "Headswitch_T0",
                    Value = SmartFeeder.GetHeadSwitch(0) ? 1 : 0
                });


                snapshotItems.Add(new ReportItem()
                {
                    Name = "Headswitch_T1",
                    Value = SmartFeeder.GetHeadSwitch(2) ? 1 : 0
                });

                snapshotItems.Add(new ReportItem()
                {
                    Name = "Canister_PreloadSwitch_T0_A",
                    Value = SmartFeeder.GetPreloadSensor(0) ? 1 : 0
                });


                snapshotItems.Add(new ReportItem()
                {
                    Name = "Canister_PreloadSwitch_T0_B",
                    Value = SmartFeeder.GetPreloadSensor(1) ? 1 : 0
                });


                snapshotItems.Add(new ReportItem()
                {
                    Name = "Canister_PreloadSwitch_T1_A",
                    Value = SmartFeeder.GetPreloadSensor(2) ? 1 : 0
                });


                snapshotItems.Add(new ReportItem()
                {
                    Name = "Canister_PreloadSwitch_T1_B",
                    Value = SmartFeeder.GetPreloadSensor(3) ? 1 : 0
                });

                snapshotItems.Add(new ReportItem()
                {
                    Name = "VacuumBed_Enable",
                    Value = hse240.VacuumBedDevice.Enable ? 1 : 0
                });

                snapshotItems.Add(new ReportItem()
                {
                    Name = "Vacuum_DutyCycle",
                    Value = (int)Math.Round(hse240.VacuumBedDevice.DutyCycle, 0)
                });
            }
            
            snapshot.AddRange(snapshotItems);

            // Add peripherals ReportItems
            snapshot.AddRange(new List<ReportItem>(){
                new ReportItem()
                    {
                        Name = "CriticalEventCode",
                        Value = (int)args.ErrorCode
                    },
                new ReportItem()
                    {
                        Name = "CriticalEventModel",
                        Value = (int)args.Model
                    },
                new ReportItem()
                    {
                        Name = "LastState",
                        Value = prevState
                    },
            });

            #endregion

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

            // TODO: Report snapshot to DataBase for showing information
            // TODO: Encapsulate Log Snapshot
            try
            {
                if (snapshot.Count > 0)
                {
                    _controller.LogSnapshot(snapshot);
                    snapshotMsg.Message = $"Snapshot Created succesfully";
                    snapshotMsg.ErrorCode = (int)HseEvents.NO_EVENT;
                    CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, snapshotMsg));
                }
                else
                {
                    snapshotMsg.Message = $"No Items on Snapshot";
                    CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, snapshotMsg));
                }
            }
            catch (Exception ex)
            {
                snapshotMsg.Message = $"Error Logging Snapshot\n {ex.Message}";
                CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, snapshotMsg));
            }
        }
    }
}
