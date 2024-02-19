using Common;
using Common.Events;
using Common.GatedEvents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Stateless;
using System.Threading;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Hse.Models;
using Essentium3D.Storage.Model.MaterialManagment;
using Microsoft.EntityFrameworkCore;
using Essentium3D.SmartFeeder.Enums;

namespace Essentium3D.Hse240.Services.EventProcessors
{
    internal class NonCriticalProcessor : DeviceBase, IEventProcessor, IDescribe
    {


        private readonly IStateMachineIsolated _stateMachine;
        private readonly IObserver<StatusUpdate> _observableStatus;
        private readonly IHse240 _controller;
        private readonly TokenHandler _cancellationTokenSource;
        private readonly IPrintService _PrinteService;
        private readonly IMaintenanceService _maintenanceService;
        private readonly IRepository<PrinterModel> _repository;
        private readonly IRepository<LastExecutedStatus> _repositoryLastStatus;

        public NonCriticalProcessor(

               IStateMachineIsolated stateMachine,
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


        public string Describe(string Preface = "")
        {
            return $"{Preface}_NonCriticalProcessor";
        }

        private List<uint> ExcludeGoToPauseOnPrinting { get; set; } = new List<uint>() {
                                                            (uint) HseEvents.FILAMENT_RUNOUT
        };

        private List<ModelNames> CanisterModels = new List<ModelNames>() { ModelNames.Canister0, ModelNames.Canister1, ModelNames.Canister2, ModelNames.Canister3 };

        public async Task ProcessEvent(HseEventArgs args)
        {
            // Rule: Pase on all non critical errors except Runout
            // Here we wont use PrinterStates.TakeLikePrinting because on prepare printer to print we cant pause the process CNC because is not loaded yet
            var isRunOut = CanisterModels.Contains(args.Model) && (args.ErrorCode == (uint)SmartFeederErrorCodes.FILAMENT_RUNOUT);
            if (_stateMachine.State == MainState.PRINTING && !isRunOut)
            {
                await _PrinteService.Pause();
                args.Severity = ErrorSeverity.Information;
                CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, args));
                return;
            }

            //Rule: On filament runout execute RunOutRoutine
            if (isRunOut)
            {

                args.Severity = ErrorSeverity.Information;
                CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, args));

                if (_stateMachine.State == MainState.PRINTING)
                {
                    try
                    {
                        CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, CommonEvents.ResetEventLatch));
                        await FilamentRunOutLogic(args);
                    }
                    catch (Exception ex)
                    {
                    }
                }
                return;
            }

            CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, args));
        }

        private async Task FilamentRunOutLogic(HseEventArgs args)
        {
            try
            {
                await _PrinteService.Pause();

                int prevState = (int)_stateMachine.State;
                _stateMachine.Fire(MainTrigger.RECOVER_RUNOUT);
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
                IFilamentFeeder autoFilamentSwap = (_controller as IFilamentFeeder);


                CancellationTokenSource tokenSource = _cancellationTokenSource.TokenSource;
                await _maintenanceService.UnloadRoutine(canisterObj.NameIdentification, tokenSource.Token);

                prevState = (int)_stateMachine.State;
                _stateMachine.Fire(MainTrigger.CANTRECOVER_RUNOUT);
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
                await Task.Delay(1000);

                //IF Other Canister is loaded and have same Material 
                var status = autoFilamentSwap.GetCanisterState(otherCanisterId);
                var statusActualCanister = autoFilamentSwap.GetCanisterState(canisterId);
                if (status == SmartFeeder.Enums.CanisterState.Preloaded && otherCanisterObj.Material == canisterObj.Material && statusActualCanister == SmartFeeder.Enums.CanisterState.Empty)
                {
                    _stateMachine.Fire(MainTrigger.RECOVER_RUNOUT);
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

                    await _maintenanceService.LoadRoutine(otherCanisterObj.NameIdentification, tokenSource.Token);

                    prevState = (int)_stateMachine.State;
                    _stateMachine.Fire(MainTrigger.CANTRECOVER_RUNOUT);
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

                    status = autoFilamentSwap.GetCanisterState(otherCanisterId);
                    if (status == SmartFeeder.Enums.CanisterState.AutoMode)
                    {
                        await _PrinteService.ResumePrinting();
                        return;
                    }

                }

            }
            catch (Exception ex)
            {
                Logger.WriteError($"Exception on Runout Routine: \n{ex.Message}");
            }


        }
    }
}
