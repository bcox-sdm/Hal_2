using Common.GatedEvents;

namespace Common.Events
{
    public class MonitorItem<T> : MonitorItemBase
    {
        public int RawValue { get; private set; } = int.MaxValue;   // Force an initial value send
        public T Value { get; private set; }
        private readonly ConversionDelegate ConvertValue;           // Function to run to convert read value to internal stored value

        private readonly CreateTaskEventDelegate CreateTaskEvent;  // Function to create a TaskEvent to submit to the event processor to update all models

        public MonitorItem(string controllerName, string MonitorName, string message, ConversionDelegate convertFunc, CreateTaskEventDelegate createTaskEvent = null)
        {
            ControllerName = controllerName;
            Name = MonitorName;
            Message = message;
            ConvertValue = convertFunc;
            CreateTaskEvent = createTaskEvent;
            Update(0);
        }

        public MonitorItem(string controllerName, string MonitorName, string Port, string message, ConversionDelegate convertFunc, CreateTaskEventDelegate createTaskEvent = null)
        {
            ControllerName = controllerName;
            Name = MonitorName;
            Message = Port + message;
            ConvertValue = convertFunc;
            CreateTaskEvent = createTaskEvent;
            Update(0);
        }

        public override void Update(int value)
        {
            if (value != RawValue)
            {
                RawValue = value;
                Value = ConvertValue(RawValue);
                if (CreateTaskEvent != null)
                    CommonEvents.Processor.AddTask(CreateTaskEvent(Value));
            }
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
    }
}
