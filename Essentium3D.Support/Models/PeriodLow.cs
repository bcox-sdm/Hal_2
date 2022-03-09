using System;

namespace Essentium3D.Support.Models
{
    public class PeriodLow : PeriodBase
    {
        #region Properties
        
        public override int Milliseconds { get; set; } = 10;

        #endregion Properties

        #region Constructor

        public PeriodLow(TimeSpan timeSpan) : base(timeSpan)
        {
        }

        public PeriodLow(int milliseconds) : base(milliseconds)
        {
        }

        public PeriodLow()
        {

        }

        #endregion Constructor
    }
}
