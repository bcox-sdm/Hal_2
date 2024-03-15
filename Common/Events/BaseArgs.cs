using Common.GatedEvents;

namespace Common.Events
{
    public class BaseArgs : IDescribe
    {
        public virtual bool Process(IDescribe Model)
        {
            System.Diagnostics.Debug.WriteLine("Process Function");
            return true;
        }

        public virtual string Describe() { return this.GetType().Name;  }
    }
}
