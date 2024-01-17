using Common.Events;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse240.Error;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Hse240.Models;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Internal.Domain.Model.Config;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Microsoft.EntityFrameworkCore;
using Stateless;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using DB = Essentium3D.Storage.Model.MaterialManagment;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Hse240.Models;
using Essentium3D.Hse.Interfaces.Peripherals;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Support.Extensions;

namespace Essentium3D.Hse240.Services
{
    public class PrintService : ServiceValidator, IPrintService
    {
        private readonly IRepository<PreHeatRanges> _repository;
        private readonly IObserver<PreHeatStatus> _observer;
        private readonly IObserver<PrintStatus> _observerPrintStatus;
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly IHse240Peripherals _ioBoardService;
        private readonly IWorkflowFlags _workflowFlags;
        private readonly IHse240 _controller;
        private readonly IObserver<PreHeatStatus> _observerPrinterStatus;
        private readonly IMaterialManagmentService _materialManagmentService;
        private readonly IRepository<DB.PrinterModel> _repositoryPrinterModel;
        private readonly IRepository<PrintJob> _repositoryPrintJob;
        private readonly OverrideFlows _overrideFlows;
        private readonly CancellationTokenSource _cancellationTokenSource;

        public PrintService(IRepository<PreHeatRanges> repository,
               ObserversList observersList,
               StateMachine<MainState, MainTrigger> stateMachine,
               IRepository<LastExecutedStatus> repositoryLastExecution,
               IHse240Peripherals ioBoardService,
               IWorkflowFlags workflowFlags,
               IHse240 controller,
               IMaterialManagmentService materialManagmentService,
               IRepository<DB.PrinterModel> repositoryPrinterModel,
               IRepository<PrintJob> repositoryPrintJob,
               OverrideFlows overrideFlows,
               TokenHandler cancellationTokenSource
               )
         : base(stateMachine, repositoryLastExecution, observersList)
        {
            _repository = repository;
            _observer = observersList.GetObserver<PreHeatStatus>();
            _observerPrintStatus = observersList.GetObserver<PrintStatus>();
            _ioBoardService = ioBoardService;
            _workflowFlags = workflowFlags;
            _controller = controller;
            _materialManagmentService = materialManagmentService;
            _repositoryPrinterModel = repositoryPrinterModel;
            _repositoryPrintJob = repositoryPrintJob;
            _overrideFlows = overrideFlows;
            _cancellationTokenSource = cancellationTokenSource.GetValidToken();
        }


        public async Task PreHeat(double? TargetTemperature, CancellationToken cancellationToken)
        {
            PreHeatRanges preHeatRange = _repository.All().ToList().Where(R => R.MinTemperature <= TargetTemperature && TargetTemperature <= R.MaxTemperature).FirstOrDefault();
            _workflowFlags.IsPreHeated = false;
            double openDoorMultiplier = preHeatRange.OpenDoorMultiplier;
            double preHeatTime = preHeatRange.PreHeatTime;

            if (preHeatRange == null)
                throw new EssentiumHSE240Exception(70004);

            DateTimeOffset dateTimeOffset = DateTimeOffset.UtcNow;

            ValidateTargetTemperatureValueforPreHeat(TargetTemperature);

            int remainingTime = int.MaxValue;
            DateTime StartTime = DateTime.UtcNow;
            DateTime LastStartTime = DateTime.UtcNow;
            int PreviousElapsedTime = 0;
            List<Tuple<DateTimeOffset, DateTimeOffset?>> openDoorTimes = new List<Tuple<DateTimeOffset, DateTimeOffset?>>();

            remainingTime = PreHeat_CalculateMissingMinutes(preHeatTime, openDoorMultiplier, StartTime, PreviousElapsedTime, 0);
            bool previousDoorOpen = false;
            while (!cancellationToken.IsCancellationRequested && remainingTime > 0)
            {
                remainingTime = CalculateRemaningTime(preHeatTime, openDoorMultiplier, TargetTemperature, ref StartTime, PreviousElapsedTime, openDoorTimes, ref previousDoorOpen);
                await Task.Delay(1000);
            }
            _workflowFlags.IsPreHeated = true;
        }

