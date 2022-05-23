using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Models
{
    public abstract class HseProduct : ProductBase, IProduct
    {
        #region Properties

        public string FileDirectory { get; set; }
        public string FileName { get; set; }
        public IBedMapSettingsHse BedMapSettings { get; set; }
        public IBedMapResultSettingsHse BedMapResults { get; set; }
        public abstract double PrintProgress { get; }
        public abstract TopoStateHse TopoEnable { get; set; }
        public abstract double DynamicZOffset { get; set; }
        public abstract double TopoDisipationDistance { get; set; }

        public abstract void AbortCalibrationRoutine();
        public abstract void BedHomeRoughTouch();
        public abstract void BedMapping(int toolHead = 0);
        public abstract List<double> CreateBedMapDataTable(ErrorMapInputs ErrMapEncoder1, ErrorMapInputs ErrMapEncoder2, List<double> bedMapData, bool decayThirdDim = true);
        public abstract void CloseSafetyRelay();
        public abstract void OpenLatestDataLog();
        public abstract void OpenSafetyRelay();
        public abstract void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false);
        public abstract void StartDataLogging();
        public abstract void StopDataLogging();

        #endregion Properties

        #region Events

        public void Messenger103_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent_101: {error}");
            Logger.WriteLine("-----------------------------");
        }

        #endregion Events
    }
}
