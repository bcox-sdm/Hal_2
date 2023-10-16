using Common.GatedEvents;

namespace Common.Events
{
    public class BaseArgs : IDescribe
    {
        public void Log(string message)
        {
            Logger.WriteDebug(message);
        }

        public virtual bool Process(IDescribe Model)
        {
            System.Diagnostics.Debug.WriteLine("Process Function");
            return true;
        }

        public virtual string Describe(string preface = "") { return "BaseArgs";  }
    }
}
