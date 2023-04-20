using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class IntStringStringArgs : BaseArgs, IDescribe
    {
        public int i;
        public string s1;
        public string s2;

        public IntStringStringArgs(int i, string s1, string s2) : base()
        {
            this.i = i;
            this.s1 = s1;
            this.s2 = s2;
        }

        public string Describe(string Preface = "") { return Preface + " int: " + i + " s1 : " + s1 + ", s2:" + s2; }
    }
}
