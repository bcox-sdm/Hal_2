using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class IntBoolArgs : BaseArgs, IDescribe
    {
        public int LaserId;             // zero based index of which laser/scanner system to target
        public bool b;
        public bool ChangeCompleted;

        public IntBoolArgs(int LaserId, bool b, bool ChangeCompleted = false) : base()
        {
            this.LaserId = LaserId;
            this.b = b;
            this.ChangeCompleted = ChangeCompleted;
        }

        public string Describe(string Preface = "") { return Preface + " LaserId: " + LaserId + " bool : " + b + ", ChangeCompleted:" + ChangeCompleted; }
    }
}
