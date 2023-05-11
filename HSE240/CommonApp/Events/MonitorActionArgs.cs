using System;

using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public delegate void MonitorAction();
    public class MonitorActionArgs : BaseArgs, IDescribe
    {
        public MonitorAction Action;

        public MonitorActionArgs()
        {
        }

        public MonitorActionArgs(MonitorAction Action)
        {
            this.Action = Action;
        }

        public override string Describe(string Preface = "")
        {
            return Preface + "MonitorAction";
        }
    }
}
