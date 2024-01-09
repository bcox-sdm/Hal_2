using Common.GatedEvents;

namespace Common.Events
{
    public class MonitorItemArgs : BaseArgs, IDescribe
    {
        public MonitorItemBase Item;

        public MonitorItemArgs()
        {
        }

        public MonitorItemArgs(MonitorItemBase Item)
        {
            this.Item = Item;
        }
    }
}
