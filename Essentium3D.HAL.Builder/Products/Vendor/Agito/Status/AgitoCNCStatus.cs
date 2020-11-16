using Essentium3D.Agito.Core;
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
    public class AgitoCNCStatus : ICNCStatus
    {


        public IStatusItem FeedRate { get; internal set; }
        public IStatusItem FeedRateOverride { get; internal set; }
        public IStatusItem Progress { get; internal set; }
        public IStatusItem InMotionId { get; internal set; }

        public IStatusItem LastInBufferId { get; internal set; }

        private CNC _cnc;
        private Controller _controller;

        public AgitoCNCStatus(Controller controller)
        {
            _controller = controller;
            _cnc = controller.CNCA;
        }

        public List<AgitoStatusItem> CreateStatusList()
        {
              
            FeedRate = new AgitoStatusItem(_controller.Messenger, $"ACNC{_cnc.Id}DPosRef");
            FeedRateOverride = new AgitoStatusItem(_controller.Messenger, $"ACNC{_cnc.Id}Percents");
            InMotionId = new AgitoStatusItem(_controller.Messenger, $"ACNC{_cnc.Id}Status[9]");
            LastInBufferId = new AgitoStatusItem(_controller.Messenger, $"ACNC{_cnc.Id}Status[8]");


            List<AgitoStatusItem> statusItems = new List<AgitoStatusItem>();
            statusItems.Add(FeedRate as AgitoStatusItem);
            statusItems.Add(FeedRateOverride as AgitoStatusItem);
            statusItems.Add(InMotionId as AgitoStatusItem);
            statusItems.Add(LastInBufferId as AgitoStatusItem);
            return statusItems;
        }

        public void FormatData()
        {

        }
    }
}
