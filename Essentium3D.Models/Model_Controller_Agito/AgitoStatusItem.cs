using Common.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Core;

namespace Model_Controller_Agito
{
    public class AgitoStatusItem<T> 
    {
        public Messenger Messenger { get; private set; }
        public string Message { get; private set; }
        public int RawValue { get; private set; } = int.MaxValue;   // Force an initial value send
        public T Value { get; private set; }
        public string Name { get; internal set; }

        public AgitoStatusItem(Messenger msgr, string message, ConversionDelegate convertFunc, CreateTaskEventDelegate createTaskEvent = null)
        {
            Messenger = msgr;
            Message = message;
            ConvertValue = convertFunc;
            CreateTaskEvent = createTaskEvent;
            Update(0);
        }

        public void Update(int value)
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
        /// Delegate to call the conversion 
        /// </summary>
        /// <param name="value"></param>
        public delegate T ConversionDelegate(int value);

        /// <summary>
        /// Delegate function that could be Async or sync depending of the property SyncMode
        /// </summary>
        private readonly ConversionDelegate ConvertValue;

        public delegate TaskEventBase CreateTaskEventDelegate(T value);

        private CreateTaskEventDelegate CreateTaskEvent;

    }
}
