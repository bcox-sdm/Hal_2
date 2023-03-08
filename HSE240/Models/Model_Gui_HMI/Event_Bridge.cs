using Common;
using Common.GatedEvents;
using CommonApp;
using System;
using System.Reflection;
using System.Xml.Linq;

using Common.Events;
using Device_Comms_NetMQ;

using Essentium3D.Hse240.API.Events;
using System.ServiceModel.Channels;

namespace Model_Event_Bridge
{
    public class EventBridge : ModelBase
    {
        private enum ErrorCodes
        {
            PlaceHolder = 23000,
            MissingMessageDeclaration = 23001,
        }

        public override bool Faulted { get { return false; } }      // Model doesn't have a fault state

        private bool _disposed;

        private CommsNetMQ Comms;

        public bool IsServer { get; set; }
        public string CientConnectionURL { get; set; }
        public string ServerConnectionURL { get; set; }

        public EventBridge(string Name) : base(Name)
        {
            Comms = new CommsNetMQ(this, typeof(EventArgsIDs), EventArgsReflection.Descriptor);

            SubscribeToEvents(typeof(CommonEvents));
            SubscribeToEvents(typeof(AppEvents));

            foreach (EventIDs id in Enum.GetValues(typeof(EventIDs)))
            {
                if (Comms.EventsList[(int)id] == null)
                {
                    System.Diagnostics.Debug.WriteLine($"Error: No event defined for Event with ID {id}");
                }
            }
        }

        public void SubscribeToEvents(Type EventContainer)
        {
            string[] EventNames = Enum.GetNames(typeof(EventIDs));
            for (int i=0; i<EventNames.Length; i++)
                EventNames[i] = EventNames[i].ToUpper();
            Comms.EventsList = new GatedEventBase[EventNames.Length];
            FieldInfo[] Fields = EventContainer.GetFields();
            foreach (FieldInfo Field in Fields)
            {
                Type BaseType = Field.FieldType.BaseType;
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
                        Comms.EventsList[Idx] = EventBase;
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
                        var Args = new NullArgs() { EventId = Idx };
                        QueueMessage(Args);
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
                        args.EventId = Idx;
                        QueueMessage(args);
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
                        args.EventId = Idx;
                        QueueMessage(args);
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
                        args.EventId = Idx;
                        QueueMessage(args);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventWithArgs<DigitalOutArgs> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        args.EventId = Idx;
                        QueueMessage(args);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventWithArgs<AnalogOutArgs> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        args.EventId = Idx;
                        QueueMessage(args);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventWithArgs<IntBoolArgs> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        args.EventId = Idx;
                        QueueMessage(args);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventWithArgs<String2Args> e, int Idx)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        args.EventId = Idx;
                        QueueMessage(args);
                    }
                };
        }

        private void SubscribeToEvent(GatedEventBase e, int Idx)
        {
            System.Diagnostics.Debug.WriteLine("Not a recognized argument type for event: " + e.Name);
        }

        public void QueueMessage(BaseMessage Msg)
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

             Comms.QueueMessage(Msg);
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
            if (IsServer)
                Comms.SetupOneToMany(CientConnectionURL, ServerConnectionURL);
            else
                Comms.SetupManyToOne(CientConnectionURL, ServerConnectionURL);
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
                    Comms.Dispose();
                }

                _disposed = true;
                base.Dispose();
            }
        }

    }
}