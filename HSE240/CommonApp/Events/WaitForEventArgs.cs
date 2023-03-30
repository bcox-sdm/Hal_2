using Common.Events;
using Common.GatedEvents;
using System.Threading;

namespace CommonApp
{
    public class WaitForEventArgs : IDescribe
    {
        public AutoResetEvent AutoResetEvent;

        public WaitForEventArgs(AutoResetEvent autoResetEvent = null)
        {
            if (autoResetEvent == null)
                AutoResetEvent = new AutoResetEvent(false);
            else
                AutoResetEvent = autoResetEvent;
        }

        #region IDescribe
        public log4net.ILog log { get { return CommonEvents.log; } }

        /// <summary>
        /// return a string describing this model
        /// </summary>
        /// <param name="Preface"></param>
        /// <returns></returns>
        public string Describe(string Preface = "") { return $"{Preface} WaitForEventArgs"; }

        #endregion
    }
}
