using Common;
using Common.GatedEvents;
using CommonApp;
using System;
using System.Reflection;
using System.Xml.Linq;

using Common.Events;
using Device_Comms_NetMQ;

using Essentium3D.Hse240.API.Events;

namespace VulcanGUI.ClientComms
{
    public class VulcanGuiClientComms : ModelBase
    {
        private enum ErrorCodes
        {
            PlaceHolder = 23000,
            MissingMessageDeclaration = 23001,
        }

        public override bool Faulted { get { return false; } }      // Model doesn't have a fault state

        private bool _disposed;

        private CommsNetMQ Comms;

        public string RequesterConnectionURL { get; set; }
        public string SubscriberConnectionURL { get; set; }

        private string _currentBuildFileJobId;

        public VulcanGuiClientComms(string Name) : base(Name)
        {
            Comms = new CommsNetMQ(this, typeof(EventArgsIDs), EventsReflection.Descriptor);

            SubscribeToEvents(typeof(CommonEvents));
            SubscribeToEvents(typeof(AppEvents));
        }

        public void SubscribeToEvents(Type EventContainer)
        {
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
                    if (Comms.MsgTypes.TryGetValue(Field.Name, out int Idx))
                    {
                        System.Diagnostics.Debug.WriteLine(Field.Name);
                        dynamic EventBase = Field.GetValue(Field);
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
            Comms.SetupManyToOne(RequesterConnectionURL, SubscriberConnectionURL);
        }

        public override void RestoreSettings(XElement SettingsRoot = null)
        {
            string s;

            XElement ModuleSettings = SettingsHandler.ReturnBranch(Name, SettingsRoot);
            SettingsHandler.GetValue("RequesterConnectionURL", out s, RequesterConnectionURL, ModuleSettings); RequesterConnectionURL = s;
            SettingsHandler.GetValue("SubscriberConnectionURL", out s, SubscriberConnectionURL, ModuleSettings); SubscriberConnectionURL = s;
        }

        public override void SaveSettings(XElement SettingsRoot = null)
        {
            XElement ModuleSettings = SettingsHandler.ReturnBranch(Name, SettingsRoot);
            SettingsHandler.SetValue("RequesterConnectionURL", RequesterConnectionURL, ModuleSettings);
            SettingsHandler.SetValue("SubscriberConnectionURL", SubscriberConnectionURL, ModuleSettings);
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