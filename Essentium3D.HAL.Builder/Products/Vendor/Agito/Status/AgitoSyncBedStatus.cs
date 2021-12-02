using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.HAL.Builder.Interfaces;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Interfaces.Peripherals;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{
    public class AgitoSyncBedStatus : ISyncBedStatus
    {

        public IStatusItem<HomingStatType> HomingStatZ3 { get; private set; }
        public IStatusItem<HomingStatType> HomingStatZ2 { get; private set; }
        public IStatusItem<double> PositionZ3 { get; private set; }
        public IStatusItem<double> PositionZ2 { get; private set; }
                                      
        private readonly List<Axis> _syncAxes;

        public AgitoSyncBedStatus(List<Axis> syncAxes)
        { 
            _syncAxes = syncAxes;
        }

        public List<IStatusItemBase> CreateStatusList()
        {

            HomingStatZ2 = new AgitoStatusItem<HomingStatType>(_syncAxes[0], "HomingStat", x=> (HomingStatType)x);
            HomingStatZ3 = new AgitoStatusItem<HomingStatType>(_syncAxes[1], "HomingStat", x=> (HomingStatType)x);
            PositionZ2 = new AgitoStatusItem<double>(_syncAxes[0], "Pos", x=> _syncAxes[0].ConvertToUserUnits(x));
            PositionZ3 = new AgitoStatusItem<double>(_syncAxes[1], "Pos", x=> _syncAxes[1].ConvertToUserUnits(x));


            List<IStatusItemBase> statusItems = new List<IStatusItemBase>
            {
                HomingStatZ3,
                HomingStatZ2,
                PositionZ3,
                PositionZ2
            };
            return statusItems;
        }

    }
}
