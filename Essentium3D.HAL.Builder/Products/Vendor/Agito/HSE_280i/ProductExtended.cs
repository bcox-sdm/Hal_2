using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Domain;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public abstract class ProductExtended : ProductExtendedBase, IProductExtended
    {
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
    }
}
