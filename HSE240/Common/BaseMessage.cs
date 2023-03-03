using System;
using Common.GatedEvents;

namespace Common
{
    abstract public class BaseMessage : IDescribe
    {
        public log4net.ILog log { get; }

        public virtual void Process(IDescribe Model)
        {
            System.Diagnostics.Debug.WriteLine("Process Function");
        }

        abstract public string Describe(string preface = "");
    }
}
