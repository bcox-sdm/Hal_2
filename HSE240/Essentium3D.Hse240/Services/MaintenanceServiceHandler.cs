using Common.GatedEvents;
using Common.Events;
using EnumsNET;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Error;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Internal.Domain.Model.Config;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Newtonsoft.Json;
using Stateless;
using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Hse.Interfaces.Peripherals;
using DB = Essentium3D.Storage.Model.MaterialManagment;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using StorageU = Essentium3D.Storage.Model.MaterialManagment;
using Essentium3D.Support.Enumerations;
using Essentium3D.Storage.Model.MaterialManagment;
using Essentium3D.Internal.Domain.Error;
using Acore = Essentium3D.Agito.Core;
using Essentium3D.Hse.Interfaces.Features;
using Essentium3D.Support.Extensions;

namespace Essentium3D.Hse240.Services
{
    public class MaintenanceServiceHandler : ServiceValidator, IMaintenanceService, IDescribe
    {

        private readonly IStateMachineIsolated _stateMachine;
        private readonly IRepository<LastExecutedStatus> _repository;
        private readonly IRepository<DB.PrinterModel> _repositoryPrinterModel;
        private readonly IRepository<MaintenanceModeTable> _table;
        private readonly IHseBase _hseBase ;
        private readonly IObserver<StatusUpdate> _observer;
        private readonly IObserver<SwapToolHeadStatus> _observerSwapToolHeadStatus;
        private readonly IWorkflowFlags _workflowFlags;
        private readonly OverrideFlows _overrideFlows;
        private readonly IMaterialManagmentService _materialManagmentService;
        private readonly TokenHandler _cancellationTokenSource;
        private readonly IMaterialConfigurationService _materialConfigurationService;

        public MaintenanceServiceHandler(IHseBase hseBase, IStateMachineIsolated stateMachine, IRepository<LastExecutedStatus> repository
                                                    , IRepository<MaintenanceModeTable> maintenanceTable
                                                    , ObserversList observer
                                                    , IWorkflowFlags workflowFlags
                                                    , OverrideFlows overrideFlows
                                                    , IRepository<DB.PrinterModel> repositoryPrinterModel
                                                    , IMaterialManagmentService materialManagmentService
                                                    , TokenHandler cancellationTokenSource
                                                    , IMaterialConfigurationService materialConfigurationService)
        : base(stateMachine, repository, observer)
        {
            _stateMachine = stateMachine;
            _table = maintenanceTable;
            _repository = repository;
            _hseBase = hseBase;
            _observer = observer.GetObserver<StatusUpdate>();
            _observerSwapToolHeadStatus = observer.GetObserver<SwapToolHeadStatus>();
            _workflowFlags = workflowFlags;
            _overrideFlows = overrideFlows;
            _repositoryPrinterModel = repositoryPrinterModel;
            _materialManagmentService = materialManagmentService;
            _cancellationTokenSource = cancellationTokenSource;
            _materialConfigurationService = materialConfigurationService;
        }

        /// <summary>
        /// Service Handler for Enter Maintenance State
        /// </summary>
        /// <param name="mode"></param>
        /// <returns></returns>
        /// <exception cref="EssentiumHSE240Exception"></exception>
        public async Task Enter(MaintenanceModes mode, CancellationToken canToken)
        {

            if (GetCurrentState() == MainState.MAINTENANCE)
            {
                return;
            }

            if (!CanTriggerState(MainTrigger.GO_TO_MAINTENANCE))
                throw new EssentiumHSE240Exception(70001);

            var hse = (_hseBase as IHse240);



            if (hse.IsPaused && mode == MaintenanceModes.WipeStation)
                throw new EssentiumHSE240Exception(70001);


            canToken.ThrowIfCancellationRequested();
            TriggerState(MainTrigger.GO_TO_MAINTENANCE);
            try
            {
                if (hse.IsHVEnabled && hse.IsCommutated && hse.IsHomed)
                {
                    var values = await _table.Single(d => d.MaintenanceModeId == (int)mode);
                    double x = values.PosX;
                    double y = values.PosY;
                    double z = values.PosZ;

                    hse.MoveToPoint(x, y, z, safeZFirst: true);



                    Task task = Task.Run(() =>
                    {
                        while (hse.IsMoving)
                        {

                            Task.Delay(500);
                            if (hse.IsAborted || canToken.IsCancellationRequested)
                            {
                                return;
                            }

                        }
                    }, canToken);
                    if (!task.Wait(ServiceTimeouts.MaintenanceParkTimeout))
                    {
                        hse.AbortAll();
                        throw new EssentiumHSE240Exception(70003);
                    }

                }
                HseBase.DisableEvents = HseBase.DisableEvents.CombineFlags(HseEvents.AXES_CRITICAL_ERRORS);
                HseBase.DisableEvents = HseBase.DisableEvents.CombineFlags(HseEvents.SAFETY_SYSTEM);
                (_hseBase as ISafetyDoor).OpenDoor();
            }
            catch (Exception)
            {
                throw new EssentiumHSE240Exception(99999);
            }

        }

