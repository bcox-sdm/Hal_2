using System;

namespace Essentium3D.Support.Models
{
    public class PeriodBase
    {
        #region Properties

        public virtual int Milliseconds { get; set; } = 0;

        #endregion Properties

        #region Constructor
        
        public PeriodBase(TimeSpan timeSpan) : this(timeSpan.Milliseconds)
        {

        }

        public PeriodBase(int milliseconds)
        {
            if (milliseconds < 0)
            {
                throw new Exception($"Milliseconds must be greater or equal to zero.");
            }

            Milliseconds = milliseconds;
        }

        public PeriodBase()
        {

        }
     
        #endregion Constructor
    }
}
