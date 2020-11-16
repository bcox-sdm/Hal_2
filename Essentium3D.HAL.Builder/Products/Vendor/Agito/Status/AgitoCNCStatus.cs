using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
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
    public class AgitoCNCStatus : ICNCStatus, IAgitoStatus
    {

        public IStatusItem IsPrinting { get; internal set; }
        public IStatusItem FeedRate { get; internal set; }
        public IStatusItem FeedRateOverride { get; internal set; }
        public IStatusItem InMotionId { get; internal set; }
        public IStatusItem LastInBufferId { get; internal set; }
        public IStatusItem Progress => throw new NotImplementedException();
        public IStatusItem FIFO_Involved_Axes { get; internal set; }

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
            IsPrinting = new AgitoStatusItem(_controller.Messenger, $"ACNC{_cnc.Id}Status[10]");
            FIFO_Involved_Axes = new AgitoStatusItem(_controller.Messenger, $"ACNC{_cnc.Id}Status[12]");


            List<AgitoStatusItem> statusItems = new List<AgitoStatusItem>();
            statusItems.Add(FeedRate as AgitoStatusItem);
            statusItems.Add(FeedRateOverride as AgitoStatusItem);
            statusItems.Add(InMotionId as AgitoStatusItem);
            statusItems.Add(LastInBufferId as AgitoStatusItem);
            statusItems.Add(IsPrinting as AgitoStatusItem);
            statusItems.Add(FIFO_Involved_Axes as AgitoStatusItem);
            return statusItems;
        }

        public void FormatData()
        {
            FeedRate.Update($"{_cnc.InvolvedAxes[0].ConvertToUserUnits(int.Parse(FeedRate.Value)):00.00}");
            IsPrinting.Update($"{((CNCFIFOMotionStatus)int.Parse(IsPrinting.Value) == CNCFIFOMotionStatus.IN_MOTION? true: false)}");
        }
    }
}
