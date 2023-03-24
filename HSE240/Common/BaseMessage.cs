using System;
using Common.Events;
using Common.GatedEvents;

namespace Common
{
    abstract public class BaseMessage : IDescribe
    {
        public bool Log = false;                                    // Used for debugging.  Set to true to log messages transmitted by NetMQ
        public log4net.ILog log { get { return CommonEvents.log; } }

        public virtual bool Process(IDescribe Model)
        {
            System.Diagnostics.Debug.WriteLine("Process Function");
            return true;
        }

        abstract public string Describe(string preface = "");
    }
}
