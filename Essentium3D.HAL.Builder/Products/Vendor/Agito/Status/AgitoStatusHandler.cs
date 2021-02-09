using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{

    public class AgitoStatusHandler : IStatusHandler
    {
        public int RefreshCycle { get; set; }
        public Action OnCycleEnded { get; set; }
        public List<IToolHeadStatus> ToolHeadStatusList { get; private set; } = new List<IToolHeadStatus>();
        public ICNCStatus CNCStatus { get; private set; }
        public IBedStatus BedStatus { get; private set; }
        public IMiscStatus MiscStatus { get; private set; }

        private readonly List<AgitoToolhead> _toolHeads;
        private readonly List<Axis> _syncAxes;
        private readonly List<Messenger> _messengers;
        private CNC _cnc;
        private readonly List<Controller> _controllers;
        private readonly IProduct _product;
        private readonly Timer _Timer;
        private bool _Stopped;
        private List<IStatusItemBase> agitoStatusItems;
        List<List<IStatusItemBase>> _messengersItemsList = new List<List<IStatusItemBase>>();
        List<string> _BulkMessageList = new List<string>();


        public AgitoStatusHandler(List<Controller> controllers, List<AgitoToolhead> toolheads, List<Messenger> messengers, List<Axis> syncAxes, IProduct product)
        {
            _toolHeads = toolheads;
            _messengers = messengers;
            _controllers = controllers;
            _product = product;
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

        private void Build()
        {
            InitializeLists();
            CreateAgitoStatusItems();
            SplitListInMessengers();
            CreateBulkMessage();
        }

        private void InitializeLists()
        {
            agitoStatusItems = new List<IStatusItemBase>();
            ToolHeadStatusList = new List<IToolHeadStatus>();
            _messengersItemsList = new List<List<IStatusItemBase>>();
            
        }

        private void CreateAgitoStatusItems()
        {
            //ToolHead Status
            foreach (AgitoToolhead toolHead in _toolHeads)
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

            MiscStatus = new AgitoMiscStatus(_messengers, _product);
            agitoStatusItems.AddRange((MiscStatus as AgitoMiscStatus).CreateStatusList());
        }

        private void SplitListInMessengers()
        {
            foreach (Messenger msgr in _messengers)
            {
                _messengersItemsList.Add( agitoStatusItems.Where(items => ((IAgitoStatusItemBase)items).Messenger == msgr).ToList());
            }
        }


        private void CreateBulkMessage()
        {
            _BulkMessageList = new List<string>();
            foreach (List<IStatusItemBase> itemList in _messengersItemsList)
            {
                StringBuilder sb = new StringBuilder();
                itemList.ForEach(item => sb.Append(((IAgitoStatusItemBase)item).Message + ";"));
                _BulkMessageList.Add(sb.ToString());
            }
        }

        private void UpdateStatusItems()
        {
            try
            {
                Parallel.For(0, _messengers.Count, i =>
                {
                    string response = _messengers[i].SendBulkMessage(_BulkMessageList[i]);
                    string[] results = response.Split('>');
                    List<IStatusItemBase> items = _messengersItemsList[i];
                    for (int j = 0; j < results.Length; j++)
                    {
                        items[j].Update(int.Parse(results[j]));
                    }
                }
                );
            }
            catch(Exception ex)
            {
                Logger.WriteLine("Error on Update Status: " + ex.Message);
            }
        }



    }
}
