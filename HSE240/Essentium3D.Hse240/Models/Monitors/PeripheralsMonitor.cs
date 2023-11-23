using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Models
{
    public partial class Hse240
    {
        public class PeripheralsMonitor : MultiClientController
        {
            #region Constructor

            public PeripheralsMonitor(IEnumerable<IMonitorClient> clients) : base(clients)
            {

            }

            public PeripheralsMonitor(IMonitorClient client) : base(client)
            {

            }

            #endregion Constructor
        }

    }

}