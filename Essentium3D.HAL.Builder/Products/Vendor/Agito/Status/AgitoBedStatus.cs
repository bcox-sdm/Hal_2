using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using MathNet.Numerics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{
    public class AgitoBedStatus : IBedStatus, IAgitoStatus
    {

        public IStatusItem IsSynchronized { get; internal set; }
        public IStatusItem HomingStatZ3 { get; internal set; }
        public IStatusItem HomingStatZ2 { get; internal set; }
        public IStatusItem PositionZ3 { get; internal set; }
        public IStatusItem PositionZ2 { get; internal set; }
                                      
        private List<Axis> _syncAxes;
        private Messenger _messenger;

        public AgitoBedStatus(List<Axis> syncAxes, Messenger messenger)
        {
            _syncAxes = syncAxes;
            _messenger = messenger;
        }

        public List<AgitoStatusItem> CreateStatusList()
        {

            IsSynchronized = new AgitoStatusItem(_messenger, Controller2_Registers.AXES_SYNCHRONIZE_Z);
            HomingStatZ2 = new AgitoStatusItem(_syncAxes[0], "HomingStat");
            HomingStatZ3 = new AgitoStatusItem(_syncAxes[1], "HomingStat");
            PositionZ2 = new AgitoStatusItem(_syncAxes[0], "Pos");
            PositionZ3 = new AgitoStatusItem(_syncAxes[1], "Pos");


            List<AgitoStatusItem> statusItems = new List<AgitoStatusItem>();
            statusItems.Add(IsSynchronized as AgitoStatusItem);
            statusItems.Add(HomingStatZ3 as AgitoStatusItem);
            statusItems.Add(HomingStatZ2 as AgitoStatusItem);
            statusItems.Add(PositionZ3 as AgitoStatusItem);
            statusItems.Add(PositionZ2 as AgitoStatusItem);
            return statusItems;
        }

        public void FormatData()
        {
            IsSynchronized.Update($"{(int.Parse(IsSynchronized.Value) == 1 ? true : false)}");
            HomingStatZ2.Update($"{(HomingStatType)int.Parse(HomingStatZ2.Value)}");
            HomingStatZ3.Update($"{(HomingStatType)int.Parse(HomingStatZ3.Value)}");
            PositionZ2.Update($"{_syncAxes[0].ConvertToUserUnits(int.Parse(PositionZ2.Value)):00.00}");
            PositionZ3.Update($"{_syncAxes[1].ConvertToUserUnits(int.Parse(PositionZ3.Value)):00.00}");
        }
    }
}