        /// <summary>
        /// Service Handler for Exit Maintenance State
        /// </summary>
        /// <returns></returns>
        /// <exception cref="EssentiumHSE240Exception"></exception>
        public async Task Exit(CancellationToken canToken)
        {
            if (!CanTriggerState(MainTrigger.EXIT_MAINTENANCE) || !CanTriggerState(MainTrigger.GO_TO_STANDBY))
                throw new EssentiumHSE240Exception(70001);
            var hse = _hseBase as IHse240;
            hse.ToolHeads.ForEach(th =>
            {
                if (th.HozzleSafetyStatus.GetState() == DigitalState.High)
                {
                    throw new EssentiumHSE240Exception(70019);
                }

            });

            try
            {
                (_hseBase as ISafetyDoor).CloseDoor();

                Task task = Task.Run(() =>
                {
                    //SD-1411-On Simulation IOBoard is returning 255
                    if ((int)(_hseBase as IHse240).SafetyStatus == 255)
                        return;
                    while ((_hseBase as IHse240).SafetyStatus != IOBoard.IOBoardLib.Enums.SafetyStatus.Normal)
                    {
                        Task.Delay(500);
                        if (canToken.IsCancellationRequested)
                        {
                            return;
                        }

                    }

                }, canToken);
                await task;

                if (_hseBase.EnableHighVoltage())
                {

                    if (hse.IsHVEnabled && hse.IsHomed && hse.IsCommutated)
                    {

                        _hseBase.ResetAxes(); //SD-2560 Axis need to clear error before exiting
                        if(_hseBase.GetAxesFault()) // Missing to add information about axes
                            throw new EssentiumHSE240Exception(70022);
                        if (hse.IsPaused)
                            TriggerState(MainTrigger.EXIT_MAINTENANCE);
                        else
                            TriggerState(MainTrigger.GO_TO_STANDBY);

                        HseBase.DisableEvents = HseBase.DisableEvents.RemoveFlags(HseEvents.AXES_CRITICAL_ERRORS);
                        HseBase.DisableEvents = HseBase.DisableEvents.RemoveFlags(HseEvents.SAFETY_SYSTEM);
                        return;
                    }

                    TriggerState(MainTrigger.ENABLE_HV); //TODO: Check if possible to bypass Pause state
                }
               
                //TODO: Service should return that is not possible to enable

                return;

            }
            catch (Exception ex)
            {
                throw new EssentiumHSE240Exception(99999);
            }
        }

        /// <summary>
        /// Service Handler for Cancel Maintenance State
        /// </summary>
        /// <returns></returns>
        /// <exception cref="EssentiumHSE240Exception"></exception>
        public void Cancel(CancellationTokenSource canToken)
        {
            if (GetCurrentState() != MainState.MAINTENANCE)
                throw new EssentiumHSE240Exception(70001);

            if (canToken != null)
            {
                canToken.Cancel();
            }
        }

        /// <summary>
        /// Service Handler for Open Door on Maintenance State
        /// </summary>
        /// <returns></returns>
        /// <exception cref="EssentiumHSE240Exception"></exception>
        public void OpenDoor()
        {
            if (GetCurrentState() != MainState.MAINTENANCE &&
                GetCurrentState() != MainState.ENABLING &&
                GetCurrentState() != MainState.RECOVERING)
                throw new EssentiumHSE240Exception(70001);
            (_hseBase as ISafetyDoor).OpenDoor();
        }
        /// <summary>
        /// Service Handler for CloseDoor on Maintenance State
        /// </summary>
        /// <returns></returns>
        /// <exception cref="EssentiumHSE240Exception"></exception>
        public void CloseDoor()
        {
            if (GetCurrentState() != MainState.MAINTENANCE &&
                GetCurrentState() != MainState.ENABLING &&
                GetCurrentState() != MainState.RECOVERING)
                throw new EssentiumHSE240Exception(70001);
            (_hseBase as ISafetyDoor).CloseDoor();
        }

        /// <summary>
        /// Service Handler to pass a file a get the metainformation extracted
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public void SelectFile(string fullName)
        {
            if (GetCurrentState() != MainState.STANDBY)
                throw new EssentiumHSE240Exception(70001);

            var filePath = Path.GetDirectoryName(fullName);

            _hseBase.FileDirectory = filePath;
            _hseBase.FileName = Path.GetFileName(fullName);
        }

