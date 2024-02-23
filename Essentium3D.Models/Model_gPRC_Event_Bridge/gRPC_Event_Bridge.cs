using Common;
using Common.Events;
using Common.GatedEvents;
using Device_Comms_NetMQ;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;

namespace Model_gRPC_Event_Bridge
{
    public enum ErrorCodes
    {
        PlaceHolder = 1000,
        UnrecognizedEvent = 1001,
    }

    public class gRPCEventBridge : ModelBase
    {
        public const bool LogBridgeTraffic = true;

        public GatedEventBase[] EventsList;                         // List of events used to subscribe to events that will come from the controller
                                                                    // Also used to dispatch incoming messages from the GUI, ie. convert to events to send to the controller
        private CommsNetMQ Comms = null;

        private EventBridgeSettings Settings;

        public gRPCEventBridge(String Name, String ConfigFile) : base(Name)
        {
            if (ConfigFile == "")                                   // For compatibility with gRPC solution in 240.  Ideally, it would also have a config file that should specify this.
                Settings = new EventBridgeSettings() { UseCommsNetMQ = false };
            else
                Settings = EventBridgeSettings.Load(ConfigFile).Save();

            GatedEventBase.Subscribe(CommonEvents.SoftInit, SoftInitHandler);
            GatedEventBase.Subscribe(CommonEvents.BridgeInfo, BridgeInfoHandler);
            GatedEventBase.Subscribe(CommonEvents.EventCancelled, EventCancelledHandler);
            GatedEventBase.Subscribe(CommonEvents.TerminateComplete, TerminateCompleteHandler);
        }

        public gRPCEventBridge(string Name, List<Type> EventContainers, Type EventIDsType, string ConfigFile = "") : this(Name, ConfigFile)
        {
            Logger.WriteDebug("gRPCEventBridge");
            CreateAndSubscribeEvents(EventContainers, EventIDsType);// Subscribe to events specified by EventIDsType.  Events not specified here will not be sent across the bridge
                                                                    //  Actual events are in EventContainers
            Logger.WriteDebug("gRPCEventBridge, done");
        }

        private void BridgeInfoHandler(IDescribe Sender, GatedEventBase ThisEvent, BridgeInfoArgs Args)
        {
            Logger.WriteDebug("BridgeInfo");
            if (Args.Name == Name)                                  // Event may be used for multiple bridges in the future
            {
                if (EventsList.Length > 0)
                {
                    throw new NotImplementedException($"{ThisEvent.Name} is only implemented for one use per Event Bridge instance");
                }
                CreateAndSubscribeEvents(Args.EventsContainers, Args.EventsEnum);
                // Subscribe to events specified by EventIDsType.  Events not specified here will not be sent across the bridge
                // Actual events are in EventContainers
            }
        }

        private void SoftInitHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            if (Settings.UseCommsNetMQ)
            {
                Comms = new CommsNetMQ(this, Process, EventQueue);
                Comms.ErrorEvent += RaiseHseEvent;

                if (Settings.IsServer)
                {
                    Comms.SetupMachineSide(Settings.ClientEndpoint, Settings.ServerEndpoint);
                }
                else
                {
                    Comms.SetupGuiSide(Settings.ClientEndpoint, Settings.ServerEndpoint);
                }
            }
        }

        #region Handle Incoming Messages

