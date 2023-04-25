using CommonApp.Events;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse240.Error;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Stateless;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public class PrintService :  ServiceValidator, IPrintService
    {
        private readonly IRepository<PreHeatRanges> _repository;
        private readonly IObserver<PreHeatStatus> _observer;
        private readonly IObserver<PrintStatus> _observerPrintStatus;
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly IHse240Peripherals _ioBoardService;
        private readonly IWorkflowFlags _workflowFlags;
        private readonly IHse240 _controller;
        private readonly IObserver<PreHeatStatus> _observerPrinterStatus;

        public PrintService(IRepository<PreHeatRanges> repository,
               ObserversList observersList,
               StateMachine<MainState, MainTrigger> stateMachine,
               IRepository<LastExecutedStatus> repositoryLastExecution,
               IHse240Peripherals ioBoardService,
               IWorkflowFlags workflowFlags,
               IHse240 controller)
         : base(stateMachine, repositoryLastExecution, observersList)
        {
            _repository = repository;
            _observer = observersList.GetObserver<PreHeatStatus>();
            _observerPrintStatus= observersList.GetObserver<PrintStatus>();
            _ioBoardService = ioBoardService;
            _workflowFlags= workflowFlags;
            _controller = controller; 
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

            if (!CanTriggerState(MainTrigger.PREHEAT))
                throw new EssentiumHSE240Exception(70001);
        }

        public int PreHeat_CalculateMissingMinutes(double preHeatTime, double openDoorMultiplier, DateTimeOffset LastStartTime, int PreviousElapsedTime, int OpenDoorTime) {
            

            int MissingTime = 0;

            DateTimeOffset current = DateTime.UtcNow;
            
            TimeSpan diference = current.Subtract(LastStartTime);
            int MinutesDiference = (int)diference.TotalMinutes + PreviousElapsedTime - (int)(OpenDoorTime* openDoorMultiplier) - OpenDoorTime;

            if (diference.Seconds > 0)
                MinutesDiference++;


            MissingTime = (int)preHeatTime - MinutesDiference;

            if (MissingTime > preHeatTime)
                MissingTime = (int)preHeatTime;

            return MissingTime;
        }

        public void IsMaterialOk(bool value)
        {
            _workflowFlags.IsMaterialOk= value;
        }

        public void IsNozzlesOk(bool value)
        {
            _workflowFlags.IsNozzlesOk= value;
        }

        public void IsBedOk(bool value)
        {
            _workflowFlags.IsBedOk= value;
        }

        public async Task StartPrinting(string selectedFile) {

            if (GetCurrentState() == MainState.PRINTING) {
                await WaitUnitlPrintEnd();
                return;
            }

            if (!File.Exists(selectedFile)) {
                throw new EssentiumHSE240Exception(70101);
            }

            if (!CanTriggerState(MainTrigger.PRINT)) {
                throw new EssentiumHSE240Exception(70001);
            }

            if (!_workflowFlags.IsHomed) {
                throw new EssentiumHSE240Exception(70102);
            }

            if (!_workflowFlags.IsCalibrated)
            {
                throw new EssentiumHSE240Exception(70103);
            }

            DateTime startTime = DateTime.UtcNow; 
            TriggerState(MainTrigger.PRINT);
            try
            {
                _controller.ToolHeads[1].Offsets[2] = _controller.DynamicZOffset;

                // set printing position error limit
                _controller.ToolHeads.ForEach(t => t.Extruder.SetMaxPositionError(t.MaxExtruderErrorMMPrinting));
            }
            catch (Exception ex)
            {

                return;
            }

            FileInfo file = new FileInfo(selectedFile);

            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
            
            _controller.FileDirectory = file.DirectoryName;
            _controller.FileName= file.Name;    

            _controller.StartCNC();
            Task.Run(async () => await PushPrintStatus(cancellationTokenSource.Token, startTime, selectedFile));
            await StartPrintingRoutine();
            await WaitUnitlPrintEnd();
            cancellationTokenSource.Cancel();
            if (!_controller.IsAborted && !_controller.IsPrintPaused)
            {
                _controller.ResetLatchedErrors();
                if (!_controller.CheckAxesErrors())
                {
                    TriggerState(MainTrigger.PRINT_DONE);
                    await Task.Delay(1000);
                    TriggerState(MainTrigger.GO_TO_STANDBY);
                }
            }
        }


        private async Task  PushPrintStatus(CancellationToken cancellationToken,DateTime startTime,string SelectedFile) {

            while (!cancellationToken.IsCancellationRequested)
            {
                _observerPrintStatus.OnNext(new PrintStatus() { 
                    StartTime= startTime,
                    ElapsedTime= DateTime.UtcNow- startTime,
                    CurrentLine= _controller.PrintCurrentLine, 
                    File = SelectedFile,
                    Percentage = _controller.PrintProgress,
                    TotalLines= _controller.PrintTotalLines,
                });
                await Task.Delay(1000);
            }
        
        }

        public async Task StartPrintingRoutine() {

            while (!_controller.IsPrinting)
            {
                await Task.Delay(200);
            }
            _controller.ResetLatchedErrors();
            await Task.Delay(100);
            _controller.ResetLatchedErrors();
        }

        public async Task WaitUnitlPrintEnd() {

            bool isPrinting = true;
            bool segmentsRemain = true;
            while ( isPrinting)
            {
                try
                {
                    isPrinting = ProcessSegmentsAndContinuePrinting(ref segmentsRemain);
                }
                catch (Exception ex)
                {
                    Logger.WriteError($"Print Loop Exception Caught: {ex} {ex.StackTrace}");
                }
            }
        }

        public bool ProcessSegmentsAndContinuePrinting(ref bool segmentsRemain) {
            if (segmentsRemain)
            {
                segmentsRemain = _controller.FillBuffer(1000);
            }
            Thread.Sleep(_controller.CncSettings.PrintLoopPeriod ?? 100);
            if (_controller.IsAborted)
            {
                return false;
            }
            
            return _controller.IsPrinting;
        }

        public async Task Abort()
        {
            _controller.RaiseHseWarning(new HseEventArgs(HseEvents.NON_CRICITAL_EVENT, "Aborted"));
            _controller.AbortAll();
        }
    }
}
