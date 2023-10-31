using Common;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using System.Collections.Generic;
using System.Threading;

namespace Essentium3D.Hse.Models
{
    public abstract class HseProductBase : ProductBase, IProduct
    {
        #region Properties
        public virtual string ConfigFilePath { get; }
        public string FileDirectory { get; set; }
        public string FileName { get; set; }
        public IBedMapSettings BedMapSettings { get; set; }
        public IBedMapResultSettings BedMapResults { get; set; }
        public abstract double PrintProgress { get; }
        public abstract long PrintTotalLines { get; }
        public abstract long PrintCurrentLine { get; }
        public abstract TopoState TopoEnable { get; set; }
        public abstract double DynamicZOffset { get; set; }
        public abstract double TopoDisipationDistance { get; set; }
        #endregion Properties

        #region Methods
        public abstract void AbortCalibrationRoutine();
        public abstract void BedHomeRoughTouch(double? CalibrationTemp, double? StandByTemp, CancellationToken canToken);
        public abstract void BedMapping(int toolHead, double? CalibrationTemp, double? StandByTemp, CancellationToken canToken);
        public abstract List<double> CreateBedMapDataTable(ErrorMapInputs ErrMapEncoder1, ErrorMapInputs ErrMapEncoder2, List<double> bedMapData, bool decayThirdDim = true);
        public abstract void CloseSafetyRelay();
        public abstract void OpenSafetyRelay();
        public abstract void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false);

        #endregion Methods


        #region Events

        public void Messenger103_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteError($"MessageErrorEvent_101: {error}");
            Logger.WriteError("-----------------------------");
        }

        #endregion Events
    }
}
