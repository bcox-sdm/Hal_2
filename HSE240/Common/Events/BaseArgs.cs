using System;

namespace Common.Events
{
    public class BaseArgs : EventArgs
    {
        public log4net.ILog log { get { return CommonEvents.log; } }
    }
}

