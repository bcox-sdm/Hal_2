using System;
using System.Collections.Generic;
using Common.GatedEvents;

namespace Common
{
    public abstract class MonitorItemBase : IDescribe
    {
        public string ControllerName;
        public string Name;
        public string Message;

        public virtual bool AddToMonitor(List<MonitorItemBase> itemList)
        {
            return true;
        }

        public abstract void Update(int value);

        public string Describe(string Preface = "")
        {
            return Preface + "MonitorItemArgs";
        }
    }
}
