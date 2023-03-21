using EnumsNET;
using Essentium3D.Hse240.Error;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Support.Interfaces;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public class PrintService :  ServiceValidator, IPrintService
    {
        private readonly IRepository<PreHeatRanges> _repository;
        private readonly IObserver<PreHeatStatus> _observer;
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly IHse240Peripherals _ioBoardService;
        private readonly IWorkflowFlags _workflowFlags;

        public PrintService(IRepository<PreHeatRanges> repository,
               ObserversList observersList,
               StateMachine<MainState, MainTrigger> stateMachine,
               IRepository<LastExecutedStatus> repositoryLastExecution,
               IHse240Peripherals ioBoardService,
               IWorkflowFlags workflowFlags)
         : base(stateMachine, repositoryLastExecution, observersList)
        {
            _repository = repository;
            _observer = observersList.GetObserver<PreHeatStatus>();
            _ioBoardService = ioBoardService;
            _workflowFlags= workflowFlags;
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
    }
}
