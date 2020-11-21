using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{
    public class AgitoCNCStatus : ICNCStatus
    {

        public IStatusItem<bool> IsPrinting { get; private set; }
        public IStatusItem<double> FeedRate { get; private set; }
        public IStatusItem<int> FeedRateOverride { get; private set; }
        public IStatusItem<int> InMotionId { get; private set; }
        public IStatusItem<int> LastInBufferId { get; private set; }
        public IStatusItem<double> Progress => throw new NotImplementedException();
        public IStatusItem<int> FIFOInvolvedAxes { get; private set; }

        private readonly CNC _cnc;
        private readonly Controller _controller;

        public AgitoCNCStatus(Controller controller)
        {
            _controller = controller;
            _cnc = controller.CNCA;
        }

        public List<IStatusItemBase> CreateStatusList()
        {
            IsPrinting = new AgitoStatusItem<bool>(_controller.Messenger, $"ACNC{_cnc.Id}Status[10]", x => ((CNCFIFOMotionStatus)x == CNCFIFOMotionStatus.IN_MOTION ? true : false));
            FeedRate = new AgitoStatusItem<double>(_controller.Messenger, $"ACNC{_cnc.Id}DPosRef", x=> _cnc.InvolvedAxes[0].ConvertToUserUnits(x));
            FeedRateOverride = new AgitoStatusItem<int>(_controller.Messenger, $"ACNC{_cnc.Id}Percents", x => x);
            InMotionId = new AgitoStatusItem<int>(_controller.Messenger, $"ACNC{_cnc.Id}Status[9]", x=> x);
            LastInBufferId = new AgitoStatusItem<int>(_controller.Messenger, $"ACNC{_cnc.Id}Status[8]", x=> x);
            FIFOInvolvedAxes = new AgitoStatusItem<int>(_controller.Messenger, $"ACNC{_cnc.Id}Status[12]", x=> x);


            List<IStatusItemBase> statusItems = new List<IStatusItemBase>
            {
                FeedRate,
                FeedRateOverride,
                InMotionId,
                LastInBufferId,
                IsPrinting,
                FIFOInvolvedAxes
            };
            return statusItems;
        }
    }
}
