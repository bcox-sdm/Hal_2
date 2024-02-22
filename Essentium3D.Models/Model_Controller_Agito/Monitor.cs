using Common;
using Common.Events;
using Essentium3D.Agito.Core;
using System.Text;
using Common.GatedEvents;
using Model_Controller_Agito.Settings;

namespace Model_Controller_Agito
{
    public class Monitor : IDescribe
    {
        private Messenger Messenger;
        private MonitorSettings Settings;
        public string Name => Settings.Name;

        private List<MonitorItemBase> ItemList = new List<MonitorItemBase>();
        private List<MonitorMethod> MonitorList = new List<MonitorMethod>();

        internal Monitor(Messenger messenger, MonitorSettings Settings)
        {
            this.Messenger = messenger;
            this.Settings = Settings;

            GatedEventBase.Subscribe(CommonEvents.Terminate, TerminateHandler);
        }

        public void Add(MonitorItemBase item)
        {
            if (item.AddToMonitor(ItemList))
                ItemList.Add(item);
        }

        public void Add(MonitorMethod item)
        {
            MonitorList.Add(item);
        }

        private bool _Stopped;
        Timer SampleTimer; 
        public void Start()
        {
            CreateBulkMessage();
            if (BulkMessage != "")
            {
                _Stopped = false;
                SampleTimer = new Timer(Timer_Elapsed, null, Settings.Time, Settings.Time);
            }
        }

        public void Stop()
        {
            _Stopped = true;
            if (SampleTimer != null)
                SampleTimer.Dispose();
        }

        private void Timer_Elapsed(object sender)
        {
            if (_Stopped || !Messenger.IsConnected)
            {
                return;
            }

            //CheckAACommConnectionStatus();
            UpdateStatusItems();                                    // Update all items first
            foreach(var MonitorItem in MonitorList)                 // then check any monitoring routines
            {
                MonitorItem.Monitor();
            }
        }

        //private void CheckAACommConnectionStatus()
        //{
        //    // Note that messenger.RestartAACommServer() takes 20 seconds to execute per thread. 

        //    if (Controllers.All(t => t.IsServerRunning))
        //    {
        //        return;
        //    }

        //    Console.WriteLine($"Failed to connect to AAComServer.");

        //    var messengers = Controllers.Where(t => !t.IsServerRunning);
        //    var disconnected = true;
        //    var limit = 5;
        //    var count = 0;

        //    do
        //    {
        //        foreach (var messenger in messengers)
        //        {
        //            var failed = !messenger.RestartAACommServer();

        //            if (failed)
        //            {
        //                Console.WriteLine($"Failed to reconnect to AAComServer {messenger}.");
        //            }
        //        }

        //        disconnected = !Controllers.All(t => t.IsServerRunning);
        //    }
        //    while (disconnected && count++ < limit);
        //}

        private string BulkMessage;
        private void CreateBulkMessage()
        {
            StringBuilder sb = new StringBuilder();
            ItemList.ForEach(item => sb.Append(item.Message + ";"));
            BulkMessage = sb.ToString();
        }

        private void UpdateStatusItems()
        {
            try
            {
                string response = Messenger.SendBulkMessage(BulkMessage);
                string[] results = response.Split('>');

                for (int j = 0; j < results.Length; j++)
                {
                    ItemList[j].Update(int.Parse(results[j]));
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError("Error on Update Status: " + ex.Message);
            }
        }

        private void TerminateHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs Args)
        {
            if (!_Stopped)
            {
                Stop();
            }
        }

        public string Describe(string Preface = "")
        {
            return Preface + Settings.Name;
        }
    }
}
