using Common.GatedEvents;
using System;
using System.Collections.Generic;

namespace Common.Events
{
    public class BridgeInfoArgs : BaseArgs, IDescribe
    {
        public string Name;
        public Type EventsEnum;
        public List<Type> EventsContainers;

        public BridgeInfoArgs(string Name, List<Type> EventsContainers, Type EventsEnum)
        {
            this.Name = Name;
            this.EventsContainers = EventsContainers;
            this.EventsEnum = EventsEnum;
        }

        public override string Describe(string Preface = "")
        {
            return $"{Preface}BridgeInfo: {Name}";
        }
    }
}
