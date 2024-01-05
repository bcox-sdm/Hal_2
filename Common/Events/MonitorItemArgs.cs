using Common.GatedEvents;

namespace Common.Events
{
    public class MonitorItemArgs<T> : BaseArgs, IDescribe
    {
        public bool IsPortRelated = false;
        public string ControllerName;
        public string Message;
        private readonly ConversionDelegate ConvertValue;
        private CreateTaskEventDelegate CreateTaskEvent;

        public MonitorItemArgs()
        {
        }

        public MonitorItemArgs(string ControllerName, string message, ConversionDelegate convertFunc, CreateTaskEventDelegate createTaskEvent = null)
        {
            this.ControllerName = ControllerName;
            this.Message = message;
            this.ConvertValue = convertFunc;
            this.CreateTaskEvent = createTaskEvent;
        }

        public MonitorItemArgs(string ControllerName, string port, string message, ConversionDelegate convertFunc, CreateTaskEventDelegate createTaskEvent = null)
        {
            IsPortRelated = true;
            this.ControllerName = ControllerName;
            this.Message = port + message;           // Yes, these could be concatenated outside and passed in one string
                                                // but the axes really should be defined at the controller for a single point of truth
                                                // the individual models and status items would then refer to them as an ID instead and
                                                // the controller receiving this event would look them up
            this.ConvertValue = convertFunc;
            this.CreateTaskEvent = createTaskEvent;
        }

        /// <summary>
        /// Delegate to convert value read to value stored
        /// </summary>
        /// <param name="value"></param>
        public delegate T ConversionDelegate(int value);

        /// <summary>
        /// Delegate to return a TaskEvent to publish a changed value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public delegate TaskEventBase CreateTaskEventDelegate(T value);

        public override string Describe(string Preface = "")
        {
            return Preface + "MonitorItemArgs";
        }
    }
}
