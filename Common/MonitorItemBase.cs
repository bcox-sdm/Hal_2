using System.Collections.Generic;
using Common.GatedEvents;

namespace Common
{
    public abstract class MonitorItemBase : MonitorBase, IDescribe
    {
        public int RawValue { get; protected set; } = int.MaxValue; // Force an initial value send

        public MonitorItemBase(string controllerName, string monitorName, string message) : base(controllerName, monitorName, message)
        { }

        public virtual bool AddToMonitor(List<MonitorItemBase> itemList)
        {
            return true;
        }

        public abstract void Update(int value);
    }
}
