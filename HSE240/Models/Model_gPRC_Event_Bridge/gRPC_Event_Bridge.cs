using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;

namespace Model_gRPC_Event_Bridge
{
    public class gRPCEventBridge : ModelBase
    {
        public override bool Faulted { get { return false; } }      // Model doesn't have a fault state

        public GatedEventBase[] EventsList;
        private string[] EventNames;

        public gRPCEventBridge(string Name, List<Type> EventContainers) : base(Name)
        {
            MakeEventsList();                                       // Subscribe to events in CommonEvents

            MakeEventsList(EventContainers);                        // Subscribe to events not in CommonEvents

            CommonEvents.TerminateComplete.Event += TerminateCompleteHandler;
        }

        #region IEventsBridge

        private void MakeEventsList()
        {
            int[] values = (int[])Enum.GetValues(typeof(EventIDs));
            int max = 0;
            foreach (int value in values)
                if (value > max)
                    max = value;

            EventsList = new GatedEventBase[max + 1];
            string[] EventNameSource = System.Enum.GetNames(typeof(EventIDs));
            EventNames = new string[max + 1];
            for (int i = 0; i < EventNameSource.Length; i++)
            {
                int idx = values[i];
                EventNames[idx] = EventNameSource[i].ToUpper();
            }

        }

        private void MakeEventsList(List<Type> EventContainers)
        {
            int[] values = (int[])Enum.GetValues(typeof(EventIDs));
            int max = 0;
            foreach (int value in values)
                if (value > max)
                    max = value;

            EventsList = new GatedEventBase[max + 1];
            string[] EventNameSource = System.Enum.GetNames(typeof(EventIDs));
            EventNames = new string[max + 1];
            for (int i = 0; i < EventNameSource.Length; i++)
            {
                int idx = values[i];
                EventNames[idx] = EventNameSource[i].ToUpper();
            }

            foreach (var EventContainer in EventContainers)
            {
                SubscribeToEvents(EventContainer);
            }

            foreach (EventIDs id in System.Enum.GetValues(typeof(EventIDs)))
            {
                if (EventsList[(int)id] == null)
                {
                    System.Diagnostics.Debug.WriteLine($"Error: No event defined for Event with ID {id}");
                }
            }
        }

        public BlockingCollection<EventsMsg> EventQueue { get; } = new BlockingCollection<EventsMsg>();

        public IObserver<EventsMsg>  EventObserver { get; set; }

        public void Process(EventsMsg msg)
        {
            BaseArgs args;
            switch (msg.EventArgsCase)
            {
                case EventsMsg.EventArgsOneofCase.DoubleArgs:
                    args = msg.DoubleArgs;
                    break;
                case EventsMsg.EventArgsOneofCase.IntArgs:
                    args = msg.IntArgs;
                    break;
                case EventsMsg.EventArgsOneofCase.BoolArgs:
                    args = msg.BoolArgs;
                    break;
                case EventsMsg.EventArgsOneofCase.IntBoolArgs:
                    args = msg.IntBoolArgs;
                    break;
                case EventsMsg.EventArgsOneofCase.IntDoubleArgs:
                    args = msg.IntDoubleArgs;
                    break;
                case EventsMsg.EventArgsOneofCase.IntIntArgs:
                    args = msg.IntIntArgs;
                    break;
                case EventsMsg.EventArgsOneofCase.Int2String2Args:
                    args = msg.Int2String2Args;
                    break;
                case EventsMsg.EventArgsOneofCase.DigitalStateArgs:
                    args = msg.DigitalStateArgs;
                    break;
                case EventsMsg.EventArgsOneofCase.HseEventArgs:
                    args = msg.HseEventArgs;
                    break;
                default:
                    args = null; 
                    break;
            }

            EventsList[msg.EventID].QueueUp(this, args);
        }

        #endregion

        #region General Subscriptions