        /// <summary>
        /// Helper function to extract metadata
        /// </summary>
        /// <param name="fullName"></param>
        /// <returns></returns>
        public SetupParameters ExtractMetaData(string fullName)
        {
            if (!File.Exists(fullName)) {
                return null; 
            }
            //TODO: define if move constants to database or settings
            var header = "START MACHINE SETUP";
            var footer = "END MACHINE SETUP";

            bool findHeader = false;
            bool findFooter = false;
            StringBuilder sb = new StringBuilder();
            using (FileStream fs = File.Open(fullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (BufferedStream bs = new BufferedStream(fs))
            using (StreamReader sr = new StreamReader(bs))
            {
                string s;
                while ((s = sr.ReadLine()) != null)
                {
                    if (s.Contains(header))
                    {
                        findHeader = true;
                        continue;
                    }
                    if (s.Contains(footer))
                    {
                        findFooter = true;
                        continue;
                    }

                    // Not found on header
                    if (s.StartsWith("G1") || s.StartsWith("G0"))
                        return null;

                    if (findHeader && findFooter)
                    {
                        // Check is not empty
                        if (sb.Length == 0)
                            return null;

                        try
                        {
                            var text = sb.ToString();
                            JsonSerializerSettings settings = new JsonSerializerSettings
                            {
                                MissingMemberHandling = MissingMemberHandling.Ignore
                            };
                            var result = JsonConvert.DeserializeObject<SetupParametersGCode>(text, settings );
                            SetupParameters convertedResult = new SetupParameters();
                            convertedResult.Chamber = result.Chamber;
                            convertedResult.Bed = new Internal.Domain.Model.BedSetup();
                            convertedResult.Bed.Parameters = result.Bed;
                            convertedResult.Heads = result.Heads;
                            return convertedResult;
                        }
                        catch (Exception)
                        {
                            return null;
                        }

                    }

                    if (findHeader)
                        sb.AppendLine(s.Substring(1));
                }
                return null;
            }
        }


        /// <summary>
        /// Returns true if calibration is aborted
        /// </summary>
        /// <returns></returns>
        public async Task<bool> CalibrateMachine(CancellationToken canToken)
        {
            //Check state
            if (GetCurrentState() != MainState.STANDBY)
                throw new EssentiumHSE240Exception(70001);



            var workflowFlags = (_hseBase as IWorkflowFlags);

            //Check conditions
            if (!workflowFlags.IsPreHeated)
                throw new EssentiumHSE240Exception(70007);
            if (!workflowFlags.IsMaterialOk)
                throw new EssentiumHSE240Exception(70008);
            if (!workflowFlags.IsNozzlesOk)
                throw new EssentiumHSE240Exception(70009);
            if (!workflowFlags.IsBedOk)
                throw new EssentiumHSE240Exception(70010);
            if (!workflowFlags.IsHomed)
                throw new EssentiumHSE240Exception(70011);
            if (_hseBase.IsPaused)
                throw new EssentiumHSE240Exception(70012);

            var hse = (_hseBase as IHse240);
            // Check Machine is not aborted
            if (hse.IsAborted)
                return true;

            // Check there are no axis errors
            if (_hseBase.GetAxesFault() || _hseBase.ToolHeads.Any(t => t.HozzleSafetyStatus.GetState().ToLogicalState()))
                throw new EssentiumHSE240Exception(70022);

            canToken.ThrowIfCancellationRequested();
            TriggerState(MainTrigger.CALIBRATE);

            if (_overrideFlows.EmulationFLows)
            {
                TriggerState(MainTrigger.GO_TO_STANDBY);
                hse.IsCalibrated = true;
                return false;
            }

            hse.TopoEnable = TopoState.Disabled;

            // Swap toolhead
            if (hse is IDexToolhead)
            {
                hse.SwapToolhead(0, SwapToolheadMode.PRINT_MODE);
                if (hse.IsAborted)
                {
                    TriggerState(MainTrigger.GO_TO_STANDBY);
                    throw new EssentiumHSE240Exception(60000);
                }

            }
            canToken.ThrowIfCancellationRequested();

            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();

            var toolHead0 = printer.ToolHeads.Where(D => D.Index == 0).FirstOrDefault();
            var toolHead1 = printer.ToolHeads.Where(D => D.Index == 1).FirstOrDefault();

            var material0 = toolHead0.Canisters.Where(D => !string.IsNullOrEmpty(D.MaterialId)).OrderBy(D => D.Index).FirstOrDefault();
            var material1 = toolHead1.Canisters.Where(D => !string.IsNullOrEmpty(D.MaterialId)).OrderBy(D => D.Index).FirstOrDefault();


            if (material0 is null || material1 is null)
            {
                string fullFilePath = Path.Combine(hse.FileDirectory, hse.FileName);
                var methadata = ExtractMetaData(fullFilePath);

                if (material0 is null && methadata is not  null && methadata.Heads.Count >= 1 )
                {
                    if (!string.IsNullOrEmpty(methadata.Heads[0].Material))
                    {
                        material0 = new Canister() { MaterialId = methadata.Heads[0].Material };
                    }
                }

                if (material1 is null && methadata is not null && methadata.Heads.Count >= 2)
                {
                    if (!string.IsNullOrEmpty(methadata.Heads[1].Material))
                    {
                        material1 = new Canister() { MaterialId = "PLA" };
                    }
                }

            }


            if (material0 is null)
            {
                material0 = new Canister() { MaterialId = "PLA" };
            }

            if (material1 is null)
            {
                material1 = new Canister() { MaterialId = "PLA" };
            }

            double standByTemp0 = await _materialConfigurationService.GetParameterAsync(toolHead0.NozzleId, material0.MaterialId, "StandbyTemp");
            double calibrationTemp = await _materialConfigurationService.GetParameterAsync(toolHead0.NozzleId, material0.MaterialId, "CalibrationTemp");
            double wipeTemp0 = await _materialConfigurationService.GetParameterAsync(toolHead0.NozzleId, material0.MaterialId, "WipeTemp");
            double wipeTemp1 = await _materialConfigurationService.GetParameterAsync(toolHead1.NozzleId, material1.MaterialId, "WipeTemp");

            canToken.ThrowIfCancellationRequested();

            // Park before wipe in case the Z axis is at or extremely close to 0 from a failed bed probe
            hse.Park();

            // Perform Wipe and check no error
            if (hse is IWipeStation)
            {

                if (!hse.Wipe(0, wipeTemp0, null))
                {
                    TriggerState(MainTrigger.GO_TO_STANDBY);
                    throw new EssentiumHSE240Exception(60001);
                }
            }

            canToken.ThrowIfCancellationRequested();
            // Swap toolhead
            if (hse is IDexToolhead)
            {
                hse.SwapToolhead(1, SwapToolheadMode.PRINT_MODE);
                if (hse.IsAborted)
                {
                    TriggerState(MainTrigger.GO_TO_STANDBY);
                    throw new EssentiumHSE240Exception(60000);
                }
            }

            canToken.ThrowIfCancellationRequested();
            // Perform Wipe and check no error
            if (hse is IWipeStation)
            {
                if (!hse.Wipe(1, wipeTemp1, null))
                {
                    TriggerState(MainTrigger.GO_TO_STANDBY);
                    throw new EssentiumHSE240Exception(60001);
                }
            }

            canToken.ThrowIfCancellationRequested();
            hse.BedHomeRoughTouch(calibrationTemp, null,canToken);
            // Check if routine aborted
            if (hse.IsAborted)
            {
                hse.Park();
                TriggerState(MainTrigger.GO_TO_STANDBY);
                throw new EssentiumHSE240Exception(60002);
            }

            canToken.ThrowIfCancellationRequested();
            if (hse is IToolheadCalibration)
            {
                var offsets = hse.OffsetsAutoCalibrationRoutine(calibrationTemp, standByTemp0,canToken);
                // Check if routine aborted
                if (hse.IsAborted)
                {
                    hse.Park();
                    TriggerState(MainTrigger.GO_TO_STANDBY);
                    throw new EssentiumHSE240Exception(60003);
                }
                if (double.IsNaN(offsets.Item1) || double.IsNaN(offsets.Item2) || double.IsNaN(offsets.Item3))
                {
                    TriggerState(MainTrigger.GO_TO_STANDBY);
                    throw new EssentiumHSE240Exception(60004);
                }
                if ((offsets.Item1==-1) && (offsets.Item2==-1) && (offsets.Item3==-1))
                {
                    TriggerState(MainTrigger.GO_TO_STANDBY);
                    throw new EssentiumHSE240Exception(60004);
                }
            }

            canToken.ThrowIfCancellationRequested();
            hse.BedMapping(0, calibrationTemp, standByTemp0,canToken);
            // Check if routine aborted
            if (hse.IsAborted)
            {
                hse.Park();
                TriggerState(MainTrigger.GO_TO_STANDBY);
                throw new EssentiumHSE240Exception(60005);
            }

            canToken.ThrowIfCancellationRequested();



            //if all good
            TriggerState(MainTrigger.GO_TO_STANDBY);
            hse.IsCalibrated = true;
            return false;

        }

        /// <summary>
        /// Service Handler for setting Chamber Temperature
        /// </summary>
        /// <param name="temperature"></param>
        /// <exception cref="EssentiumHSE240Exception"></exception>
        public void SetChamberTemperature(double temperature)
        {
            //Check state
            if (GetCurrentState() == MainState.DISCONNECTED)
                throw new EssentiumHSE240Exception(70001);

            var hse = (_hseBase as IHeatedChamber);
            hse.SetChamberTemperature(temperature);
        }

        /// <summary>
        /// Service Handler for setting Bed Temperature
        /// </summary>
        /// <param name="temperature"></param>
        public void SetBedTemperature(double temperature)
        {
            //Check state
            if (GetCurrentState() == MainState.DISCONNECTED)
                throw new EssentiumHSE240Exception(70001);

            var hse = (_hseBase as IHeatedBed);
            hse.SetBedTemperature(temperature);
        }

        /// <summary>
        /// Service Handler to set nozzle tempeature
        /// </summary>
        /// <param name="temperature"></param>
        /// <param name="toolheadId"></param>
        public void SetNozzleTemperature(double temperature, int toolheadId)
        {
            //Check state
            if (GetCurrentState() == MainState.DISCONNECTED)
                throw new EssentiumHSE240Exception(70001);


            // Check there are no nozzle safety errors
            if (_hseBase.ToolHeads.Any(t => t.HozzleSafetyStatus.GetState().ToLogicalState()))
                throw new EssentiumHSE240Exception(70019);

            (_hseBase as IHse).ToolHeads[toolheadId].Heater.Setpoint = (temperature);
        }

        public int GetCurrentStatus()
        {
            return (int)_stateMachine.State;
        }


        public async Task PushCanisterStatus()
        {
            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
            IFilamentFeeder autoFilamentSwap = (_hseBase as IFilamentFeeder);
            printer.ToolHeads.ToList().ForEach(toolHead =>
            {
                toolHead.Canisters.ToList().ForEach(cn =>
                {
                    int canisterID = GetCanisterID(cn.Id);
                    var status = autoFilamentSwap.GetCanisterState(canisterID);
                    CommonEvents.Processor.AddTask(new TaskEvent<IntIntArgs>(this, CommonEvents.CanisterStatus, new IntIntArgs() { I = canisterID, I2 = (int)status }));
                });
            });
        }


        public async Task ReplaceSpool(string Canister, string Material, CancellationToken canToken)
        {
            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }

            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
            var toolHead = printer.ToolHeads.Where(th => th.Canisters.Any(D => D.NameIdentification == Canister)).FirstOrDefault();
            var canister = toolHead.Canisters.Where(cn => cn.NameIdentification == Canister).FirstOrDefault();
            canister.MaterialId = Material;
            IFilamentFeeder autoFilamentSwap = (_hseBase as IFilamentFeeder);
            await _repositoryPrinterModel.Update(printer);

            bool needToLoad = true;

            toolHead.Canisters.ToList().ForEach(cn =>
            {
                canToken.ThrowIfCancellationRequested();
                int canisterID = GetCanisterID(canister.Id);
                var status = autoFilamentSwap.GetCanisterState(canisterID);
                if (status == SmartFeeder.Enums.CanisterState.Loaded)
                {
                    needToLoad = false;
                }
            });

            if (needToLoad)
            {
                await LoadRoutine(Canister, canToken);
            }

        }

        public async Task UnloadRoutine(string Canister, CancellationToken canToken)
        {

            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }


            // Check there are no axis errors
            if (_hseBase.GetAxesFault() || _hseBase.ToolHeads.Any(t => t.HozzleSafetyStatus.GetState().ToLogicalState()))
                throw new EssentiumHSE240Exception(70022);

            IFilamentFeeder autoFilamentSwap = (_hseBase as IFilamentFeeder);
            IHse hse = (_hseBase as IHse);


            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
            var toolHead = printer.ToolHeads.Where(th => th.Canisters.Any(D => D.NameIdentification == Canister)).FirstOrDefault();
            var canister = toolHead.Canisters.Where(cn => cn.NameIdentification == Canister).FirstOrDefault();
            int canisterID = GetCanisterID(canister.Id);
            var status = autoFilamentSwap.GetCanisterState(canisterID);

            bool completeUnload = false;
            if (status != SmartFeeder.Enums.CanisterState.Preloaded)
            {
                hse.Park();
                await LoadRoutine(Canister, canToken, true, false);
                var UnloadStatus = await UnloadToolHeadByCanister(Canister, canToken);

                canisterID = UnloadStatus.Item1;
                completeUnload = UnloadStatus.Item2;
                status = autoFilamentSwap.GetCanisterState(canisterID);
                autoFilamentSwap.CanisterStop(canisterID);
            }
            else
            {
                completeUnload = true;
            }

            canToken.ThrowIfCancellationRequested();
            if (completeUnload)
            {
                status = autoFilamentSwap.GetCanisterState(canisterID);
                if (status == SmartFeeder.Enums.CanisterState.Preloaded || status == SmartFeeder.Enums.CanisterState.Loaded || status == SmartFeeder.Enums.CanisterState.RunOutError || status == SmartFeeder.Enums.CanisterState.AutoMode)
                {
                    var result = autoFilamentSwap.CanisterUnload(canisterID,canToken);
                }
            }

        }

