using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class LaserResetArgs : BaseArgs, IDescribe
    {
        public int LaserId;                 // zero-based index of the target laser/scanner system
        public bool ChangeCompleted;

        public LaserResetArgs(int LaserId, bool ChangeCompleted)
        {
            this.LaserId = LaserId;
            this.ChangeCompleted = ChangeCompleted;
        }

        public string Describe(string Preface = "") { return Preface + " LaserId: " + LaserId + " ChangeCompleted: " + ChangeCompleted; }
    }
}