        public int CalculateRemaningTime(double preHeatTime, double openDoorMultiplier, double? TargetTemperature, ref DateTime StartTime, int PreviousElapsedTime, List<Tuple<DateTimeOffset, DateTimeOffset?>> openDoorTimes, ref bool previousDoorOpen)
        {
            int remainingTime;
            bool isDoorOpen = _ioBoardService.SafetyStatus == IOBoard.IOBoardLib.Enums.SafetyStatus.OpenFrontDoor;
            double OpenDoorTime = 0;

            if (!previousDoorOpen && isDoorOpen)
            {
                previousDoorOpen = true;
                openDoorTimes.Add(new Tuple<DateTimeOffset, DateTimeOffset?>(DateTime.UtcNow, null));
            }

            var wasSomeOpen = openDoorTimes.Where(D => D.Item2 is null).FirstOrDefault();
            if (wasSomeOpen != null && !isDoorOpen)
            {
                previousDoorOpen = false;
                openDoorTimes.Remove(wasSomeOpen);
                openDoorTimes.Add(new Tuple<DateTimeOffset, DateTimeOffset?>(wasSomeOpen.Item1, DateTime.UtcNow));
            }

            OpenDoorTime = openDoorTimes.Where(D => !(D.Item2 is null)).Sum(D => D.Item2.Value.Subtract(D.Item1).TotalMinutes);
            remainingTime = PreHeat_CalculateMissingMinutes(preHeatTime, openDoorMultiplier, StartTime, PreviousElapsedTime, (int)OpenDoorTime);
            _observer.OnNext(new PreHeatStatus
            {
                RemaningTimeMinutes = remainingTime,
                StartTime = StartTime,
                TargetTemperature = TargetTemperature.Value

            });
            return remainingTime;
        }

        public void ValidateTargetTemperatureValueforPreHeat(double? TargetTemperature)
        {
            if (TargetTemperature is null)
                throw new EssentiumHSE240Exception(70005);
            if (TargetTemperature < 0)
                throw new EssentiumHSE240Exception(70005);


        }

        public int PreHeat_CalculateMissingMinutes(double preHeatTime, double openDoorMultiplier, DateTimeOffset LastStartTime, int PreviousElapsedTime, int OpenDoorTime)
        {


            int MissingTime = 0;

            DateTimeOffset current = DateTime.UtcNow;

            TimeSpan diference = current.Subtract(LastStartTime);
            int MinutesDiference = (int)diference.TotalMinutes + PreviousElapsedTime - (int)(OpenDoorTime * openDoorMultiplier) - OpenDoorTime;

            if (diference.Seconds > 0)
                MinutesDiference++;


            MissingTime = (int)preHeatTime - MinutesDiference;

            if (MissingTime > preHeatTime)
                MissingTime = (int)preHeatTime;

            return MissingTime;
        }

        public void IsMaterialOk(bool value)
        {
            _workflowFlags.IsMaterialOk = value;
        }

        public void IsNozzlesOk(bool value)
        {
            _workflowFlags.IsNozzlesOk = value;
        }

        public void IsBedOk(bool value)
        {
            _workflowFlags.IsBedOk = value;
        }

