using Common;
using Common.GatedEvents;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Microsoft.Extensions.DependencyInjection;
using Stateless;
using System;

using System.Collections.Generic;
using Essentium3D.Hse.Models;
using Common.Events;
using System.Linq;
using Essentium3D.Internal.Domain.Error;
using System.Threading.Tasks;
using Essentium3D.Internal.Domain.Interfaces.Service;
using CommonNet6.Models.Monitoring;
using Essentium3D.Hse.Enumerations;

namespace Essentium3D.Hse240.Services.EventProcessors
{
    public class AllEventsProcessor : DeviceBase, IDescribe
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IStateMachineIsolated _stateMachine;
        private readonly IObserver<StatusUpdate> _observableStatus;
        private readonly IHse240 _controller;
        private HseEventArgs _latchCriticalError;
        private readonly TokenHandler _cancellationTokenSource;
        public AllEventsProcessor(
               IServiceProvider serviceProvider,
               IStateMachineIsolated stateMachine,
               ObserversList observersList,
               IHse240 controller,
               TokenHandler cancellationTokenSource
              )
        {
            if (CommonEvents.HseEvent != null)                         // Will be null for unit tests
                GatedEventBase.Subscribe(CommonEvents.HseEvent, Process);
            if (CommonEvents.ResetEventLatch != null)
                GatedEventBase.Subscribe(CommonEvents.ResetEventLatch, ClearLatchedErrors);
            _stateMachine = stateMachine;
            _serviceProvider = serviceProvider;
            _observableStatus = observersList.GetObserver<StatusUpdate>();
            _controller = controller;
            _cancellationTokenSource = cancellationTokenSource;
        }


        private List<uint> DirectToRecovery { get; set; } = new List<uint>() {
                                                                               (uint) HseEvents.USER_ABORT
                                                                             };

        // TODO: Combine with GoToRecovery from CriticalProcessor
        private void GoToRecoveryState(HseEventArgs args)
        {
            if (!_stateMachine.CanFire(MainTrigger.GO_TO_RECOVERY))
                return;


            int prevState = (int)_stateMachine.State;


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

            // Add peripherals ReportItems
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
            //create scope to update the DB with the new state
            using (IServiceScope scope = _serviceProvider.CreateScope())
            {
                IRepository<LastExecutedStatus> scopedRepository =
                    scope.ServiceProvider.GetRequiredService<IRepository<LastExecutedStatus>>();

                scopedRepository.DeleteAll();
                scopedRepository.Add(dbUpdate);
            }
            CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, args));

            //TODO: Report snapshot to DataBase for showing information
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

        public void ClearLatchedErrors(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            _latchCriticalError = null;
        }

        private List<ModelNames> AxesModels = new List<ModelNames>() { ModelNames.AxisX, ModelNames.AxisY, ModelNames.AxisZ, ModelNames.Extruder, ModelNames.Heater0, ModelNames.Heater1 };

        public void Process(IDescribe sender, GatedEventBase ThisEvent, HseEventArgs args)
        {
            #region Check direct to critical
            if ((args.Severity == ErrorSeverity.Critical) && (args.Model == ModelNames.Controller0) && (args.ErrorCode == (uint)HseEvents.USER_ABORT))
            {
                GoToRecoveryState(args); 
                var aux = args.Clone();
                aux.Severity = ErrorSeverity.Information;
                aux.Message = "Critical event received, going to recovery state";
                CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, aux));
                return;
            }
            #endregion

            #region Triage Event
            // Triage Rules, Use this section mainly to ignore events based on states and statuses, change priority and change the report to triaged
            // for taking action go to the process method of Critical and Non Critical
            lock (this)
            {
                // INFORMATION RULES
                if(args.Severity == ErrorSeverity.Information)
                {
                    // RULE: Ignore Axis critical errors converted to informational during initialization
                    if (AxesModels.Contains(args.Model) && AxisErrorCodes.CRITICAL_ERROR.HasFlag((AxisErrorCodes)args.ErrorCode) && _stateMachine.State <= MainState.ENABLING)
                        return;
                }

                // RESOLVED RULES:
                if (args.Severity == ErrorSeverity.ResolveError)    // Resolve error
                {
                    // RULE: If resolved and Hozzle relay during initialization ignore
                    if ((args.Model == ModelNames.ToolHead0 || args.Model== ModelNames.ToolHead1 ) && args.ErrorCode == (uint)HseEvents.HOZZLE_SAFETY_BOARD && _stateMachine.State < MainState.HOMING)
                    {
                        return;
                    }

                    // RULE: If Resolve level send directly to Triaged
                    CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, args));
                    return;
                }

                // RULE: convert critical errors to informational during initialization: Connection -> Enabling -> Commutating -> Homing
                if (args.Severity == ErrorSeverity.Critical)
                {
                    if (_stateMachine.State < MainState.HOMING)
                    {
                        //TODO: CreateSnapshot
                        args.Severity = ErrorSeverity.Information;
                        CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, args,
                                                       new TaskEvent<BaseArgs>(this, CommonEvents.ResetEventLatch)));
                        return;
                    }

                    // RULE: Latch critical errors to  avoid multiple change of screen, modify args and post or ignore event
                    if (_latchCriticalError != null)
                    {
                        return;                                     // swallow errors if already latched
                    }

                    _latchCriticalError = args;

                }

                // RULE: Ignore Hozzle safety if state during initialization
                if ((args.Model == ModelNames.ToolHead0 || args.Model == ModelNames.ToolHead1) && args.ErrorCode == (uint)HseEvents.HOZZLE_SAFETY_BOARD && _stateMachine.State < MainState.HOMING)
                {
                    return;
                }


            }

            #endregion

            #region Process Event
            // Process event automatically based on severity type
            string processorName = "Essentium3D.Hse240.Services.EventProcessors." + args.Severity.ToString() + "Processor";
            Type processorType = Type.GetType(processorName);

            if (processorType != null)
            {
                Task.Run(async () =>
                {
                    using (IServiceScope scope = _serviceProvider.CreateScope())
                    {
                        List<object> objectArgs = new List<object>();
                        var contructorInfo = processorType.GetConstructors().FirstOrDefault();
                        var parameters = contructorInfo.GetParameters();

                        foreach (var param in parameters)
                        {
                            objectArgs.Add(scope.ServiceProvider.GetRequiredService(param.ParameterType));
                        }

                        IEventProcessor objProcessor = (IEventProcessor)Activator.CreateInstance(processorType, objectArgs.ToArray());
                        await objProcessor.ProcessEvent(args);
                    }
                });
            }

            #endregion 
        }

        public string Describe(string Preface = "")
        {
            return $"{Preface}_CriticalEventProcessor_Triage";
        }
    }
}