        private async Task<Tuple<int, bool>> UnloadToolHeadByCanister(string Canister, CancellationToken canToken)
        {

            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
            var toolHead = printer.ToolHeads.Where(th => th.Canisters.Any(D => D.NameIdentification == Canister)).FirstOrDefault();
            var canister = toolHead.Canisters.Where(cn => cn.NameIdentification == Canister).FirstOrDefault();
            int canisterID = GetCanisterID(canister.Id);
            var toolHeadID = GetToolHeadID(canister.Id);

            IFilamentFeeder autoFilamentSwap = (_hseBase as IFilamentFeeder);
            IHse hse = (_hseBase as IHse);
            var hse240 = _hseBase as IHse240;


            hse240.SwapToolhead(toolHeadID, SwapToolheadMode.PRINT_MODE);
            canToken.ThrowIfCancellationRequested();
            var status = autoFilamentSwap.GetCanisterState(canisterID);
            var complete = true;

            if (status == SmartFeeder.Enums.CanisterState.Loaded || status == SmartFeeder.Enums.CanisterState.RunOutError)
            {
                complete = false;
                autoFilamentSwap.CanisterSetAuto(canisterID);
                await Task.Delay(500);
            }

            status = autoFilamentSwap.GetCanisterState(canisterID);
            if (status == SmartFeeder.Enums.CanisterState.AutoMode)
            {
                if (canister.MaterialId is null)
                {
                    throw new EssentiumHSE240Exception(70014);
                }

                var materialSpecification = await _materialManagmentService.GetMaterialSpecification(toolHead.NozzleId, canister.MaterialId);


                double unloadTemp = materialSpecification.HeadSetup.Parameters.Where(D => D.Parameter == "UnloadTemp").Select(D => D.Value).FirstOrDefault();
                double unloadVelocity = materialSpecification.HeadSetup.Parameters.Where(D => D.Parameter == "UnloadVelocity").Select(D => D.Value).FirstOrDefault();
                double UnloadLength = materialSpecification.HeadSetup.Parameters.Where(D => D.Parameter == "UnloadLength").Select(D => D.Value).FirstOrDefault();
                double extruderContinousCurrent = materialSpecification.HeadSetup.Parameters.Where(D => D.Parameter == "ExtruderContinousCurrent").Select(D => D.Value).FirstOrDefault();
                double extruderPeakCurrent = materialSpecification.HeadSetup.Parameters.Where(D => D.Parameter == "ExtruderPeakCurrent").Select(D => D.Value).FirstOrDefault();

                (_hseBase.ToolHeads[toolHeadID].Extruder as Acore.Axis).MaxMotorCurrent = (int)(1000 * extruderPeakCurrent) + 1500;
                (_hseBase.ToolHeads[toolHeadID].Extruder as Acore.Axis).ContinuousCurrent = (int)(1000 * extruderContinousCurrent);
                (_hseBase.ToolHeads[toolHeadID].Extruder as Acore.Axis).PeakCurrent = (int)(1000 * extruderPeakCurrent);


                complete = hse.UnloadToolhead(toolHeadID, unloadTemp, unloadVelocity, UnloadLength, canToken);
                if (!complete)
                {
                    throw new EssentiumHSE240Exception(70020);
                }

            }

            return new Tuple<int, bool>(canisterID, complete);
        }