        private uint CancellingEvent = 0;
        public void Process(EventsMsg msg)
        {
            if (msg.EventID < 0)                                    // Internal event, only one defined right now
            {
                lock (this)
                {
                    if (WaitingEvents.TryGetValue(msg.SequenceNo, out AutoResetEvent EventDone))
                    {
                        WaitingEvents.Remove(msg.SequenceNo);
                        if (msg.BoolArgs != null && msg.BoolArgs.B) // Cancelling an event
                        {
                            while (CancellingEvent != 0)            // Wait for event previously cancelled to complete in case one cancelled very close to this one (not likely, but...)
                                Thread.Sleep(10);
                            CancellingEvent = msg.SequenceNo;       // Indicate event to be cancelled
                        }
                        EventDone.Set();
                    }
                }
            }
            else
            {
                TaskEventBase Task;
                switch (msg.EventArgsCase)
                {
                    case EventsMsg.EventArgsOneofCase.None:
                        Task = new TaskEvent<BaseArgs>(this, (GatedEvent)EventsList[msg.EventID]);
                        break;
                    case EventsMsg.EventArgsOneofCase.NullArgs:
                        msg.NullArgs.SequenceNo = msg.SequenceNo;
                        Task = new TaskEvent<BaseArgs>(this, (GatedEvent)EventsList[msg.EventID], msg.NullArgs);
                        break;
                    case EventsMsg.EventArgsOneofCase.DoubleArgs:
                        msg.DoubleArgs.SequenceNo = msg.SequenceNo;
                        Task = new TaskEvent<DoubleArgs>(this, (GatedEventWithArgs<DoubleArgs>)EventsList[msg.EventID], msg.DoubleArgs);
                        break;
                    case EventsMsg.EventArgsOneofCase.IntArgs:
                        msg.IntArgs.SequenceNo = msg.SequenceNo;
                        Task = new TaskEvent<IntArgs>(this, (GatedEventWithArgs<IntArgs>)EventsList[msg.EventID], msg.IntArgs);
                        break;
                    case EventsMsg.EventArgsOneofCase.BoolArgs:
                        msg.BoolArgs.SequenceNo = msg.SequenceNo;
                        Task = new TaskEvent<BoolArgs>(this, (GatedEventWithArgs<BoolArgs>)EventsList[msg.EventID], msg.BoolArgs);
                        break;
                    case EventsMsg.EventArgsOneofCase.IntBoolArgs:
                        msg.IntBoolArgs.SequenceNo = msg.SequenceNo;
                        Task = new TaskEvent<IntBoolArgs>(this, (GatedEventWithArgs<IntBoolArgs>)EventsList[msg.EventID], msg.IntBoolArgs);
                        break;
                    case EventsMsg.EventArgsOneofCase.IntDoubleArgs:
                        msg.IntDoubleArgs.SequenceNo = msg.SequenceNo;
                        Task = new TaskEvent<IntDoubleArgs>(this, (GatedEventWithArgs<IntDoubleArgs>)EventsList[msg.EventID], msg.IntDoubleArgs);
                        break;
                    case EventsMsg.EventArgsOneofCase.IntIntArgs:
                        msg.IntIntArgs.SequenceNo = msg.SequenceNo;
                        Task = new TaskEvent<IntIntArgs>(this, (GatedEventWithArgs<IntIntArgs>)EventsList[msg.EventID], msg.IntIntArgs);
                        break;
                    case EventsMsg.EventArgsOneofCase.Int2String2Args:
                        msg.Int2String2Args.SequenceNo = msg.SequenceNo;
                        Task = new TaskEvent<Int2String2Args>(this, (GatedEventWithArgs<Int2String2Args>)EventsList[msg.EventID], msg.Int2String2Args);
                        break;
                    case EventsMsg.EventArgsOneofCase.DigitalStateArgs:
                        msg.DigitalStateArgs.SequenceNo = msg.SequenceNo;
                        Task = new TaskEvent<DigitalStateArgs>(this, (GatedEventWithArgs<DigitalStateArgs>)EventsList[msg.EventID], msg.DigitalStateArgs);
                        break;
                    case EventsMsg.EventArgsOneofCase.HseEventArgs:
                        msg.HseEventArgs.SequenceNo = msg.SequenceNo;
                        Task = new TaskEvent<HseEventArgs>(this, (GatedEventWithArgs<HseEventArgs>)EventsList[msg.EventID], msg.HseEventArgs);
                        break;
                    case EventsMsg.EventArgsOneofCase.SafetyStatusArgs:
                        msg.SafetyStatusArgs.SequenceNo = msg.SequenceNo;
                        Task = new TaskEvent<SafetyStatusArgs>(this, (GatedEventWithArgs<SafetyStatusArgs>)EventsList[msg.EventID], msg.SafetyStatusArgs);
                        break;
                    case EventsMsg.EventArgsOneofCase.PrinterStateArgs:
                        PrinterStateArgs PArgs = msg.PrinterStateArgs;
                        PArgs.PrinterState = (Essentium3D.Internal.Domain.Enums.MainState)PArgs.I;
                        PArgs.SequenceNo = msg.SequenceNo;
                        Task = new TaskEvent<PrinterStateArgs>(this, (GatedEventWithArgs<PrinterStateArgs>)EventsList[msg.EventID], PArgs);
                        break;
                    case EventsMsg.EventArgsOneofCase.StringArgs:
                        msg.StringArgs.SequenceNo = msg.SequenceNo;
                        Task = new TaskEvent<StringArgs>(this, (GatedEventWithArgs<StringArgs>)EventsList[msg.EventID], msg.StringArgs);
                        break;
                    case EventsMsg.EventArgsOneofCase.MovementArgs:
                        msg.MovementArgs.SequenceNo = msg.SequenceNo;
                        Task = new TaskEvent<MovementArgs>(this, (GatedEventWithArgs<MovementArgs>)EventsList[msg.EventID], msg.MovementArgs);
                        break;
                    default:
                        Task = HseEventArgs.Task(this, ErrorSeverity.Critical, (uint)ErrorCodes.UnrecognizedEvent, ModelNames.EventBridge,
                                                 $"Unrecognized event type {msg.EventArgsCase}");
                        break;
                }

                if (gRPCEventBridge.LogBridgeTraffic)
                    Logger.WriteDebug($"Msg: Process, EventID: {msg.EventID}, {Task.Describe()}");

                CommonEvents.Processor.AddTask(Task);
            }
        }

