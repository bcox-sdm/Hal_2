using Essentium3D.Agito.Core;
using Common.Events;
using Common.GatedEvents;
using System.Collections.Generic;
using Essentium3D.Hse.Interfaces.Monitors;
using CommonNet6.Interfaces;

namespace Essentium3D.Hse.Models
{
    public class AgitoStatusItem<T> : IStatusItem<T>, IAgitoStatusItem
    {
        public Messenger Messenger { get; private set; }
        public string Message { get; private set; }
        public int RawValue { get; private set; } = int.MaxValue;   // Force an initial value send
        public T Value { get; private set; }
        public string Name { get; set; } = null;

        public AgitoStatusItem(Messenger msgr, string message, ConversionDelegate convertFunc, CreateTaskEventDelegate createTaskEvent = null)
        {
            Messenger = msgr;
            Message = message;
            ConvertValue = convertFunc;
            CreateTaskEvent = createTaskEvent;
            Update(0);
        }

        public AgitoStatusItem(IOModule IOSource, string mnemonic, ConversionDelegate convertFunc, CreateTaskEventDelegate createTaskEvent = null)
        {
            Messenger = IOSource.Messenger;
            Message = IOSource.PortIdChar + mnemonic;
            ConvertValue = convertFunc;
            CreateTaskEvent = createTaskEvent;
            Update(0);
        }

        public void Update(int value)
        {
            if (value != RawValue)
            {
                RawValue = value;
                T NewValue = ConvertValue(RawValue);
                if (!EqualityComparer<T>.Default.Equals(NewValue, Value))
                {
                    Value = NewValue;
                    if (CreateTaskEvent != null)
                        CommonEvents.Processor.AddTask(CreateTaskEvent(Value));
                }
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
