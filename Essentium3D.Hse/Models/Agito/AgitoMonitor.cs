using Essentium3D.Agito.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse.Interfaces.Monitors;
using CommonNet6.Interfaces;

namespace Essentium3D.Hse.Models
{
    public class AgitoMonitor : IMonitor
    {
        // IMonitor Properties
        public int RefreshTime { get; set; }                        // milliseconds

        public event Action OnCycleEnded;

        // Monitor variables
        private readonly Timer _Timer;
        private bool _Stopped;

        // Bulk Message variables
        public readonly List<Messenger> _messengers;
        public List<IStatusItem> agitoStatusItems = new List<IStatusItem>();
        List<List<IStatusItem>> _messengersItemsList = new List<List<IStatusItem>>();
        List<string> _BulkMessageList = new List<string>();

        public AgitoMonitor(List<Messenger> messengers, int refreshTime)
        {
            _messengers = messengers;
            RefreshTime = refreshTime;
            _Timer = new Timer(RefreshTime);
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
            {
                return;
            }

            //CheckAACommConnectionStatus();
            UpdateStatusItems();
            if (OnCycleEnded != null)
                OnCycleEnded();

            _Timer.Start();

            // new Task(OnCycleEnded).Start();
        }

        private void CheckAACommConnectionStatus()
        {
            // Note that messenger.RestartAACommServer() takes 20 seconds to execute per thread. 

            if (_messengers.All(t => t.IsServerRunning))
            {
                return;
            }

            Console.WriteLine($"Failed to connect to AAComServer.");

            var messengers = _messengers.Where(t => !t.IsServerRunning);
            var disconnected = true;
            var limit = 5;
            var count = 0;

            do
            {
                foreach (var messenger in messengers)
                {
                    var failed = !messenger.RestartAACommServer();

                    if (failed)
                    {
                        Console.WriteLine($"Failed to reconnect to AAComServer {messenger}.");
                    }
                }

                disconnected = !_messengers.All(t => t.IsServerRunning);
            }
            while (disconnected && count++ < limit);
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
            _messengersItemsList = new List<List<IStatusItem>>();

            for (int i = 0; i < _messengers.Count; i++)
            {
                _messengersItemsList.Add(agitoStatusItems.Where(items => ((IAgitoStatusItem)items).Messenger == _messengers[i]).ToList());
            }
        }

        public void UpdateBulkMessage()
        {
            Build();
        }

        private void CreateBulkMessage()
        {
            _BulkMessageList = new List<string>();

            foreach (List<IStatusItem> itemList in _messengersItemsList)
            {
                StringBuilder sb = new StringBuilder();
                itemList.ForEach(item => sb.Append(((IAgitoStatusItem)item).Message + ";"));
                _BulkMessageList.Add(sb.ToString());
            }
        }

        private void UpdateStatusItems()
        {
            Parallel.For(0, _messengers.Count, i =>
            {
                int j = -1;                                         // if -1 below, it didn't get a good reponse
                string response = "";
                try
                {
                    response = _messengers[i].SendBulkMessage(_BulkMessageList[i]);
                    string[] results = response.Split('>');
                    List<IStatusItem> items = _messengersItemsList[i];

                    for (j = 0; j < results.Length; j++)
                    {
                        items[j].Update(int.Parse(results[j]));
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteError($"Error on Update Status: {j}");
                    Logger.WriteError(_BulkMessageList[i]);
                    Logger.WriteError(response);
                    Logger.WriteError($"{ex.Message}----");
                }
            });
        }
    }
}
