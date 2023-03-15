using Common;
using Common.GatedEvents;
using CommonApp;
using System;
using System.Reflection;
using System.Xml.Linq;

using Common.Events;

using Essentium3D.Hse240.API.Events;
using System.ServiceModel.Channels;
using Google.Protobuf.WellKnownTypes;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using NetMQ;
using static CommonApp.EventsMsg;

namespace Model_gRPC_Event_Bridge
{
    public class gRPCEventBridge : ModelBase
    {
        private enum ErrorCodes
        {
            PlaceHolder = 23000,
            MissingMessageDeclaration = 23001,
        }

        public override bool Faulted { get { return false; } }      // Model doesn't have a fault state

        private bool _disposed;

        public bool IsServer { get; set; }
        public string CientConnectionURL { get; set; }
        public string ServerConnectionURL { get; set; }

        public GatedEventBase[] EventsList;

        public gRPCEventBridge(string Name) : base(Name)
        {
            SubscribeToEvents(typeof(CommonEvents));
            SubscribeToEvents(typeof(AppEvents));

            foreach (EventIDs id in System.Enum.GetValues(typeof(EventIDs)))
            {
                if (EventsList[(int)id] == null)
                {
                    System.Diagnostics.Debug.WriteLine($"Error: No event defined for Event with ID {id}");
                }
            }
        }

        #region IEventsBridge

        public BlockingCollection<EventsMsg> EventQueue { get; } = new BlockingCollection<EventsMsg>();

        public void Process(EventsMsg msg)
        {
            BaseMessage args;
            switch (msg.EventArgsCase)
            {
                case EventArgsOneofCase.DoubleArgs:
                    args = msg.DoubleArgs;
                    break;
                case EventArgsOneofCase.IntArgs:
                    args = msg.IntArgs;
                    break;
                case EventArgsOneofCase.BoolArgs:
                    args = msg.BoolArgs;
                    break;
                default:
                    args = null; 
                    break;
            }
            CommonEvents.Processor.AddTask(new TaskEvent(this, EventsList[msg.EventID], args));
        }

        #endregion

        public void SubscribeToEvents(System.Type EventContainer)
        {
            string[] EventNames = System.Enum.GetNames(typeof(EventIDs));
            for (int i=0; i<EventNames.Length; i++)
                EventNames[i] = EventNames[i].ToUpper();
            EventsList = new GatedEventBase[EventNames.Length];
            FieldInfo[] Fields = EventContainer.GetFields();
            foreach (FieldInfo Field in Fields)
            {
                System.Type BaseType = Field.FieldType.BaseType;
                if (BaseType == null)
                {
                    log.Debug(Field.Name + " Not an event");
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

        //private void SubscribeToEvent(GatedEventWithArgs<IntBoolArgs> e, int Idx)
        //{
        //    e.Event +=
        //        (sender, @event, args) =>
        //        {
        //            if (sender != this)
        //            {
        //                EventsMsg msg = new EventsMsg() { EventID = Idx, IntBoolArgs = args };
        //                QueueMessage(msg);
        //            }
        //        };
        //}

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

        private void SubscribeToEvent(GatedEventBase e, int Idx)
        {
            System.Diagnostics.Debug.WriteLine("Not a recognized argument type for event: " + e.Name);
        }

        public void QueueMessage(EventsMsg Msg)
        {
            if (Msg == null)
            {
                CommonEvents.Processor.AddTask(new TaskEvent(this, CommonEvents.Error, 
                                                             new ErrorEventArgs(MachineStates.Warning, Name, "", 
                                                             (uint)ErrorCodes.MissingMessageDeclaration,
                                                             //Resource.ResourceManager.GetString(ErrorCodes.MissingMessageDeclaration.ToString()) + MsgType.ToString())
                                                             ""
                                                             )));
                return;
            }

            EventQueue.Add(Msg);
        }

        protected override void EnterIdleState()
        {
        }

        protected override void EnterFaultState()
        {
            // No fault state in this model
        }

        public override void SoftInit()
        {
            System.Diagnostics.Debug.WriteLine("SoftInit");
        }

        public override void RestoreSettings(XElement SettingsRoot = null)
        {
            bool b;
            string s;

            XElement ModuleSettings = SettingsHandler.ReturnBranch(Name, SettingsRoot);
            SettingsHandler.GetValue("IsServer", out b, true, ModuleSettings); IsServer = b;
            SettingsHandler.GetValue("CientConnectionURL", out s, "tcp://127.0.0.1:3002", ModuleSettings); CientConnectionURL = s;
            SettingsHandler.GetValue("ServerConnectionURL", out s, "tcp://127.0.0.1:3003", ModuleSettings); ServerConnectionURL = s;
        }

        public override void SaveSettings(XElement SettingsRoot = null)
        {
            XElement ModuleSettings = SettingsHandler.ReturnBranch(Name, SettingsRoot);
            SettingsHandler.SetValue("IsServer", IsServer, ModuleSettings);
            SettingsHandler.SetValue("RequesterConnectionURL", CientConnectionURL, ModuleSettings);
            SettingsHandler.SetValue("SubscriberConnectionURL", ServerConnectionURL, ModuleSettings);
        }

        protected override void Dispose(bool Disposing)
        {
            if (!_disposed)
            {
                if (Disposing)
                {
                    //todo
                    //Comms.Dispose();
                }

                _disposed = true;
                base.Dispose();
            }
        }

    }
}