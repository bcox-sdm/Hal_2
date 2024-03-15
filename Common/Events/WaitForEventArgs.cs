using System.Threading;

namespace Common.Events
{
    public class WaitForEventArgs : BaseArgs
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

        /// <summary>
        /// return a string describing this model
        /// </summary>
        /// <returns></returns>
        public override string Describe() { return "WaitForEventArgs"; }

        #endregion
    }
}
