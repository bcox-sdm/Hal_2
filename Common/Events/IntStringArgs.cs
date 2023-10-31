namespace Common.Events
{
    public class IntStringArgs : BaseArgs
    {
        public int i;
        public string s;
        public IntStringArgs(int i, string s) 
        {
            this.i = i;
            this.s = s;
        }
        public override string Describe(string preface = "") { return $"{preface}BaseArgs, i:{i}, s:{s}"; }
    }
}