        public async Task ConfigureControllerWithPrinterConfiguration()
        {

            IFilamentFeeder autoFilamentSwap = (_hseBase as IFilamentFeeder);


            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
            var canisters = printer.ToolHeads.SelectMany(D => D.Canisters);

            //Configure Currents
            foreach (StorageU.Canister canister in canisters)
            {

                int canisterID = GetCanisterID(canister.Id);
                var toolHeadID = GetToolHeadID(canister.Id);

                var status = autoFilamentSwap.GetCanisterState(canisterID);

                if (status == SmartFeeder.Enums.CanisterState.AutoMode || status == SmartFeeder.Enums.CanisterState.Loaded)
                {
                    if (canister.MaterialId is null)
                    {
                        continue;
                    }

                    var materialSpecification = await _materialManagmentService.GetMaterialSpecification(canister.ToolHead.NozzleId, canister.MaterialId);
                    if (materialSpecification is null)
                    {
                        continue;
                    }

                    double extruderContinousCurrent = materialSpecification.HeadSetup.Parameters.Where(D => D.Parameter == "ExtruderContinousCurrent").Select(D => D.Value).FirstOrDefault();
                    double extruderPeakCurrent = materialSpecification.HeadSetup.Parameters.Where(D => D.Parameter == "ExtruderPeakCurrent").Select(D => D.Value).FirstOrDefault();

                    (_hseBase.ToolHeads[toolHeadID].Extruder as Acore.Axis).MaxMotorCurrent = (int)(1000 * extruderPeakCurrent) + 1500;
                    (_hseBase.ToolHeads[toolHeadID].Extruder as Acore.Axis).ContinuousCurrent = (int)(1000 * extruderContinousCurrent);
                    (_hseBase.ToolHeads[toolHeadID].Extruder as Acore.Axis).PeakCurrent = (int)(1000 * extruderPeakCurrent);
                }
            }
        }

