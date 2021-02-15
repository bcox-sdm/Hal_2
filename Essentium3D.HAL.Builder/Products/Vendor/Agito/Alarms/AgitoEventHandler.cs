using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms
{
    public class AgitoEventHandler : AgitoMonitor, IHAL_EventHandler
    {
        #region Interface Properties

        public List<IToolHeadAlarms> ToolHeadAlarmsList { get; private set; } = new List<IToolHeadAlarms>();
        public List<IControllerAlarm> ControllerAlarmList { get; private set; }
        public ISyncAxesAlarms SyncAxesAlarms { get; private set; }
        public IPeripheralsAlarms PeripheralsAlarms { get; private set; }
        public EventParametersType Configuration { get; set; }
        public HSE_Events Events { get; private set; }

        #endregion

        // Product variables
        private readonly List<AgitoToolhead> _toolHeads;
        private readonly List<Axis> _syncAxes;
        private CNC _cnc;
        private readonly List<Controller> _controllers;
        private readonly IProduct _product;

        public event EventHandler<string> NonCriticalEvent;
        public event EventHandler<string> CriticalEvent;

        public AgitoEventHandler(List<Controller> controllers, List<AgitoToolhead> toolheads, List<Messenger> messengers, List<Axis> syncAxes, IProduct product, EventParametersType configuration): base(messengers, configuration.EventRefreshPeriod)
        {
            Configuration = configuration;
            _toolHeads = toolheads;
            _controllers = controllers;
            _product = product;
            _syncAxes = syncAxes;
            _cnc = controllers[0].CNCA;
        }

        internal override void InitializeLists()
        {
            ToolHeadAlarmsList = new List<IToolHeadAlarms>();
            ControllerAlarmList = new List<IControllerAlarm>();
            base.InitializeLists();

        }

        internal override void CreateAgitoStatusItems()
        {
            // ToolHead Alarms
            foreach (AgitoToolhead toolHead in _toolHeads)
            {
                AgitoToolHeadAlarms toolHeadAlarms = new AgitoToolHeadAlarms(toolHead);

                ToolHeadAlarmsList.Add(toolHeadAlarms);
                agitoStatusItems.AddRange(toolHeadAlarms.CreateStatusList());

            }
            // Controller Alarms
            foreach (Controller controller in _controllers)
            {
                AgitoControllerAlarms controllerAlarm = new AgitoControllerAlarms(controller);
                agitoStatusItems.AddRange(controllerAlarm.CreateStatusList());
            }

            // Sync Axes Alarms
            SyncAxesAlarms = new AgitoSyncAxesAlarms(_syncAxes);
            agitoStatusItems.AddRange((SyncAxesAlarms as AgitoSyncAxesAlarms).CreateStatusList());

            PeripheralsAlarms = new AgitoPeripheralsAlarms(_product);
            agitoStatusItems.AddRange((PeripheralsAlarms as AgitoPeripheralsAlarms).CreateStatusList());


        }

        public string ReportVendorSpecificError()
        {
            throw new NotImplementedException();
        }

        public void ClearLatchedErrors()
        {
            throw new NotImplementedException();
        }
    }
}
