using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{
    public class AgitoBedStatus : IBedStatus
    {

        public IStatusItem<bool> IsSynchronized { get; internal set; }
        public IStatusItem<HomingStatType> HomingStatZ3 { get; internal set; }
        public IStatusItem<HomingStatType> HomingStatZ2 { get; internal set; }
        public IStatusItem<double> PositionZ3 { get; internal set; }
        public IStatusItem<double> PositionZ2 { get; internal set; }
                                      
        private readonly List<Axis> _syncAxes;
        private readonly Messenger _messenger;

        public AgitoBedStatus(List<Axis> syncAxes, Messenger messenger)
        {
            _syncAxes = syncAxes;
            _messenger = messenger;
        }

        public List<IStatusItemBase> CreateStatusList()
        {

            IsSynchronized = new AgitoStatusItem<bool>(_messenger, Controller2_Registers.AXES_SYNCHRONIZE_Z, x=> (x == 1 ? true : false));
            HomingStatZ2 = new AgitoStatusItem<HomingStatType>(_syncAxes[0], "HomingStat", x=> (HomingStatType)x);
            HomingStatZ3 = new AgitoStatusItem<HomingStatType>(_syncAxes[1], "HomingStat", x=> (HomingStatType)x);
            PositionZ2 = new AgitoStatusItem<double>(_syncAxes[0], "Pos", x=> _syncAxes[0].ConvertToUserUnits(x));
            PositionZ3 = new AgitoStatusItem<double>(_syncAxes[1], "Pos", x=> _syncAxes[1].ConvertToUserUnits(x));


            List<IStatusItemBase> statusItems = new List<IStatusItemBase>
            {
                IsSynchronized,
                HomingStatZ3,
                HomingStatZ2,
                PositionZ3,
                PositionZ2
            };
            return statusItems;
        }

    }
}
