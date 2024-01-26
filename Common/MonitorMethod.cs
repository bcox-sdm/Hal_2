using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class MonitorMethod : MonitorBase
    {
        public dMonitor Monitor;

        public MonitorMethod(string controllerName, string monitorName, string message, dMonitor monitor) : base(controllerName, monitorName, message)
        { 
            Monitor = monitor;
        }
    }
}
