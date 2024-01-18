using System;
using System.Collections.Generic;
using Common.GatedEvents;

namespace Common
{
    public abstract class MonitorItemBase : IDescribe
    {
        public string ControllerName;
        public string MonitorName;
        public string Message;
        public int RawValue { get; protected set; } = int.MaxValue; // Force an initial value send

        public virtual bool AddToMonitor(List<MonitorItemBase> itemList)
        {
            return true;
        }

        public abstract void Update(int value);

        public virtual string Describe(string Preface = "")
        {
            return Preface + Message;
        }
    }
}
