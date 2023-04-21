using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class LaserCurrentPowerArgs : BaseArgs
    {
        public int LaserId;             // zero-based index of which laser/scanner system to target
        public float CurrentPowerWatts;

        public LaserCurrentPowerArgs(int LaserId, float CurrentPowerWatts)
        {
            this.LaserId = LaserId;
            this.CurrentPowerWatts = CurrentPowerWatts;
        }

        public override string Describe(string Preface = "") { return Preface + " LaserId: " + LaserId + " CurrentPowerWatts: " + CurrentPowerWatts; }
    }
}
