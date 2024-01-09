using Common.GatedEvents;

namespace Common.Events
{
    public abstract class MonitorItemBase : IDescribe
    {
        public string ControllerName;
        public string Name;
        public string Message;

        public abstract void Update(int value);

        public string Describe(string Preface = "")
        {
            return Preface + "MonitorItemArgs";
        }
    }
}
