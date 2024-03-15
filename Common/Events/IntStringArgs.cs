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
        public override string Describe() { return $"i:{i}, s:{s}"; }
    }
}
