using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Essentium3D.HAL.Builder.Models
{
    public class AgitoMonitor : IMonitorHse
    {
        // IMonitor Properties
        public int RefreshCycle { get; set; }
        public Action OnCycleEnded { get; set; } = () => { };

        // Monitor variables
        private readonly Timer _Timer;
        private bool _Stopped;

        // Bulk Message variables
        internal readonly List<Messenger> _messengers;
        internal List<IStatusItemBaseHse> agitoStatusItems = new List<IStatusItemBaseHse>();
        List<List<IStatusItemBaseHse>> _messengersItemsList = new List<List<IStatusItemBaseHse>>();
        List<string> _BulkMessageList = new List<string>();

        public AgitoMonitor(List<Messenger> messengers, int refreshTime)
        {
            _messengers = messengers;
            _Timer = new Timer(refreshTime);
            _Timer.Elapsed += Timer_Elapsed;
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
            OnCycleEnded();

            _Timer.Start();

            // new Task(OnCycleEnded).Start();
        }

        internal void Build()
        {
            //CreateAgitoStatusItems();
            SplitListInMessengers();
            CreateBulkMessage();
        }

        // JJF -- Move to concrete implementation in product then remove status handler. 
        //internal abstract void CreateAgitoStatusItems();

        private void SplitListInMessengers()
        {
            _messengersItemsList = new List<List<IStatusItemBaseHse>>();

            for (int i = 0; i < _messengers.Count; i++)
            {
                _messengersItemsList.Add(agitoStatusItems.Where(items => ((IAgitoStatusItemBaseHse)items).Messenger == _messengers[i]).ToList());
            }
        }

        public void UpdateBulkMessage()
        {
            Build();
        }

        private void CreateBulkMessage()
        {
            _BulkMessageList = new List<string>();

            foreach (List<IStatusItemBaseHse> itemList in _messengersItemsList)
            {
                StringBuilder sb = new StringBuilder();
                itemList.ForEach(item => sb.Append(((IAgitoStatusItemBaseHse)item).Message + ";"));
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
                    List<IStatusItemBaseHse> items = _messengersItemsList[i];

                    for (int j = 0; j < results.Length; j++)
                    {
                        items[j].Update(int.Parse(results[j]));
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.WriteLine("Error on Update Status: " + ex.Message);
            }
        }
    }
}
