using Common.Events;
using Common.GatedEvents;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Common
{
    public class MonitorItemDI : MonitorItemBase
    {
        private List<DigitalInput> InputList;
        private int RawValue = -1;                                  // Force an update at the start
        private DigitalInput DI;

        /// <summary>
        /// Digital Input not related to a specific port
        /// </summary>
        /// <param name="controllerName"></param>
        /// <param name="MonitorName"></param>
        /// <param name="message"></param>
        /// <param name="bit"></param>
        /// <param name="createTaskEvent">Function to create a TaskEvent to submit to the event processor to update all models</param>
        public MonitorItemDI(Enum controllerName, Enum MonitorName, string message, int bit, CreateTaskEventDelegate createTaskEvent = null)
        {
            ControllerName = controllerName;
            Name = MonitorName;
            Message = message;
            DI = new DigitalInput(bit, createTaskEvent);
        }

        /// <summary>
        /// Digital Input on a specific port
        /// </summary>
        /// <param name="controllerName"></param>
        /// <param name="MonitorName"></param>
        /// <param name="Port"></param>
        /// <param name="message"></param>
        /// <param name="bit"></param>
        /// <param name="createTaskEvent">Function to create a TaskEvent to submit to the event processor to update all models</param>
        public MonitorItemDI(Enum controllerName, Enum MonitorName, string Port, string message, int bit, CreateTaskEventDelegate createTaskEvent = null)
        {
            ControllerName = controllerName;
            Name = MonitorName;
            Message = Port + message;
            var DI = new DigitalInput(bit, createTaskEvent);
        }

        public override void Update(int RawValue)
        {
            if (RawValue != this.RawValue)                          // This is the raw input from the digital input port, could contain more than one input
            {
                foreach (var ThisInput in InputList)
                {
                    var NewValue = ThisInput.Mask & RawValue;
                    if (NewValue != ThisInput.Value)                
                    {
                        ThisInput.Value = NewValue;
                        if (ThisInput.CreateTaskEvent != null)
                            CommonEvents.Processor.AddTask(ThisInput.CreateTaskEvent(NewValue != 0));
                                                                    // Convert to boolean for create task delegate
                    }
                }
            }
        }

        public override bool AddToMonitor(List<MonitorItemBase> itemList)
        {
            bool AddToList = false;                                 // Assume an input is already present

            var FoundItem = itemList.Find(x => Message == x.Message);
            MonitorItemDI ParentItem = FoundItem as MonitorItemDI;
            if (ParentItem == null)                                 // Not already in list or item with the same message is not a MonitorItemDI
            {
                if (FoundItem != null)                              // Means that message has both a MonitorItem and a MonitorItemDI.  Not allowed unless we loop here and detect it.  Don't think this will happen with a real system.
                    Logger.WriteError($"MonitorItem with message {Message} has a mixed type with another MonitorItem with the same message");
                AddToList = true;
                InputList = new List<DigitalInput>();
                ParentItem = this;
            }

            ParentItem.InputList.Add(DI);
            return AddToList;
        }

        /// <summary>
        /// Delegate to return a TaskEvent to publish a changed value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public delegate TaskEventBase CreateTaskEventDelegate(bool value);

        internal class DigitalInput
        {
            public int Value = -1;                                  // Force an update at the start
            public int Mask;
            public CreateTaskEventDelegate CreateTaskEvent;

            public DigitalInput(int bit, CreateTaskEventDelegate createTaskEvent) 
            {
                Mask = (1 << bit);
                CreateTaskEvent = createTaskEvent;
            }
        }
    }
}
