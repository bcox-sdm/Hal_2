using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class LaserPowerStateArgs : BaseArgs, IDescribe
    {
        public int LaserId;             // zero-based index of the target laser/scanner system
        public bool PowerOn;
        public bool ChangeCompleted;

        public LaserPowerStateArgs(int LaserId, bool PowerOn, bool ChangeCompleted)
        {
            this.LaserId = LaserId;
            this.PowerOn = PowerOn;
            this.ChangeCompleted = ChangeCompleted;
        }

        public string Describe(string Preface = "") { return Preface + " LaserId: " + LaserId + " PowerOn: " + PowerOn + " ChangeCompleted: " + ChangeCompleted; }
    }

}