        public async Task StartPrinting(string selectedFile)
        {
            // Check if is already printing
            if (GetCurrentState() == MainState.PRINTING)
            {
                await WaitUnitlPrintEnd();
                return;
            }

            // Check if file exists
            if (!File.Exists(selectedFile))
            {
                throw new EssentiumHSE240Exception(70101);
            }

            // Check if state machine allows transition to print
            if (!CanTriggerState(MainTrigger.PRINT))
            {
                throw new EssentiumHSE240Exception(70001);
            }

            // Check is already homed
            if (!_workflowFlags.IsHomed)
            {
                throw new EssentiumHSE240Exception(70102);
            }

            // Check is already calibrated
            if (!_workflowFlags.IsCalibrated)
            {
                throw new EssentiumHSE240Exception(70103);
            }

            // Check that involved toolheads have canisters on automode
            var involvedToolheads = _controller.GetInvolvedToolheadsOnGcode(selectedFile);
            if (!_controller.ValidateCanistersReadyToPrint(involvedToolheads) && !_overrideFlows.EmulationFLows)
            {
                throw new EssentiumHSE240Exception(70104);
            }

            // Check there are no axis errors
            if(_controller.GetAxesFault() || _controller.ToolHeads.Any(t =>  t.HozzleSafetyStatus.GetState().ToLogicalState()))
                throw new EssentiumHSE240Exception(70022);

            TriggerState(MainTrigger.PRINT);

            FileInfo file = new FileInfo(selectedFile);
            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
            if (printer is not null)
            {
                await _repositoryPrintJob.Add(new PrintJob()
                {
                    Description = selectedFile,
                    Path = selectedFile,
                    Name = file.Name,
                    StartTime = DateTime.UtcNow,
                    T1Material = printer.ToolHeads[1].Canisters[0].MaterialId,
                    T1Nozzle = printer.ToolHeads[1].NozzleId,
                    T0Material = printer.ToolHeads[1].Canisters[0].MaterialId,
                    T0Nozzle = printer.ToolHeads[1].NozzleId,
                });
            }
            // Reset CNC controls
            _controller.StepMode = false;
            _controller.FeedrateOverride = 100;

            // Make sure Event Handler is activated
            _controller.ResetLatchedErrors();
            HseBase.DisableEvents = 0;
            _cancellationTokenSource.Token.ThrowIfCancellationRequested();
            // Enable heaters
            // Heater.Enable = true is unreliable so we need to wait and call it again to ensure that the heaters are enabled.
            // This is a bandaid, the underlying method needs to be fixed or altered
            _controller.ToolHeads.ForEach(t => t.Heater.Enable = true);
            await Task.Delay(500);
            _controller.ToolHeads.ForEach(t => t.Heater.Enable = true);
            _cancellationTokenSource.Token.ThrowIfCancellationRequested();
            

            DateTime startTime = DateTime.UtcNow;


            //Event to simulate RunOut
            //var args = new HseEventArgs(ErrorSeverity.Critical, (uint)(1 << 21),
            //                                             $"CANISTER_1",
            //                                             $"Filament Runout on Canister 1");
            //CommonEvents.Processor.AddTask(HseEventArgs.Task(this, args));
            //return;


            try
            {
                // set printing position error limit
                _controller.ToolHeads.ForEach(t => t.Extruder.SetMaxPositionError(t.MaxExtruderErrorMMPrinting));
            }
            catch (Exception ex)
            {

                return;
            }

            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
            _controller.IsPaused = false;
            _controller.FileDirectory = file.DirectoryName;
            _controller.FileName = file.Name;
            StartPrintSetup();
            _controller.StartCNC();
            Task.Run(async () => await PushPrintStatus(cancellationTokenSource.Token, startTime, selectedFile));
            TriggerState(MainTrigger.READY_TO_PRINT);

            await StartPrintingRoutine();
            await WaitUnitlPrintEnd(true);
            await Task.Delay(2000);
            var pause = _controller.IsPaused;
            var abort = _controller.IsAborted;
            cancellationTokenSource.Cancel();


            StopPrintSetup();
            if (!abort && !pause)
            {
                _controller.ResetLatchedErrors();
                if (!_controller.CheckAxesErrors())
                {
                    var lastexecution = await _repositoryPrintJob.All().Where(D => D.EndTime == null).OrderByDescending(D => D.StartTime).FirstOrDefaultAsync();
                    if (lastexecution is not null)
                    {
                        lastexecution.EndTime = DateTime.UtcNow;
                        await _repositoryPrintJob.Update(lastexecution);
                    }
                    if (CanTriggerState(MainTrigger.PRINT_DONE))
                    {
                        TriggerState(MainTrigger.PRINT_DONE);
                        await Task.Delay(1000);
                        TriggerState(MainTrigger.GO_TO_STANDBY);
                    }
                }
            }

        }

