using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class IntIntBoolArgs : BaseArgs, IDescribe
    {
        public int ScannerId;             // zero based index of which laser/scanner system to target
        public int j;
        public bool ChangeCompleted;

        public IntIntBoolArgs(int ScannerId, int j, bool ChangeCompleted = false) : base()
        {
            this.ScannerId = ScannerId;
            this.j = j;
            this.ChangeCompleted = ChangeCompleted;
        }

        public string Describe(string Preface = "") { return Preface + " ScannerId: " + ScannerId + " j : " + j + ", ChangeCompleted:" + ChangeCompleted; }
    }
}
