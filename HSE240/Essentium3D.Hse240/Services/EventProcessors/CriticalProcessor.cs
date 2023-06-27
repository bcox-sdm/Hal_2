using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using CommonApp;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Microsoft.Extensions.DependencyInjection;
using Stateless;
using System.Threading;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Hse.Models;
using Essentium3D.IOBoard.IOBoardLib.Enums;

namespace Essentium3D.Hse240.Services.EventProcessors
{
    public class CriticalProcessor : IEventProcessor, IDescribe
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly IObserver<StatusUpdate> _observableStatus;
        private readonly IHse240 _controller;
        private readonly TokenHandler _cancellationTokenSource;
        private readonly IPrintService _PrinteService;

        public CriticalProcessor(
               IServiceProvider serviceProvider,
               StateMachine<MainState, MainTrigger> stateMachine,
               ObserversList observersList,
               IHse240 controller,
               TokenHandler cancellationTokenSource,
               IPrintService PrinteService
                         )
        {
            _stateMachine = stateMachine;
            _serviceProvider = serviceProvider;
            _observableStatus = observersList.GetObserver<StatusUpdate>();
            _controller = controller;
            _cancellationTokenSource = cancellationTokenSource;
            _PrinteService = PrinteService;
        }


        public log4net.ILog log { get { return CommonEvents.log; } }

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



            //if (_stateMachine.State == MainState.PRINTING && GoToPauseOnPrinting.Contains(args.ErrorCode))
            //{

            //       await _PrinteService.Pause();
            //        args.Severity = ErrorSeverity.Information;
            //        CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));
            //        return;
            //}

            if (_stateMachine.State < MainState.HOMING && AxisErrors.Contains(args.ErrorCode))
            {
                args.Severity = ErrorSeverity.Information;
                CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));
                return;
            }

            if(args.Model == "SafetyStatus")
            {
                var safetyStatus = (eSafetyStatus)args.ErrorCode;
                var maintenanceAllowedErrors = new List<eSafetyStatus>() { eSafetyStatus.OpenLid, eSafetyStatus.OpenFrontDoor};
                var maintenanceAllowed = maintenanceAllowedErrors.Contains(safetyStatus);
                if (_stateMachine.State == MainState.MAINTENANCE && maintenanceAllowed)
                {
                    args.Severity = ErrorSeverity.Information;
                    CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));
                    return;
                }

            }

            //RunOutToutine
            if (_stateMachine.State == MainState.PRINTING && args.ErrorCode == (uint)HseEvents.FILAMENT_RUNOUT)
            {
                await _PrinteService.Pause();
                int canister = int.Parse(args.Model.Replace("CANISTER_", string.Empty));




                args.Severity = ErrorSeverity.Information;
                CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));
                return;
            }


            GoToRecoveryState(args);
        }


        private void GoToRecoveryState(HseEventArgs args)
        {
            if (!_stateMachine.CanFire(MainTrigger.GO_TO_RECOVERY))
            {
                CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));
                return;
            }

            _controller.AbortAll();
            _controller.DisableAll();
            _cancellationTokenSource.GetValidToken().Cancel();

            int CanisterIndex = 0;
            for (CanisterIndex = 0; CanisterIndex < 4; CanisterIndex++)
            {
                _controller.CanisterStop(CanisterIndex);
            }

            int prevState = (int)_stateMachine.State;

            _stateMachine.Fire(MainTrigger.GO_TO_RECOVERY);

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
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));
        }
    }
}