        #endregion Handle Incoming Messages

        #region Handle Outgoing Messages

        public BlockingCollection<EventsMsg> EventQueue { get; } = new BlockingCollection<EventsMsg>();

        public IObserver<EventsMsg> EventObserver { get; set; }

        private Dictionary<uint, AutoResetEvent> WaitingEvents = new Dictionary<uint, AutoResetEvent>();
        private void ProcessMessage(EventsMsg msg)
        {
            if (Settings.IsServer)                                  // message from machine to gui, no need to track it         
            {
                SendMessage(msg);
            }
            else                                                    // message from gui to machine, wait for it to process on machine
            {
                var waitEvent = new AutoResetEvent(false);
                uint ThisSequenceNo;
                lock (this)
                {
                    ThisSequenceNo = ++SequenceNo;
                    WaitingEvents.Add(ThisSequenceNo, waitEvent);
                }
                msg.SequenceNo = ThisSequenceNo;
                SendMessage(msg);
                Logger.WriteDebug($"NetMQ, About to Wait Sequence: {ThisSequenceNo}");
                while (!Terminating)                                // Wait for event to process on server before we declare it processed and go on to the next one
                {
                    if (waitEvent.WaitOne(500))
                        break;
                }
                if (CancellingEvent == ThisSequenceNo)              // This event is being cancelled
                {
                    EventsList[msg.EventID].CancelEvent(this, null);
                    CancellingEvent = 0;                            // Indicate done cancelling event
                    Logger.WriteDebug($"NetMQ, Cancelled event with sequence {ThisSequenceNo}");
                }
                Logger.WriteDebug($"NetMQ, Done waiting Sequence: {ThisSequenceNo}");
            }
        }

        private void SendMessage(EventsMsg Msg)
        {
            if (Msg != null)
            {
                if (EventObserver is not null)
                {
                    if (gRPCEventBridge.LogBridgeTraffic)
                        Logger.WriteDebug($"Msg: SendMessage, observer: {Msg}");
                    EventObserver.OnNext(Msg);
                }
                else
                {
                    if (gRPCEventBridge.LogBridgeTraffic)
                        Logger.WriteDebug($"Msg: SendMessage, EventQueue: {Msg}");
                    EventQueue.Add(Msg);
                }
            }
        }

        #endregion Handle Outgoing Messages

        #region Event Subscription Setup

        private void CreateAndSubscribeEvents(List<Type> EventContainers, Type EventIDsType)
        {
            int[] values = (int[])Enum.GetValues(EventIDsType);
            int max = values.Max();

            EventsList = new GatedEventBase[max + 1];
            string[] EventNames = new string[max + 1];
            string[] EventNameSource = System.Enum.GetNames(EventIDsType);
            for (int i = 0; i < EventNameSource.Length; i++)
            {
                int idx = values[i];
                EventNames[idx] = EventNameSource[i].ToUpper();
            }

            foreach (var EventContainer in EventContainers)
            {
                SubscribeToEvents(EventNames, EventContainer);
            }

            for (int i = 1; i < EventsList.Length; i++)
            {
                if (EventNames[i] == null || EventNames[i] == "")
                {
                    Logger.WriteDebug($"EventID index {i} is not used");
                }
                else if (EventsList[i] == null)
                {
                    Logger.WriteError($"Error: No event defined for Event {EventNames[i]} with ID {i}");
                }
            }
        }

