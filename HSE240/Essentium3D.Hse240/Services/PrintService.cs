using Essentium3D.Hse240.Error;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public class PrintService
    {
        private readonly IRepository<PreHeatRanges> _repository;
        public PrintService(IRepository<PreHeatRanges> repository) {
            _repository = repository;
        }
        public int PreHeat_CalculateMissingMinutes(double TargetTemperature, DateTimeOffset LastStartTime, int PreviousElapsedTime, int OpenDoorTime) {
            var PreHeatRange = _repository.All().Where(R => R.MinTemperature >= TargetTemperature && TargetTemperature <= R.MaxTemperature).FirstOrDefault(); 
            if ( PreHeatRange == null) 
                throw new EssentiumHSE240Exception(70004);

            int MissingTime = 0;

            DateTimeOffset current = DateTime.UtcNow;
            
            TimeSpan diference = current.Subtract(LastStartTime);
            int MinutesDiference = (int)diference.TotalMinutes + PreviousElapsedTime + (int)(OpenDoorTime* PreHeatRange.OpenDoorMultiplier);

            if (diference.Seconds > 0)
                MinutesDiference++;


            MissingTime =(int)PreHeatRange.PreHeatTime - MinutesDiference;

            if (MissingTime > PreHeatRange.PreHeatTime)
                MissingTime = (int)PreHeatRange.PreHeatTime;

            return MissingTime;
        }
    }
}
