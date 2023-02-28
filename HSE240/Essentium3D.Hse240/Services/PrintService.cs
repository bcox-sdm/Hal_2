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

        public PrintService(IRepository<PreHeatRanges> repository,
               ObserversList observersList,
               StateMachine<MainState, MainTrigger> stateMachine,
               IRepository<LastExecutedStatus> repositoryLastExecution,
               IHse240Peripherals ioBoardService)
         : base(stateMachine, repositoryLastExecution, observersList)
        {
            _repository = repository;
            _observer = observersList.GetObserver<PreHeatStatus>();
            _ioBoardService = ioBoardService;
        }


        public async Task PreHeat(double? TargetTemperature, CancellationToken cancellationToken)
        {
            DateTimeOffset dateTimeOffset = DateTimeOffset.UtcNow;

            ValidateTargetTemperatureValueforPreHeat(TargetTemperature);

            int remainingTime = int.MaxValue;
            DateTimeOffset StartTime = DateTime.UtcNow;
            DateTimeOffset LastStartTime = DateTime.UtcNow;
            int PreviousElapsedTime = 0;
            List<Tuple<DateTimeOffset, DateTimeOffset?>> openDoorTimes = new List<Tuple<DateTimeOffset, DateTimeOffset?>>();
            TriggerState(MainTrigger.PREHEAT);

            remainingTime = PreHeat_CalculateMissingMinutes(TargetTemperature.Value, StartTime, PreviousElapsedTime, 0);
            bool previousDoorOpen = false;
            while (!cancellationToken.IsCancellationRequested && remainingTime > 0)
            {
                remainingTime = CalculateRemaningTime(TargetTemperature, ref StartTime, PreviousElapsedTime, openDoorTimes, ref previousDoorOpen);
                await Task.Delay(1000);
            }

            TriggerState(MainTrigger.PREHEAT_DONE);
        }

        public int CalculateRemaningTime(double? TargetTemperature, ref DateTimeOffset StartTime, int PreviousElapsedTime, List<Tuple<DateTimeOffset, DateTimeOffset?>> openDoorTimes, ref bool previousDoorOpen)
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
            remainingTime = PreHeat_CalculateMissingMinutes(TargetTemperature.Value, StartTime, PreviousElapsedTime, (int)OpenDoorTime);
            _observer.OnNext(new PreHeatStatus
            {
                RemaningTimeMinutes = remainingTime,
                StartTime = StartTime.DateTime,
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

        public int PreHeat_CalculateMissingMinutes(double TargetTemperature, DateTimeOffset LastStartTime, int PreviousElapsedTime, int OpenDoorTime) {
            var PreHeatRange = _repository.All().ToList().Where(R => R.MinTemperature <= TargetTemperature && TargetTemperature <= R.MaxTemperature).FirstOrDefault(); 
            if ( PreHeatRange == null) 
                throw new EssentiumHSE240Exception(70004);

            int MissingTime = 0;

            DateTimeOffset current = DateTime.UtcNow;
            
            TimeSpan diference = current.Subtract(LastStartTime);
            int MinutesDiference = (int)diference.TotalMinutes + PreviousElapsedTime - (int)(OpenDoorTime* PreHeatRange.OpenDoorMultiplier)- OpenDoorTime;

            if (diference.Seconds > 0)
                MinutesDiference++;


            MissingTime =(int)PreHeatRange.PreHeatTime - MinutesDiference;

            if (MissingTime > PreHeatRange.PreHeatTime)
                MissingTime = (int)PreHeatRange.PreHeatTime;

            return MissingTime;
        }
    }
}
