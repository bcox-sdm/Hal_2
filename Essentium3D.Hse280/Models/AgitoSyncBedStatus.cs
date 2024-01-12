using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Models;
using Essentium3D.Hse280.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.Hse280.Models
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

        public List<IStatusItem> CreateStatusList()
        {

            HomingStatZ2 = new AgitoStatusItem<HomingStatType>(_syncAxes[0], "HomingStat", x => (HomingStatType)x);
            HomingStatZ3 = new AgitoStatusItem<HomingStatType>(_syncAxes[1], "HomingStat", x => (HomingStatType)x);
            PositionZ2 = new AgitoStatusItem<double>(_syncAxes[0], "Pos", x => _syncAxes[0].ConvertToUserUnits(x));
            PositionZ3 = new AgitoStatusItem<double>(_syncAxes[1], "Pos", x => _syncAxes[1].ConvertToUserUnits(x));


            List<IStatusItem> statusItems = new List<IStatusItem>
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
