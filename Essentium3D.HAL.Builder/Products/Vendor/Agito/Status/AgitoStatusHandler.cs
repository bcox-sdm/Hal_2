using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Features;
using Essentium3D.Agito.Domain.Parameters;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Framework.ModelLibrary.Printer.Client;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;

using System.Timers;


namespace Essentium3D.HAL.Builder.Products.HSE_Components
{

    public class AgitoStatusHandler : IStatusHandler
    {
        public int RefreshCycle { get; set; }
        public Action OnCycleEnded { get; set; }
        public List<IToolHeadStatus> ToolHeadStatusList { get; internal set; } = new List<IToolHeadStatus>();
        public ICNCStatus CNCStatus { get; internal set; }
        public IBedStatus BedStatus { get; internal set; }

        private List<ToolHead> _toolHeads;
        private List<Axis> _syncAxes;
        private List<Messenger> _messengers;
        private CNC _cnc;
        private List<Controller> _controllers;
        private readonly Timer _Timer;
        private bool _Stopped;
        private List<AgitoStatusItem> agitoStatusItems;
        List<List<AgitoStatusItem>> _messengersItemsList = new List<List<AgitoStatusItem>>();
        List<string> _BulkMessageList = new List<string>();


        public AgitoStatusHandler(List<Controller> controllers, List<ToolHead> toolheads, List<Messenger> messengers, List<Axis> syncAxes)
        {
            _toolHeads = toolheads;
            _messengers = messengers;
            _controllers = controllers;
            _syncAxes = syncAxes;
            _cnc = controllers[0].CNCA;
            _Timer = new Timer(controllers[0].DefaultConfiguration.AllStatRefreshPeriod);
            _Timer.Elapsed += Timer_Elapsed;
            Build();
        }

        public void Start()
        {
            _Stopped = false;
            _Timer.Start();
        }

        public void Stop()
        {
            _Stopped = true;
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            _Timer.Stop();
            if (_Stopped || _messengers.Any(m => !m.IsConnected))
                return;


            UpdateStatusItems();

            _Timer.Start();

           // new Task(OnCycleEnded).Start();
        }

        public void Build()
        {
            InitializeLists();
            CreateAgitoStatusItems();
            SplitListInMessengers();
            CreateBulkMessage();
        }

        private void InitializeLists()
        {
            agitoStatusItems = new List<AgitoStatusItem>();
            ToolHeadStatusList = new List<IToolHeadStatus>();
            _messengersItemsList = new List<List<AgitoStatusItem>>();
            
        }

        private void CreateAgitoStatusItems()
        {
            //ToolHead Status
            foreach (ToolHead toolHead in _toolHeads)
            {
                AgitoToolHeadStatus toolHeadStatus = new AgitoToolHeadStatus(toolHead);

                ToolHeadStatusList.Add(toolHeadStatus);
                agitoStatusItems.AddRange(toolHeadStatus.CreateStatusList());

            }
            //CNC status
            CNCStatus = new AgitoCNCStatus(_controllers[0]);
            agitoStatusItems.AddRange((CNCStatus as AgitoCNCStatus).CreateStatusList());

            //BedStatus
            BedStatus = new AgitoBedStatus(_syncAxes, _messengers[1]);
            agitoStatusItems.AddRange((BedStatus as AgitoBedStatus).CreateStatusList());
        }

        private void SplitListInMessengers()
        {
            
            foreach (Messenger msgr in _messengers)
            {
                _messengersItemsList.Add( agitoStatusItems.Where(items => items.Messenger == msgr).ToList());
            }
        }


        private void CreateBulkMessage()
        {
            _BulkMessageList = new List<string>();
            foreach (List<AgitoStatusItem> itemList in _messengersItemsList)
            {
                StringBuilder sb = new StringBuilder();
                itemList.ForEach(item => sb.Append(item.Message + ";"));
                _BulkMessageList.Add(sb.ToString());
            }
        }

        private void UpdateStatusItems()
        {
            try
            {
                Parallel.For(0, _messengers.Count(), i =>
                {
                    string response = _messengers[i].SendBulkMessage(_BulkMessageList[i]);
                    string[] results = response.Split('>');
                    var items = _messengersItemsList[i];
                    for (int j = 0; j < results.Count(); j++)
                    {
                        items[j].Value = results[j];
                    }
                }
                );
                Parallel.ForEach(ToolHeadStatusList, th => (th as IAgitoStatus).FormatData());
                (CNCStatus as IAgitoStatus).FormatData();
                (BedStatus as IAgitoStatus).FormatData();

                //ToolHeadStatusList.ForEach(th => th.FormatData());
            }
            catch(Exception ex)
            {
                Logger.WriteLine("Error on Update Status: " + ex.Message);
            }
        }



    }
}
