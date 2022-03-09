using System;

namespace Essentium3D.Support.Models
{
    public class PeriodHigh : PeriodBase
    {
        #region Properties
        
        public override int Milliseconds { get; set; } = 5;

        #endregion Properties

        #region Constructor
        
        public PeriodHigh(TimeSpan timeSpan) : base(timeSpan)
        {
        }

        public PeriodHigh(int milliseconds) : base(milliseconds)
        {
        }

        public PeriodHigh()
        {

        }

        #endregion Constructor
    }
}
