using Common.Events;
using Common.GatedEvents;
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace Common
{
    public class MonitorItemDIO : MonitorItemBase
    {
        private enum ErrorCodes
        {
            Placeholder = 3000,
            InputNotFound = 3001,
            OutputNotFound = 3002,
        };

        private List<DigitalIO> InputList;
        private DigitalIO DI;

        /// <summary>
        /// Digital Input not related to a specific port
        /// </summary>
        /// <param name="controllerName"></param>
        /// <param name="monitorName"></param>
        /// <param name="message"></param>
        /// <param name="input">Input number, one's based</param>
        /// <param name="createTaskEvent">Function to create a TaskEvent to submit to the event processor to update all models</param>
        public MonitorItemDIO(string controllerName, string monitorName, string message, int input, CreateTaskEventDelegate createTaskEvent = null)
                            : base(controllerName, monitorName, message)
        {
            DI = new DigitalIO(input, createTaskEvent);
        }

        /// <summary>
        /// Digital Input on a specific port
        /// </summary>
        /// <param name="controllerName"></param>
        /// <param name="monitorName"></param>
        /// <param name="Port"></param>
        /// <param name="message"></param>
        /// <param name="input">Input number, one's based</param>
        /// <param name="createTaskEvent">Function to create a TaskEvent to submit to the event processor to update all models</param>
        public MonitorItemDIO(string controllerName, string monitorName, string Port, string message, int input, CreateTaskEventDelegate createTaskEvent = null)
                            : base(controllerName, monitorName, Port + message)
        {
            var DI = new DigitalIO(input, createTaskEvent);
        }

        /// <summary>
        /// Digital Input on a specific port
        /// </summary>
        /// <param name="controllerName"></param>
        /// <param name="ThisInput">DigitalInputSetting class describing this digital input/param>
        public MonitorItemDIO(string controllerName, DigitalInputSetting ThisInput)
                            : base(controllerName, ThisInput.MonitorName, ThisInput.Port + "DInPort")
        {
            var FoundEvent = GatedEventBase.FindEvent(ThisInput.Name) as GatedEventWithArgs<DigitalStateArgs>;
            if (FoundEvent == null)
            {
                var msg = $"Input {ThisInput.Name} not found or not of correct type";
                CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.HseEvent, new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.InputNotFound, ModelNames.Controller0, msg)));
            }
            else
            {
                CreateTaskEventDelegate createTaskEvent = x => new TaskEvent<DigitalStateArgs>(this, FoundEvent, new DigitalStateArgs() { State = x });
                var DI = new DigitalIO(ThisInput.Input, createTaskEvent);
            }
        }

        /// <summary>
        /// Digital Output on a specific port.  Note this monitors the output only.  Outputs are set from registers via code and/or firmware
        /// </summary>
        /// 
        /// <param name="controllerName"></param>
        /// <param name="ThisOutput">DigitalOutputSetting class describing this digital output/param>
        /// <param name="setOutput">method or lambda function to set output in response to event/param>
        public MonitorItemDIO(string controllerName, DigitalOutputSetting ThisOutput, SetOutput setOutput)
                            : base(controllerName, ThisOutput.MonitorName, ThisOutput.Port + "DOutPort")
        {
            var FoundEvent = GatedEventBase.FindEvent(ThisOutput.Name) as GatedEventWithArgs<DigitalStateArgs>;
            if (FoundEvent == null)
            {
                var msg = $"Output {ThisOutput.Name} not found or not of correct type";
                CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.HseEvent, new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.OutputNotFound, ModelNames.Controller0, msg)));
            }
            else
            {
                CreateTaskEventDelegate createTaskEvent = x => new TaskEvent<DigitalStateArgs>(this, FoundEvent, new DigitalStateArgs() { State= x });
                var DI = new DigitalIO(ThisOutput.Input, createTaskEvent);
                setOutput(FoundEvent);                              // Set output in response to this event being sent.
                                                                    // Change in output will be sent by monitor above
            }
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
                            CommonEvents.Processor.AddTask(ThisInput.CreateTaskEvent(NewValue != 0 ? eDigitalState.True : eDigitalState.False));
                                                                    // Convert to State for create task delegate
                    }
                }
            }
        }

        public override bool AddToMonitor(List<MonitorItemBase> itemList)
        {
            bool AddToList = false;                                 // Assume an input is already present

            if (DI != null)
            {
                var FoundItem = itemList.Find(x => Message == x.Message);
                MonitorItemDIO ParentItem = FoundItem as MonitorItemDIO;
                if (ParentItem == null)                                 // Not already in list or item with the same message is not a MonitorItemDI
                {
                    if (FoundItem != null)                              // Means that message has both a MonitorItem and a MonitorItemDI.  Not allowed unless we loop here and detect it.  Don't think this will happen with a real system.
                        Logger.WriteError($"MonitorItem with message {Message} has a mixed type with another MonitorItem with the same message");
                    AddToList = true;
                    InputList = new List<DigitalIO>();
                    ParentItem = this;
                }

                ParentItem.InputList.Add(DI);
            }
            return AddToList;
        }

        /// <summary>
        /// Delegate to return a TaskEvent to publish a changed value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public delegate TaskEventBase CreateTaskEventDelegate(eDigitalState value);

        public delegate void SetOutput(GatedEventWithArgs<DigitalStateArgs> OutputEvent);

        internal class DigitalIO
        {
            public int Value = -1;                                  // Force an update at the start
            public int Mask;
            public CreateTaskEventDelegate CreateTaskEvent;

            public DigitalIO(int input, CreateTaskEventDelegate createTaskEvent) 
            {
                Mask = (1 << (input - 1));                          // input is one's based
                CreateTaskEvent = createTaskEvent;
            }
        }
    }
}
