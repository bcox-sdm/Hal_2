using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces;
using Essentium3D.HAL.Builder.Models;
using System;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    public abstract class AgitoCNCStatusBase : ICNCStatusHse
    {

        public IStatusItemHse<bool> IsPrinting { get; private set; }
        public IStatusItemHse<double> FeedRate { get; private set; }
        public IStatusItemHse<int> FeedRateOverride { get; private set; }
        public IStatusItemHse<int> InMotionId { get; private set; }
        public IStatusItemHse<int> LastInBufferId { get; private set; }
        public IStatusItemHse<double> Progress => throw new NotImplementedException();
        public IStatusItemHse<int> FIFOInvolvedAxes { get; private set; }

        private readonly CNC _cnc;
        private readonly Controller _controller;

        public AgitoCNCStatusBase(Controller controller)
        {
            _controller = controller;
            _cnc = controller.CNCA;
        }

        public List<IStatusItemBaseHse> CreateStatusList()
        {
            IsPrinting = new AgitoStatusItem<bool>(_controller.Messenger, $"ACNC{_cnc.Id}Status[10]", x => (CNCFIFOMotionStatus)x == CNCFIFOMotionStatus.IN_MOTION ? true : false);
            FeedRate = new AgitoStatusItem<double>(_controller.Messenger, $"ACNC{_cnc.Id}DPosRef", x => _cnc.InvolvedAxes[0].ConvertToUserUnits(x));
            FeedRateOverride = new AgitoStatusItem<int>(_controller.Messenger, $"ACNC{_cnc.Id}Percents", x => x);
            InMotionId = new AgitoStatusItem<int>(_controller.Messenger, $"ACNC{_cnc.Id}Status[9]", x => x);
            LastInBufferId = new AgitoStatusItem<int>(_controller.Messenger, $"ACNC{_cnc.Id}Status[8]", x => x);
            FIFOInvolvedAxes = new AgitoStatusItem<int>(_controller.Messenger, $"ACNC{_cnc.Id}Status[12]", x => x);


            List<IStatusItemBaseHse> statusItems = new List<IStatusItemBaseHse>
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