        private void SubscribeToEvents(string[] EventNames, System.Type EventContainer)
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
                        Logger.WriteDebug("Bridge subscribing " + Field.Name);
                        dynamic EventBase = Field.GetValue(Field);
                        EventsList[Idx] = EventBase;
                        SubscribeToEvent(EventBase, Idx);
                    }
                    else
                        Logger.WriteDebug(Field.Name + " Not a proto message");
                }
                else
                {
                    Logger.WriteDebug(Field.Name + " Not an event");
                }
            }
        }

        #endregion Event Subscription Setup

        #region Event Subscription Handling

        private uint SequenceNo = 0;

        private void SubscribeToEvent(GatedEvent e, int Idx)
        {
            GatedEventBase.Subscribe(e,
                (sender, @event, args) =>
                {
                    if (sender == this)
                    {
                        if (Settings.IsServer)
                            SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
                    }
                    else
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, NullArgs = new NullArgs() };
                        ProcessMessage(msg);
                    }
                });
        }

        private void SubscribeToEvent(GatedEventWithArgs<IntArgs> e, int Idx)
        {
            GatedEventBase.Subscribe(e,
                (sender, @event, args) =>
                {
                    if (sender == this)
                    {
                        if (Settings.IsServer)
                            SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
                    }
                    else
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, IntArgs = args };
                        ProcessMessage(msg);
                    }
                });
        }

        private void SubscribeToEvent(GatedEventWithArgs<BoolArgs> e, int Idx)
        {
            GatedEventBase.Subscribe(e,
                (sender, @event, args) =>
                {
                    if (sender == this)
                    {
                        if (Settings.IsServer)
                            SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
                    }
                    else
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, BoolArgs = args };
                        ProcessMessage(msg);
                    }
                });
        }

        private void SubscribeToEvent(GatedEventWithArgs<DoubleArgs> e, int Idx)
        {
            GatedEventBase.Subscribe(e,
                (sender, @event, args) =>
                {
                    if (sender == this)
                    {
                        if (Settings.IsServer)
                            SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
                    }
                    else
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, DoubleArgs = args };
                        ProcessMessage(msg);
                    }
                });
        }

        private void SubscribeToEvent(GatedEventWithArgs<StringArgs> e, int Idx)
        {
            GatedEventBase.Subscribe(e,
                (sender, @event, args) =>
                {
                    if (sender == this)
                    {
                        if (Settings.IsServer)
                            SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
                    }
                    else
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, StringArgs = args };
                        ProcessMessage(msg);
                    }
                });
        }

        //private void SubscribeToEvent(GatedEventWithArgs<DigitalOutArgs> e, int Idx)
        //{
        //    GatedEventBase.Subscribe(e, 
        //        (sender, @event, args) =>
        //        {
        //            if (sender == this)
        //            {
        //                if (Settings.IsServer)
        //                    SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
        //            }
        //            else
        //            {
        //                EventsMsg msg = new EventsMsg() { EventID = Idx, DigitalOutArgs = args };
        //                ProcessMessage(msg);
        //            }
        //        });
        //}

        //private void SubscribeToEvent(GatedEventWithArgs<AnalogOutArgs> e, int Idx)
        //{
        //    GatedEventBase.Subscribe(e, 
        //        (sender, @event, args) =>
        //        {
        //            if (sender == this)
        //            {
        //                if (Settings.IsServer)
        //                    SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
        //            }
        //            else
        //            {
        //                EventsMsg msg = new EventsMsg() { EventID = Idx, AnalogOutArgs = args };
        //                ProcessMessage(msg);
        //            }
        //        });
        //}

        private void SubscribeToEvent(GatedEventWithArgs<IntBoolArgs> e, int Idx)
        {
            GatedEventBase.Subscribe(e,
                (sender, @event, args) =>
                {
                    if (sender == this)
                    {
                        if (Settings.IsServer)
                            SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
                    }
                    else
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, IntBoolArgs = args };
                        ProcessMessage(msg);
                    }
                });
        }

        private void SubscribeToEvent(GatedEventWithArgs<IntDoubleArgs> e, int Idx)
        {
            GatedEventBase.Subscribe(e,
                (sender, @event, args) =>
                {
                    if (sender == this)
                    {
                        if (Settings.IsServer)
                            SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
                    }
                    else
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, IntDoubleArgs = args };
                        ProcessMessage(msg);
                    }
                });
        }

        private void SubscribeToEvent(GatedEventWithArgs<Int2String2Args> e, int Idx)
        {
            GatedEventBase.Subscribe(e,
                (sender, @event, args) =>
                {
                    if (sender == this)
                    {
                        if (Settings.IsServer)
                            SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
                    }
                    else
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, Int2String2Args = args };
                        ProcessMessage(msg);
                    }
                });
        }

        private void SubscribeToEvent(GatedEventWithArgs<HseEventArgs> e, int Idx)
        {
            GatedEventBase.Subscribe(e,
                (sender, @event, args) =>
                {
                    if (sender == this)
                    {
                        if (Settings.IsServer)
                            SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
                    }
                    else
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, HseEventArgs = args };
                        ProcessMessage(msg);
                    }
                });
        }

        private void SubscribeToEvent(GatedEventWithArgs<IntIntArgs> e, int Idx)
        {
            GatedEventBase.Subscribe(e,
                (sender, @event, args) =>
                {
                    if (sender == this)
                    {
                        if (Settings.IsServer)
                            SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
                    }
                    else
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx,  IntIntArgs = args };
                        ProcessMessage(msg);
                    }
                });
        }

        private void SubscribeToEvent(GatedEventWithArgs<DigitalStateArgs> e, int Idx)
        {
            GatedEventBase.Subscribe(e,
                (sender, @event, args) =>
                {
                    if (sender == this)
                    {
                        if (Settings.IsServer)
                            SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
                    }
                    else
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, DigitalStateArgs = args };
                        ProcessMessage(msg);
                    }
                });
        }

        //private void SubscribeToEvent(GatedEventWithArgs<String2Args> e, int Idx)
        //{
        //    GatedEventBase.Subscribe(e, 
        //        (sender, @event, args) =>
        //        {
        //            if (sender == this)
        //            {
        //                if (Settings.IsServer)
        //                    SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
        //            }
        //            else
        //            {
        //                EventsMsg msg = new EventsMsg() { EventID = Idx, String2Args = args };
        //                ProcessMessage(msg);
        //            }
        //        });
        //}

        private void SubscribeToEvent(GatedEventWithArgs<SafetyStatusArgs> e, int Idx)
        {
            GatedEventBase.Subscribe(e,
                (sender, @event, args) =>
                {
                    if (sender == this)
                    {
                        if (Settings.IsServer)
                            SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
                    }
                    else
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, SafetyStatusArgs = args };
                        ProcessMessage(msg);
                    }
                });
        }

        private void SubscribeToEvent(GatedEventWithArgs<PrinterStateArgs> e, int Idx)
        {
            GatedEventBase.Subscribe(e,
                (sender, @event, args) =>
                {
                    if (sender == this)
                    {
                        if (Settings.IsServer)
                            SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
                    }
                    else
                    {
                        args.I = (int)args.PrinterState;
                        EventsMsg msg = new EventsMsg() { EventID = Idx, PrinterStateArgs = args };
                        ProcessMessage(msg);
                    }
                });
        }

        private void SubscribeToEvent(GatedEventWithArgs<MovementArgs> e, int Idx)
        {
            GatedEventBase.Subscribe(e,
                (sender, @event, args) =>
                {
                    if (sender == this)
                    {
                        if (Settings.IsServer)
                            SendMessage(new EventsMsg() { EventID = -1, SequenceNo = args.SequenceNo });
                    }
                    else
                    {
                        EventsMsg msg = new EventsMsg() { EventID = Idx, MovementArgs = args };
                        ProcessMessage(msg);
                    }
                });
        }

        private void SubscribeToEvent(GatedEventBase e, int Idx)
        {
            Logger.WriteError("Not a recognized argument type for event: " + e.Name);
        }

        #endregion Event Subscription Handling

        private void EventCancelledHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            if (Args != null)
            {
                SendMessage(new EventsMsg() { EventID = -1, SequenceNo = Args.SequenceNo, BoolArgs = new BoolArgs() { B = true } });
            }
        }

        private bool Terminating = false;
        private void TerminateCompleteHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Terminating = true;
            EventQueue.CompleteAdding();
            if (Settings.UseCommsNetMQ)
                Comms.Dispose();
        }

        protected override void Dispose(bool Disposing)
        {
            base.Dispose();
        }

    }
}