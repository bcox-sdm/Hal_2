using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class LaserPositionArgs : BaseArgs, IDescribe
    {
        public int LaserId; // which laser is targetted - zero based index
        public int XVal;
        public int YVal;
        public int ZVal;

        public LaserPositionArgs(int LaserId, int XVal, int YVal, int ZVal = -1)
        {
            this.LaserId = LaserId;
            this.XVal = XVal;
            this.YVal = YVal;
            this.ZVal = ZVal;
        }

        public string Describe(string Preface = "") { return Preface + " LaserId: " + LaserId + " XVal= " + XVal + " YVal= " + YVal + " ZVal= " + ZVal; }
    }
}
