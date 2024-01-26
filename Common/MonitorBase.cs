using System;
using System.Collections.Generic;
using Common.GatedEvents;

namespace Common
{
    public abstract class MonitorBase : IDescribe
    {
        public delegate void dMonitor();

        public string ControllerName;
        public string MonitorName;
        public string Message;

        public MonitorBase(string controllerName, string monitorName, string message)
        { 
            ControllerName = controllerName;
            MonitorName = monitorName;
            Message = message;
        }

        public virtual string Describe(string Preface = "")
        {
            return Preface + Message;
        }
    }
}
