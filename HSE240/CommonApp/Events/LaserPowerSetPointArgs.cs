using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class LaserPowerSetPointArgs : BaseArgs, IDescribe
    {
        public int LaserId;                                         // which laser is targetted - zero based index
        public float SetPointValue;                                 // Actual Calibrated power on part bed in watts for laser power

        public bool ChangeCompleted;

        public LaserPowerSetPointArgs(int LaserId, float SetPointValue, bool ChangeCompleted)
        {
            this.LaserId = LaserId;
            this.SetPointValue = SetPointValue;
            this.ChangeCompleted = ChangeCompleted;
        }

        public override string Describe(string Preface = "") { return Preface + " LaserId: " + LaserId + " SetPointValue: " + SetPointValue + " ChangeCompleted: " + ChangeCompleted; }
    }
}
