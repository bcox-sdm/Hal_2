using Common.Events;
using Common.GatedEvents;
using System;

namespace CommonApp
{
    public class MonitorActionArgs : BaseArgs, IDescribe
    {
        public Action Action;

        public MonitorActionArgs()
        {
        }

        public MonitorActionArgs(Action Action)
        {
            this.Action = Action;
        }

        public override string Describe(string Preface = "")
        {
            return Preface + "MonitorAction";
        }
    }
}