        public async Task LoadRoutine(string Canister, CancellationToken canToken, bool Purge = false, bool wipe = true)
        {

            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }


            // Check there are no axis errors
            if (_hseBase.GetAxesFault() || _hseBase.ToolHeads.Any(t => t.HozzleSafetyStatus.GetState().ToLogicalState()))
                throw new EssentiumHSE240Exception(70022);

            // Get Toolhead and Canister parameters from DB
            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
            var toolHead = printer.ToolHeads.Where(th => th.Canisters.Any(D => D.NameIdentification == Canister)).FirstOrDefault();
            var canister = toolHead.Canisters.Where(cn => cn.NameIdentification == Canister).FirstOrDefault();
            int canisterID = GetCanisterID(canister.Id);

            // Set flags
            var complete = false;

            // Check if filament feeder is being used
            var filamentFeeder = _hseBase as IFilamentFeeder;
            if (filamentFeeder != null)
            {
                // Get Canister status
                var status = filamentFeeder.GetCanisterState(canisterID);

                // Check if canister is empty 
                if (status == SmartFeeder.Enums.CanisterState.Empty)
                {
                    throw new EssentiumHSE240Exception(70104);
                }

                // Check if toolhead is already loaded
                // Case 1: Selected canister is loaded and purge is not requested, service will return error 70018
                // Case 2: Other canister is loaded, service will return error 70018
                // Case 3: Selected canister is loaded and purge is requested, if Loaded|AutoMode|RunOutError iteration will stop and continue to proceed with purge
                // Case 4: Selected canister is loaded and purge is requested, if RunOutError iteration will stop and continue on further section service will return with no error
                // Case 5: Selected canister is loaded and purge is requested, if NOT Loaded|AutoMode|RunOutError service will return error 70021
                toolHead.Canisters.ToList().ForEach(cn =>
                {
                    // Check if selected canister is already loaded and purge is requested
                    if (canister.Id == cn.Id && Purge)
                    {
                        canToken.ThrowIfCancellationRequested();
                        int validationCanisterIDin = GetCanisterID(cn.Id);
                        var statusin = filamentFeeder.GetCanisterState(validationCanisterIDin);
                        if (statusin == SmartFeeder.Enums.CanisterState.Loaded || statusin == SmartFeeder.Enums.CanisterState.AutoMode || statusin == SmartFeeder.Enums.CanisterState.RunOutError)
                        {
                            return;
                        }
                        else
                        {
                            throw new EssentiumHSE240Exception(70021);
                        }

                    }
                    canToken.ThrowIfCancellationRequested();
                    int validationCanisterID = GetCanisterID(cn.Id);
                    var status = filamentFeeder.GetCanisterState(validationCanisterID);
                    if (status == SmartFeeder.Enums.CanisterState.Loaded || status == SmartFeeder.Enums.CanisterState.AutoMode)
                    {
                        throw new EssentiumHSE240Exception(70018);
                    }
                });

                // Return early if the canister is in runout state, otherwise filament will be fully pulled out of the smart feeder.
                if (status == SmartFeeder.Enums.CanisterState.RunOutError)
                {
                    return;
                }
            }

