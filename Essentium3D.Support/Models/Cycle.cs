
namespace Essentium3D.Support.Models
{
    public class Cycle
    {
        #region Properties

        public virtual int MaxCount { get; set; } = int.MaxValue;
        public virtual string Name { get; set; } = "Cycle (i)";
        public virtual PeriodHigh High { get; set; }
        public virtual PeriodLow Low { get; set; }

        #endregion Properties

        #region Constructor

        public Cycle(PeriodHigh periodHigh, PeriodLow periodLow, int maxCount = int.MaxValue, string name = null)
        {
            MaxCount = maxCount;
            High = periodHigh;
            Low = periodLow;
        }

        public Cycle()
        {

        }

        #endregion Constructor
    }
}
