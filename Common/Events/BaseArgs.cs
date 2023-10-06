using System;
using Common.GatedEvents;

namespace Common.Events
{
    public class BaseArgs : IDescribe
    {
        public bool Log = false;                                    // Used for debugging.  Set to true to log messages transmitted by NetMQ
        public log4net.ILog log { get { return CommonEvents.log; } }

        public virtual bool Process(IDescribe Model)
        {
            System.Diagnostics.Debug.WriteLine("Process Function");
            return true;
        }

        public virtual string Describe(string preface = "") { return "BaseArgs";  }
    }
}