            // Proceed with Routine after validations
            _hseBase.Park();

            // preheat to stanby temp while Swap toolhead to print mode
            canToken.ThrowIfCancellationRequested();
            var toolHeadID = GetToolHeadID(canister.Id);
            double StandbyTemp = await _materialConfigurationService.GetParameterAsync(toolHead.NozzleId, canister.MaterialId, "StandbyTemp");
            _hseBase.EnableHeaterWithoutWaitToReachTemperature(toolHeadID, StandbyTemp);
            (_hseBase as IDexToolhead)?.SwapToolhead(toolHeadID, SwapToolheadMode.PRINT_MODE);

            // Check if filament feeder is being used to proceed to load Material
            bool validToStartLoad = true;
            if (filamentFeeder != null)
            {
                var status = filamentFeeder.GetCanisterState(canisterID);
                // Check if canister needs to load filament, if yes proceed to load
                if (status == SmartFeeder.Enums.CanisterState.Preloaded)
                {
                    var result = filamentFeeder.CanisterLoad(canisterID, canToken);
                    if (!result) // Check if canister load was successful if not return with no error
                    {
                        return;
                    }

                }

                // Validate if canister is in load and change to auto mode, proceed if already in automode
                status = filamentFeeder.GetCanisterState(canisterID);
                if (status == SmartFeeder.Enums.CanisterState.Loaded)
                {
                    filamentFeeder.CanisterSetAuto(canisterID);
                    await Task.Delay(500);
                }

                // Validate canister is in auto mode and proceed to load filament or purge
                status = filamentFeeder.GetCanisterState(canisterID);
                validToStartLoad = status == SmartFeeder.Enums.CanisterState.AutoMode;
            }

            canToken.ThrowIfCancellationRequested();
            if (validToStartLoad)
            {
                // Check valid material for automatic purge
                if (canister.MaterialId is null)
                {
                    throw new EssentiumHSE240Exception(70014);
                }
                
                // Load parameters from DB
                double PurgeTemp = await _materialConfigurationService.GetParameterAsync(toolHead.NozzleId, canister.MaterialId, "PurgeTemp");
                double PurgeVelocity = await _materialConfigurationService.GetParameterAsync(toolHead.NozzleId, canister.MaterialId, "PurgeVelocity");
                double LoadLength = await _materialConfigurationService.GetParameterAsync(toolHead.NozzleId, canister.MaterialId, "LoadLength");
                double PurgeLength = await _materialConfigurationService.GetParameterAsync(toolHead.NozzleId, canister.MaterialId, "PurgeLength");

                // Check if only purge is requested or full Load
                if (Purge)
                {
                    LoadLength = PurgeLength;
                }

                // Change extruder current to loaded material needed current (TPU need lower current to avoid buckling)
                double extruderContinousCurrent = await _materialConfigurationService.GetParameterAsync(toolHead.NozzleId, canister.MaterialId, "ExtruderContinousCurrent");
                double extruderPeakCurrent = await _materialConfigurationService.GetParameterAsync(toolHead.NozzleId, canister.MaterialId, "ExtruderPeakCurrent");

                (_hseBase.ToolHeads[toolHeadID].Extruder as Acore.Axis).MaxMotorCurrent = (int)(1000 * extruderPeakCurrent) + 1500;
                (_hseBase.ToolHeads[toolHeadID].Extruder as Acore.Axis).ContinuousCurrent = (int)(1000 * extruderContinousCurrent);
                (_hseBase.ToolHeads[toolHeadID].Extruder as Acore.Axis).PeakCurrent = (int)(1000 * extruderPeakCurrent);

                // Proceed to purge or load material in nozzle
                complete = (_hseBase as IHse240)?.LoadToolhead(toolHeadID, PurgeTemp, PurgeVelocity, LoadLength) ?? true;

            }
            canToken.ThrowIfCancellationRequested();

            // only wipe if requested, load/purge are complete and if high voltage has been enabled
            var canMove = (_hseBase as IHse240)?.IsHVEnabled ?? true;
            if (wipe && complete && canMove)
            {
                double wipeTemp = await _materialConfigurationService.GetParameterAsync(toolHead.NozzleId, canister.MaterialId, "WipeTemp");
                (_hseBase as IWipeStation)?.Wipe(toolHeadID, wipeTemp, StandbyTemp, WipeOptions.Both);
            }
            else
            {
                _hseBase.EnableHeaterWithoutWaitToReachTemperature(toolHeadID, StandbyTemp);
            }
        }