        public async Task ResumePrinting()
        {

            if (!CanTriggerState(MainTrigger.RESUME))
            {
                throw new EssentiumHSE240Exception(70001);
            }
            var selectedFile = Path.Combine(_controller.FileDirectory, _controller.FileName);

            var involvedToolheads = _controller.GetInvolvedToolheadsOnGcode(selectedFile);
            if (!_controller.ValidateCanistersReadyToPrint(involvedToolheads) && !_overrideFlows.EmulationFLows)
            {
                throw new EssentiumHSE240Exception(70104);
            }

            TriggerState(MainTrigger.RESUME);

            // Heater.Enable = true is unreliable so we need to wait and call it again to ensure that the heaters are enabled.
            // This is a bandaid, the underlying method needs to be fixed or altered
            _controller.ToolHeads.ForEach(t => t.Heater.Enable = true);
            await Task.Delay(500);
            _controller.ToolHeads.ForEach(t => t.Heater.Enable = true);

            try
            {
                //_controller.ToolHeads[1].Offsets[2] = _controller.DynamicZOffset;  // Not sure this is valid, need to check

                // set printing position error limit
                _controller.ToolHeads.ForEach(t => t.Extruder.SetMaxPositionError(t.MaxExtruderErrorMMPrinting));
            }
            catch (Exception ex)
            {

                return;
            }


            DateTime startTime = DateTime.UtcNow;
            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

            StartPrintSetup();
            _controller.RestartCNC();
            _controller.IsPaused = false;
            TriggerState(MainTrigger.RESUME_DONE);
            await Task.Delay(1000);
            Task.Run(async () => await PushPrintStatus(cancellationTokenSource.Token, startTime, selectedFile));

            await StartPrintingRoutine();
            await WaitUnitlPrintEnd(true);
            await Task.Delay(2000);
            var pause = _controller.IsPaused;
            var abort = _controller.IsAborted;
            cancellationTokenSource.Cancel();

            StopPrintSetup();

            if (!abort && !pause)
            {
                _controller.ResetLatchedErrors();
                if (!_controller.CheckAxesErrors())
                {
                    var lastexecution = await _repositoryPrintJob.All().Where(D => D.EndTime == null).OrderByDescending(D => D.StartTime).FirstOrDefaultAsync();
                    lastexecution.EndTime = DateTime.UtcNow;
                    await _repositoryPrintJob.Update(lastexecution);

                    if (CanTriggerState(MainTrigger.PRINT_DONE))
                    {
                        TriggerState(MainTrigger.PRINT_DONE);
                        await Task.Delay(1000);
                        TriggerState(MainTrigger.GO_TO_STANDBY);
                    }
                }
            }

        }

        /// <summary>
        /// Helper function to call all necessary configuration for printing
        /// </summary>
        private void StartPrintSetup()
        {
            _controller.Park(); //Needs park before enabling Topo
            _controller.TopoEnable = _controller.ActiveToolHeadId == 0 ? TopoState.SetToT0 : TopoState.SetToT1;
            _controller.StartDataLogging();
            _controller.StopAll();
        }

        /// <summary>
        /// Helper function to call all necessary configuration for not printing
        /// </summary>
        private void StopPrintSetup()
        {
            _controller.TopoEnable = TopoState.Disabled;
            _controller.StopDataLogging();
        }

        private async Task PushPrintStatus(CancellationToken cancellationToken, DateTime startTime, string SelectedFile)
        {

            while (!cancellationToken.IsCancellationRequested && !_cancellationTokenSource.IsCancellationRequested)
            {
                _observerPrintStatus.OnNext(new PrintStatus()
                {
                    StartTime = startTime,
                    ElapsedTime = DateTime.UtcNow - startTime,
                    CurrentLine = _controller.PrintCurrentLine,
                    File = SelectedFile,
                    Percentage = _controller.PrintProgress,
                    TotalLines = _controller.PrintTotalLines,
                });
                await Task.Delay(1000);
            }

        }

        public async Task StartPrintingRoutine()
        {

            while (!_controller.IsCnCRunning)
            {
                await Task.Delay(200);
                //Logger.WriteInfo($"Waiting IsPrinting");
            }
            _cancellationTokenSource.Token.ThrowIfCancellationRequested();
            _controller.ResetLatchedErrors();
            await Task.Delay(100);
            _controller.ResetLatchedErrors();
            _cancellationTokenSource.Token.ThrowIfCancellationRequested();
        }

        public async Task WaitUnitlPrintEnd(bool IsMainThread= false)
        {

            bool isPrinting = true;
            bool segmentsRemain = true;
            int IdThread = new Random().Next();
            while (isPrinting)
            {
                //Logger.WriteInfo($"Printing WaitUnitlPrintEnd IsPrinting");
                try
                {
                    if (IsMainThread && segmentsRemain)
                    {
                        Logger.WriteInfo($"Call send Segment with threadID: {IdThread} ");
                        segmentsRemain = ProcessSegments();
                    }
                    await Task.Delay(_controller.CncSettings.PrintLoopPeriod ?? 100);
                    if (_controller.IsAborted)
                    {
                        Logger.WriteInfo($"PRinting is Aborted: {_controller.IsAborted} ");
                        return ;
                    }
                    isPrinting = _controller.IsCnCRunning && !_controller.IsPaused;
                    _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                }
                catch (Exception ex)
                {
                    Logger.WriteError($"Print Loop Exception Caught: {ex} {ex.StackTrace}");
                }
            }
        }