        private void SubscribeToEvents(System.Type EventContainer)
        {
            FieldInfo[] Fields = EventContainer.GetFields();
            foreach (FieldInfo Field in Fields)
            {
                System.Type BaseType = Field.FieldType.BaseType;
                if (BaseType == null)
                {
                    Logger.WriteDebug(Field.Name + " Not an event");
                }
                else if ((BaseType == typeof(GatedEventBase)) || (BaseType.BaseType == typeof(GatedEventBase)))
                {
                    int Idx = Array.IndexOf(EventNames, Field.Name.ToUpper());
                    if (Idx >= 0)
                    {
                        System.Diagnostics.Debug.WriteLine(Field.Name);
                        dynamic EventBase = Field.GetValue(Field);
                        EventsList[Idx] = EventBase;
                        SubscribeToEvent(EventBase, Idx);
                    }
                    else
                        System.Diagnostics.Debug.WriteLine(Field.Name + " Not a proto message");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine(Field.Name+" Not an event");
                }
            }
        }

        private void SubscribeToEvent(GatedEvent e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx };
                        QueueMessage(msg);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventWithArgs<IntArgs> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, IntArgs = args };
                        QueueMessage(msg);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventWithArgs<BoolArgs> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, BoolArgs = args };
                        QueueMessage(msg);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventWithArgs<DoubleArgs> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, DoubleArgs = args };
                        QueueMessage(msg);
                    }
                };
        }

        //private void SubscribeToEvent(GatedEventWithArgs<DigitalOutArgs> e, int Idx)
        //{
        //    e.Event +=
        //        (sender, @event, args) =>
        //        {
        //            if (sender != this)
        //            {
        //                EventsMsg msg = new EventsMsg() { EventID = Idx, DigitalOutArgs = args };
        //                QueueMessage(msg);
        //            }
        //        };
        //}

        //private void SubscribeToEvent(GatedEventWithArgs<AnalogOutArgs> e, int Idx)
        //{
        //    e.Event +=
        //        (sender, @event, args) =>
        //        {
        //            if (sender != this)
        //            {
        //                EventsMsg msg = new EventsMsg() { EventID = Idx, AnalogOutArgs = args };
        //                QueueMessage(msg);
        //            }
        //        };
        //}

        private void SubscribeToEvent(GatedEventWithArgs<IntBoolArgs> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, IntBoolArgs = args };
                        QueueMessage(msg);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventWithArgs<IntDoubleArgs> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, IntDoubleArgs = args };
                        QueueMessage(msg);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventWithArgs<Int2String2Args> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, Int2String2Args = args };
                        QueueMessage(msg);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventWithArgs<HseEventArgs> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, HseEventArgs = args };
                        QueueMessage(msg);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventWithArgs<IntIntArgs> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx,  IntIntArgs = args };
                        QueueMessage(msg);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventWithArgs<DigitalStateArgs> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, DigitalStateArgs = args };
                        QueueMessage(msg);
                    }
                };
        }

        //private void SubscribeToEvent(GatedEventWithArgs<String2Args> e, int Idx)
        //{
        //    e.Event +=
        //        (sender, @event, args) =>
        //        {
        //            if (sender != this)
        //            {
        //                EventsMsg msg = new EventsMsg() { EventID = Idx, String2Args = args };
        //                QueueMessage(msg);
        //            }
        //        };
        //}

        private void SubscribeToEvent(GatedEventWithArgs<SafetyStatusArgs> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        var NewArgs = new IntArgs() { I = (int)args.SafetyStatus };
                        EventsMsg msg = new EventsMsg() { EventID = Idx, IntArgs = NewArgs };
                        QueueMessage(msg);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventWithArgs<PrinterStateArgs> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        var NewArgs = new IntArgs() { I = (int)args.PrinterState };
                        EventsMsg msg = new EventsMsg() { EventID = Idx, IntArgs = NewArgs };
                        QueueMessage(msg);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventBase e, int Idx)
        {
            System.Diagnostics.Debug.WriteLine("Not a recognized argument type for event: " + e.Name);
        }

        public void QueueMessage(EventsMsg Msg)
        {
            if (Msg != null )
            {
                if (EventObserver is not null)
                {
                    EventObserver.OnNext(Msg);
                }
                else
                {
                    EventQueue.Add(Msg);
                }
            }
        }

        #endregion General Subscriptions

        private void TerminateCompleteHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            EventQueue.CompleteAdding();
        }

        protected override void EnterIdleState()
        {
        }

        protected override void EnterFaultState()
        {
            // No fault state in this model
        }

        protected override void Dispose(bool Disposing)
        {
            base.Dispose();
        }

    }
}