        private int GetToolHeadID(string Canister)
        {
            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
            var toolHead = printer.ToolHeads.Where(th => th.Canisters.Any(D => D.Id == Canister)).FirstOrDefault();
            return toolHead.Index;
        }
        private int GetCanisterID(string Canister)
        {
            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
            var toolHead = printer.ToolHeads.Where(th => th.Canisters.Any(D => D.Id == Canister)).FirstOrDefault();
            var canister = toolHead.Canisters.Where(cn => cn.Id == Canister).FirstOrDefault();
            return (int)((toolHead.Index * 2) + canister.Index);
        }

        public async Task SwapNozzlePrepareToolHead(int toolHeadID, CancellationToken canToken)
        {
            if (GetCurrentState() != MainState.MAINTENANCE)
                throw new EssentiumHSE240Exception(70001);


            IHse240 controller = (IHse240)_hseBase;

            if (controller.IsPaused)
                throw new EssentiumHSE240Exception(70001);

            _observerSwapToolHeadStatus.OnNext(new SwapToolHeadStatus()
            {
                Percentage = 0,
                Status = "Unload Filament",
                ToolHeadId = toolHeadID
            });

            int otherToolHeadIndex = toolHeadID == 0 ? 1 : 0;
            IHse240 hse = (IHse240)_hseBase;

            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();

            var toolHead = printer.ToolHeads.Where(th => th.Index == toolHeadID).FirstOrDefault();

            //Unload ToolHead
            foreach (StorageU.Canister cn in toolHead.Canisters)
            {
                canToken.ThrowIfCancellationRequested();
                var result = await UnloadToolHeadByCanister(cn.NameIdentification, canToken);

            }


            _observerSwapToolHeadStatus.OnNext(new SwapToolHeadStatus()
            {
                Percentage = 33.3,
                Status = "Preparing ToolHead",
                ToolHeadId = (int)toolHeadID
            });

            canToken.ThrowIfCancellationRequested();
            hse.SwapToolhead(toolHeadID, SwapToolheadMode.PRINT_MODE);


            hse.ToolHeads[toolHeadID].Heater.Enable = false;

            _observerSwapToolHeadStatus.OnNext(new SwapToolHeadStatus()
            {
                Percentage = 66.6,
                Status = "Disable Relay",
                ToolHeadId = (int)toolHeadID
            });
            canToken.ThrowIfCancellationRequested();

            (hse as ISafetyRelay)?.OpenSafetyRelay();

            hse.SwapToolhead(otherToolHeadIndex, SwapToolheadMode.PRINT_MODE);

            _observerSwapToolHeadStatus.OnNext(new SwapToolHeadStatus()
            {
                Percentage = 100,
                Status = "Ready",
                ToolHeadId = (int)toolHeadID
            });
        }

        public async Task EndSwapNozzlePrepareToolHead(int toolHeadID, string Nozzle, CancellationToken canToken)
        {


            if (GetCurrentState() != MainState.MAINTENANCE)
                throw new EssentiumHSE240Exception(70001);

            canToken.ThrowIfCancellationRequested();
            var hse = (_hseBase as IHse240);

            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
            var toolHead = printer.ToolHeads.Where(th => th.Index == toolHeadID).FirstOrDefault();
            toolHead.NozzleId = Nozzle;
            await _repositoryPrinterModel.Update(printer);

            hse.IsCalibrated = false;
            canToken.ThrowIfCancellationRequested();
            hse.SwapToolhead(toolHeadID, SwapToolheadMode.PRINT_MODE);
            (hse as ISafetyRelay)?.CloseSafetyRelay();
            int timeOut = 5000;

            await Task.Delay(timeOut);
            canToken.ThrowIfCancellationRequested();
            var HozzleState = hse.CurrentToolHead.HozzleSafetyStatus.GetState();
            if (HozzleState == DigitalState.High)
            {
                throw new EssentiumHSE240Exception(70019);
            }

        }

        public async Task InitializeCanisters()
        {
            var swap = _hseBase as IFilamentFeeder;
            swap.InitializeCanisters();
        }
        public string Describe(string Preface = "")
        {
            return "MaintenanceServiceHandler";
        }

        public void StopCanisters(string Canister)
        {
            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
            var toolHead = printer.ToolHeads.Where(th => th.Canisters.Any(D => D.NameIdentification == Canister)).FirstOrDefault();
            var canister = toolHead.Canisters.Where(cn => cn.NameIdentification == Canister).FirstOrDefault();

            if (canister is null)
            {
                return; //canister not found
            }

            int canisterID = GetCanisterID(canister.Id);
            IFilamentFeeder autoFilamentSwap = (_hseBase as IFilamentFeeder);
            autoFilamentSwap.CanisterStop(canisterID);
            _cancellationTokenSource.GetValidToken().Cancel();
        }

        public void StopCalibrateMachine()
        {
            if (GetCurrentState() != MainState.CALIBRATING) {
                throw new EssentiumHSE240Exception(70001);
            }

            IHse240 controller =(IHse240)_hseBase;
            controller.StopAll();
            _cancellationTokenSource.GetValidToken().Cancel();
            controller.StopAll();
            Thread.Sleep(1000);
            controller.StopAll();
            controller.Park();
            TriggerState(MainTrigger.GO_TO_STANDBY);
            controller.IsCalibrated = false;
        }
    }
}
