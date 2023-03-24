using System;

using Common.GatedEvents;

namespace Common.Events
{
    public class EventUpdateArgs : BaseArgs, IDescribe
    {
        public DateTime TimeStamp;
        public string ModuleName;
        public string ActionDesc;
        public string EventDesc;

        public EventUpdateArgs(string ModuleName, string ActionDesc, String EventDesc = "") 
        {
            TimeStamp = DateTime.Now;
            this.ModuleName = ModuleName; 
            this.ActionDesc = ActionDesc;
            this.EventDesc = EventDesc;
        }

        public override string ToString()
        {
            return Describe();
        }

        public string Describe(string Preface = "") { return Preface + ModuleName + " " + EventDesc + " " + ActionDesc; }
    }

    public class EventArgsException : Exception
    {
        public ErrorEventArgs Args;

        public EventArgsException(ErrorEventArgs Args) : base()
        {
            this.Args = Args;
        }
    }
}
