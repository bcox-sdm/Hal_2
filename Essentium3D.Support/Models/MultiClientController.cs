using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    public class MultiClientController : MonitorControllerBase
    {
        #region Members

        private List<IMonitorClient> _clients = new List<IMonitorClient>();

        #endregion Members

        #region Properties

        public IEnumerable<IMonitorClient> Clients => _clients;

        public int Count => _clients.Count;

        #endregion Properties

        #region Cosntructor

        protected MultiClientController(IEnumerable<IMonitorClient> clients) : base(clients.Min(t => t.Period))
        {
            AddClients(clients);
        }

        protected MultiClientController(IMonitorClient client) : base(client.Period)
        {
            AddClient(client);
        }

        #endregion Cosntructor

        #region Methods

        public override void Start(bool sync)
        {
            foreach (var client in _clients)
            {
                (client as MonitorClientInternal).Stopwatch.Start();
            }

            base.Start(sync);
        }

        public override void Stop(bool sync)
        {
            foreach (var client in _clients)
            {
                (client as MonitorClientInternal).Stopwatch.Reset();
            }

            base.Stop(sync);
        }

        public override void Pause(bool sync)
        {
            foreach (var client in _clients)
            {
                (client as MonitorClientInternal).Stopwatch.Stop();
            }

            base.Pause(sync);
        }

        public override void Resume(bool sync)
        {
            foreach (var client in _clients)
            {
                (client as MonitorClientInternal).Stopwatch.Start();
            }

            base.Resume(sync);
        }

        public void RemoveClient(IMonitorClient client)
        {
            var c = _clients.FirstOrDefault(t => t.Id == client.Id);

            if (c != default)
            {
                _clients.Remove(c);
            }
        }

        public void AddClients(IEnumerable<IMonitorClient> clients)
        {
            foreach (var client in clients)
            {
                AddClient(client);
            }
        }

        public void AddClient(IMonitorClient client)
        {
            if (_clients.Select(t => t.Id).Contains(client.Id))
            {
                return;
            }

            _clients.Add(new MonitorClientInternal(client));
        }

        public T GetClient<T>() where T : IMonitorClient
        {
            return (T)_clients?.Single(t => t != null && t is T);
        }

        public IEnumerable<T> GetClients<T>() where T : IMonitorClient
        {
            return _clients?.Where(t => t != null && t is T).Cast<T>();
        }

        protected sealed override void StatePolling(int interval = 0)
        {
            try
            {
                foreach (var client in _clients.Cast<MonitorClientInternal>())
                {
                    var ms = client.Stopwatch.ElapsedMilliseconds;

                    if (ms >= client.Period.TotalMilliseconds)
                    {
                        try
                        {
                            client.Callback();
                        }
                        catch (Exception ex) { }

                        client.Stopwatch.Restart();
                    }
                }
            }
            catch(Exception ex)
            {
                ;
            }
            finally
            {
                interval = (int)_clients.Min(t => t.Period).TotalMilliseconds;

                base.StatePolling(interval);
            }
        }

        protected sealed override void StateStopped()
        {
            try
            {
                foreach (var client in _clients.Cast<MonitorClientInternal>())
                {
                    try
                    {
                        client.Stop();
                    }
                    catch (Exception ex) { }

                    client.Stopwatch.Stop();
                }
            }
            finally
            {
                base.StateStopped();
            }
        }

        #endregion Methods

        #region Nested

        private class MonitorClientInternal : MonitorClientInternalBase
        {
            public Stopwatch Stopwatch { get; set; }

            public MonitorClientInternal(IMonitorClient client) : base(client.Period, client.Callback, client.Stop, client.Id)
            {
                Stopwatch = new Stopwatch();
            }

            public override bool Equals(object obj)
            {
                return base.Equals(obj);
            }

            public override string ToString()
            {
                return base.ToString();
            }

            public override int GetHashCode()
            {
                return base.GetHashCode();
            }
        }

        private class MonitorClientInternalBase : IMonitorClient
        {
            public Action Callback { get; set; }
            public Action Stop { get; set; }
            public TimeSpan Period { get; set; }
            public int Id { get; }

            public MonitorClientInternalBase(TimeSpan period, Action callback, Action stop, int id) : this(period, id)
            {
                Callback = callback ?? throw new ArgumentNullException($"Callback cannot be null");
                Stop = stop ?? throw new ArgumentNullException($"Stop action cannot be null");
            }

            private MonitorClientInternalBase(TimeSpan period, int id)
            {
                Period = period;
                Id = id;
            }
        }

        #endregion Nested
    }
}
