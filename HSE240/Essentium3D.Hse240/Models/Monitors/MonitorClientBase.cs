using Essentium3D.Support.Interfaces;
using System;

namespace Essentium3D.Hse240.Models
{
    public partial class Hse240
    {
        public abstract class MonitorClientBase : IMonitorClient
        {
            #region Members

            private static int _id;

            #endregion Members

            #region Properties

            public Action Callback { get; set; }
            public TimeSpan Period { get; set; }
            public Action Stop { get; set; }
            public int Id { get; } = _id++;

            #endregion Properties

            #region Constructor

            public MonitorClientBase(TimeSpan period)
            {
                Callback = new Action(() => { });
                Stop = new Action(() => { });
                Period = period;
            }

            #endregion Constructor

            #region Methods

            protected MonitorClientBase(TimeSpan period, Action callback, Action stop)
            {
                Callback = callback ?? throw new ArgumentNullException(nameof(callback));
                Stop = stop ?? throw new ArgumentNullException(nameof(stop));
                Period = period;
            }

            #endregion Methods
        }


    }

}