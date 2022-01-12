using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.Agito.Domain.Utilities;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public abstract class ProductExtended : ProductBase, IProductExtended
    {
        #region Properties

        public string FileDirectory { get; set; }
        public string FileName { get; set; }
        public BedMappingParametersType BedMappingParameters { get; set; }
        public BedMapResultsType BedMapResults { get; set; }

        public abstract double PrintProgress { get; }
        public abstract TopoState TopoEnable { get; set; }
        public abstract double DynamicZOffset { get; set; }
        public abstract double TopoDisipationDistance { get; set; }

        public abstract void AbortCalibrationRoutine();
        public abstract void BedHomeRoughTouch();
        public abstract void BedMapping(int toolHead = 0);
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
