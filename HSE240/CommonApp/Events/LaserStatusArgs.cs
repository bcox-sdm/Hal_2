using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class LaserStatusArgs : BaseArgs, IDescribe
    {
        public enum eLaserStatus { On, Off, WarmingUp, Standby }

        public int LaserId;                 // zero-based index of the target laser system
        public eLaserStatus LaserStatus;
        public bool ChangeCompleted;

        public LaserStatusArgs(int LaserId, eLaserStatus LaserStatus, bool ChangeCompleted)
        {
            this.LaserId = LaserId;
            this.LaserStatus = LaserStatus;
            this.ChangeCompleted = ChangeCompleted;
        }

        public string Describe(string Preface = "") { return Preface + " LaserId: " + LaserId + " LaserStatus: " + LaserStatus + " ChangeCompleted: " + ChangeCompleted; }
    }
}
