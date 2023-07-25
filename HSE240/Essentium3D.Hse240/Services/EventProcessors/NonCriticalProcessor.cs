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
using Essentium3D.Storage.Model.MaterialManagment;
using Microsoft.EntityFrameworkCore;

namespace Essentium3D.Hse240.Services.EventProcessors
{
    internal class NonCriticalProcessor : IEventProcessor, IDescribe
    {


        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly IObserver<StatusUpdate> _observableStatus;
        private readonly IHse240 _controller;
        private readonly TokenHandler _cancellationTokenSource;
        private readonly IPrintService _PrinteService;
        private readonly IMaintenanceService _maintenanceService;
        private readonly IRepository<PrinterModel> _repository;
        private readonly IRepository<LastExecutedStatus> _repositoryLastStatus;

        public NonCriticalProcessor(

               StateMachine<MainState, MainTrigger> stateMachine,
               ObserversList observersList,
               IHse240 controller,
               TokenHandler cancellationTokenSource,
               IPrintService PrinteService,
                 IMaintenanceService maintenanceService,
               IRepository<PrinterModel> repository,
               IRepository<LastExecutedStatus> repositoryLastStatus
                         )
        {
            _stateMachine = stateMachine;
            _observableStatus = observersList.GetObserver<StatusUpdate>();
            _controller = controller;
            _cancellationTokenSource = cancellationTokenSource;
            _PrinteService = PrinteService;
            _maintenanceService = maintenanceService;
            _repository = repository;
            _repositoryLastStatus = repositoryLastStatus;
        }


        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "")
        {
            return $"{Preface}_NonCriticalProcessor";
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
                                                            (uint) HseEvents.AXES_NON_CRITICAL_ERROR,
                                                            (uint) HseEvents.FILAMENT_LOAD_TIMEOUT ,
                                                            (uint) HseEvents.FILAMENT_UNLOAD_TIMEOUT ,
                                                            (uint) HseEvents.THERMAL_RUNAWAY ,
                                                            (uint) HseEvents.SMARTFEEDER_TORQUE_ERROR ,

        };

        public async Task ProcessEvent(HseEventArgs args)
        {
            if (_stateMachine.State == MainState.PRINTING && GoToPauseOnPrinting.Contains(args.ErrorCode))
            {
                await _PrinteService.Pause();
                args.Severity = ErrorSeverity.Information;
                CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));
                return;
            }

            //RunOutToutine
            if (args.ErrorCode == (uint)HseEvents.FILAMENT_RUNOUT)
            {

                args.Severity = ErrorSeverity.Information;
                CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));

                if (_stateMachine.State == MainState.PRINTING)
                {
                    try
                    {
                        CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.ResetEventLatch));
                        await FilamentRunOutLogic(args);
                    }
                    catch (Exception ex)
                    {
                    }
                }
                return;
            }

            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));
        }

        private async Task FilamentRunOutLogic(HseEventArgs args)
        {
            try
            {

                await _PrinteService.Pause();

                int canister;
                switch (args.Model)
                {
                    case ModelNames.Canister0:
                        canister = 0;
                        break;
                    case ModelNames.Canister1:
                        canister = 1;
                        break;
                    case ModelNames.Canister2:
                        canister = 2;
                        break;
                    case ModelNames.Canister3:
                        canister = 3;
                        break;
                    default:
                        throw new Exception($"Unrecognized canister number: {args.Model}");
                }
                int toolHead = canister / 2;
                int canisterId = canister - (toolHead * 2);
                int otherCanisterId = (canisterId == 0 ? 1 : 0) + (toolHead * 2);
                int otherCanisterIdWithOutToolHead = (canisterId == 0 ? 1 : 0);

                var printer = _repository.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
                var toolHeadOBj = printer.ToolHeads.Where(th => th.Index == toolHead).FirstOrDefault();
                var canisterObj = toolHeadOBj.Canisters.Where(cn => cn.Index == canisterId).FirstOrDefault();
                var otherCanisterObj = toolHeadOBj.Canisters.Where(cn => cn.Index == otherCanisterIdWithOutToolHead).FirstOrDefault();
                IAutoFilamentSwap autoFilamentSwap = (_controller as IAutoFilamentSwap);


                CancellationTokenSource tokenSource = new CancellationTokenSource();
                await _maintenanceService.UnloadRoutine(canisterObj.NameIdentification, tokenSource.Token);
                int prevState = (int)_stateMachine.State;
               
                //IF Other Canister is loaded and have same Material 
                var status = autoFilamentSwap.GetCanisterState(otherCanisterId);
                if (status == SmartFeeder.Enums.CanisterState.Preloaded && otherCanisterObj.Material == canisterObj.Material)
                {
                    _stateMachine.Fire(MainTrigger.RECOVER_RUNOUT);
                    _observableStatus.OnNext(new StatusUpdate
                    {
                        PreviousState = prevState,
                        NewState = (int)_stateMachine.State,
                        EventDate = DateTime.UtcNow,
                    });

                    await _maintenanceService.LoadRoutine(otherCanisterObj.NameIdentification, tokenSource.Token);

                    prevState = (int)_stateMachine.State;
                    _stateMachine.Fire(MainTrigger.CANTRECOVER_RUNOUT);
                    _observableStatus.OnNext(new StatusUpdate
                    {
                        PreviousState = prevState,
                        NewState = (int)_stateMachine.State,
                        EventDate = DateTime.UtcNow,
                    });

                    status = autoFilamentSwap.GetCanisterState(otherCanisterId);
                    if (status == SmartFeeder.Enums.CanisterState.Loaded || status == SmartFeeder.Enums.CanisterState.AutoMode)
                    {
                        await _PrinteService.ResumePrinting();
                        return;
                    }

                }

               

                


            }
            catch (Exception ex)
            { }


        }
    }
}