        public bool ProcessSegments()
        {
            bool remainSegments = false;
            remainSegments = _controller.FillBuffer(1000);
            //Logger.WriteInfo($"Printing SegmentsRemaining {segmentsRemain}");
            Logger.WriteInfo($"Remaning Segments: {remainSegments} ");
            return remainSegments;
        }

        public async Task Abort()
        {
            _controller.RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.USER_ABORT, _controller.ModelName, "User Aborted"));

        }

        public async Task Pause()
        {
            if (!CanTriggerState(MainTrigger.PAUSE))
            {
                throw new EssentiumHSE240Exception(70001);
            }
            _controller.IsPaused = true;
            _controller.StopCNC();


            TriggerState(MainTrigger.PAUSE);
            bool timedOut = SpinWait.SpinUntil(() => _controller.ToolHeads.All(t => !t.IsInMotion), 30 * 1000);
            _controller.PushPrintState();
            // Some sleeps around the stop to settle the motors

            Thread.Sleep(500);

            _controller.StopAll();

            if (!timedOut)
            {
                Logger.WriteInfo("Motion Wait TimedOut");
                _controller.AbortCNC();
            }

            StopPrintSetup();

            Thread.Sleep(500);

            Logger.WriteDebug($"Controller is moving: {_controller.IsMoving}");

            _controller.Park();

            // Park everything after pausing print
            /*
            SpinWait.SpinUntil(() => !_controller.CurrentToolHead.Z.IsInMotion, 10 * 1000);

            double parkZSpeed = _controller.ToolHeads[0].ParkParameters[ParkOptions.Purge][(int)ParkArgs.ZSpeed];

            double parkZRelativeMove = _controller.ToolHeads[0].ParkParameters[ParkOptions.Purge][(int)ParkArgs.Z] < 5.0 ? 5.0 : _controller.ToolHeads[0].ParkParameters[ParkOptions.Purge][(int)ParkArgs.Z];

            _controller.ToolHeads[0].Z.MoveRelative(Directions.POSITIVE, parkZRelativeMove, parkZSpeed);

            SpinWait.SpinUntil(() => !_controller.ToolHeads[0].Z.IsInMotion, 10 * 1000);

            // Sleep here to settle Z axis if we do a small motion

            Thread.Sleep(500);
            
            _controller.ToolHeads.ForEach(t => t.X.MoveAbsolute(
                t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.X],
                t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.XYSpeed]));

            SpinWait.SpinUntil(() => _controller.ToolHeads.All(t => !t.IsInMotion), 60 * 1000);

            Thread.Sleep(500);

            _controller.ToolHeads.ForEach(t => t.Y.MoveAbsolute(
                t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y],
                t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.XYSpeed]));

            SpinWait.SpinUntil(() => _controller.ToolHeads.All(t => !t.IsInMotion), 60 * 1000);
            */
            Thread.Sleep(500);

            Logger.WriteDebug("Pause Park Complete");

            // Lower temps last so we don't cool down then drag the print with a stuck hozzle
            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();
            foreach (DB.ToolHead toolHead in printer.ToolHeads)
            {
                var canister = toolHead.Canisters.FirstOrDefault();
                var materialSpecification = await _materialManagmentService.GetMaterialSpecification(toolHead.NozzleId, canister.MaterialId);
                if (materialSpecification == null)
                {
                    continue;
                }
                double standbyTemp = materialSpecification.HeadSetup.Parameters.Where(D => D.Parameter == "StandbyTemp").Select(D => D.Value).FirstOrDefault();

                _controller.ToolHeads[toolHead.Index].Heater.Setpoint = (standbyTemp);
            }

            Logger.WriteDebug("Standby Temp Set");
            _controller.IsPaused = true;
            Thread.Sleep(200);
            TriggerState(MainTrigger.PAUSE_DONE);
        }

        public async Task Cancel()
        {
            var machine = _controller as Essentium3D.Hse240.Models.Hse240;
            machine.CloseStream();
            _workflowFlags.IsPrintDisconnected = false;
            _controller.IsPaused = false;
        }
    }
}
