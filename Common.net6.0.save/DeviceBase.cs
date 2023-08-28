using System;

namespace Common
{
    public class DeviceBase
    {
        protected log4net.ILog log;

        public DeviceBase()
        {
            log = log4net.LogManager.GetLogger(this.GetType().Name);
        }
    }
}
