using Common.GatedEvents;

namespace Common.Events
{
    public class MonitorArgs : BaseArgs, IDescribe
    {
        public MonitorBase Item;

        public MonitorArgs()
        {
        }

        public MonitorArgs(MonitorBase Item)
        {
            this.Item = Item;
        }
    }
}
