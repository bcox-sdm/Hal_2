using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Interfaces.Peripherals;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{
    public class AgitoStatusHandler : AgitoMonitor, IStatusHandler
    {
        public List<IToolHeadStatus> ToolHeadStatusList { get; private set; } = new List<IToolHeadStatus>();
        public ICNCStatus CNCStatus { get; private set; }
        public ISyncBedStatus SyncBedStatus { get; private set; }
        public IMiscStatus MiscStatus { get; private set; }
        public StatusParametersType Parameters { get; set; }

        private readonly List<AgitoToolhead> _toolHeads;
        private readonly List<Axis> _syncAxes;
        private CNC _cnc;
        private readonly List<Controller> _controllers;
        private readonly IProduct _product;
        
        public AgitoStatusHandler(List<Controller> controllers, List<AgitoToolhead> toolheads, List<Messenger> messengers, List<Axis> syncAxes, IProduct product, StatusParametersType statusParameters): base(messengers, statusParameters.StatusRefreshPeriod)
        {
            _toolHeads = toolheads;
            _controllers = controllers;
            _product = product;
            _syncAxes = syncAxes;
            _cnc = controllers[0].CNCA;
            Parameters = statusParameters;
            Build();
            CreateAgitoStatusItems(); 
        }

        internal void CreateAgitoStatusItems()
        {
            //ToolHead Status
            foreach (AgitoToolhead toolHead in _toolHeads)
            {
                AgitoToolHeadStatus toolHeadStatus = new AgitoToolHeadStatus(toolHead);

                ToolHeadStatusList.Add(toolHeadStatus);
                base.agitoStatusItems.AddRange(toolHeadStatus.CreateStatusList());
            }

            //CNC status
            CNCStatus = new AgitoCNCStatus(_controllers[0]);
            agitoStatusItems.AddRange((CNCStatus as AgitoCNCStatus).CreateStatusList());

            //BedStatus
            SyncBedStatus = new AgitoSyncBedStatus(_syncAxes);
            agitoStatusItems.AddRange((SyncBedStatus as AgitoSyncBedStatus).CreateStatusList());

            MiscStatus = new AgitoMiscStatus(_messengers, _product);
            agitoStatusItems.AddRange((MiscStatus as AgitoMiscStatus).CreateStatusList());
        }
    }
}
