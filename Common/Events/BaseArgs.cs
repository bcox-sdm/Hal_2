using Common.GatedEvents;

namespace Common.Events
{
    public class BaseArgs : IDescribe
    {
        public uint SequenceNo;

        public virtual bool Process(IDescribe Model)
        {
            System.Diagnostics.Debug.WriteLine("Process Function");
            return true;
        }

        public virtual string Describe(string preface = "") { return this.GetType().Name;  }
    }
}
