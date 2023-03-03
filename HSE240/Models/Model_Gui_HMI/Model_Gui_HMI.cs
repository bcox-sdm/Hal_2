using Common;
using Common.GatedEvents;
using CommonApp;
using System;
using System.Reflection;
using System.Xml.Linq;

using Common.Events;
using Device_Comms_NetMQ;

using Essentium3D.Hse240.API.Events;

using BoolArgs = Common.Events.BoolArgs;
using DoubleArgs = Common.Events.DoubleArgs;
using IntArgs = Common.Events.IntArgs;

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
            Comms = new CommsNetMQ(this, typeof(VulcanInterfaceMessageIds), VulcanInterfaceMessages.VulcanInterfaceMessagesReflection.Descriptor);

            SubscribeToEvents(typeof(CommonEvents));
            SubscribeToEvents(typeof(AppEvents));

            AppEvents.AnubisStartPrint.Event += AnubisStartPrintHandler;
            AppEvents.AnubisStopPrint.Event += AnubisStopPrintHandler;
            AppEvents.JogPartsPiston.Event += JogPartsPistonHandler;
            AppEvents.JogRecoater.Event += JogRecoaterHandler;
            AppEvents.MovePartsPiston.Event += MovePartsPistonHandler;
            AppEvents.MovePartsPistonToLimit.Event += MovePartsPistonToLimitHandler;
            AppEvents.NamedMove.Event += NamedMoveHandler;
            AppEvents.TiltPartsPiston.Event += TiltPartsPistonHandler;
            CommonEvents.Pause.Event += PauseHandler;
            CommonEvents.Resume.Event += ResumeHandler;
            AppEvents.StopMotionPartsPiston.Event += StopMotionPartsPistonHandler;
            AppEvents.StopMotionRecoater.Event += StopMotionRecoaterHandler;
            AppEvents.LaserControl.Event += LaserControlHandler;
            AppEvents.PointerLaserPowerOn.Event += PointerLaserPowerOnHandler;
            AppEvents.LaserPowerSetPoint.Event += LaserManualPowerSetPointHandler;
            AppEvents.PointerLaserPowerSetPoint.Event += PointerLaserPowerSetPointHandler;
            AppEvents.LaserChangeStatus.Event += LaserChangeStatusHandler;
            AppEvents.GalvoCalLaserMove.Event += GalvoCalLaserMoveHandler;
            AppEvents.CalibrateScanner.Event += CalibrateScannerHandler;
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
                    Type MsgType;
                    if (Comms.MsgTypes.TryGetValue(Field.Name, out MsgType))
                    {
                        System.Diagnostics.Debug.WriteLine(Field.Name);
                        dynamic EventBase = Field.GetValue(Field);
                        SubscribeToEvent(Field.Name, EventBase, MsgType);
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

        private void SubscribeToEvent(string eventName, GatedEvent e, Type MsgType)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        QueueMessage(MsgType, null);
                    }
                };
        }

        private void SubscribeToEvent(string eventName, GatedEventWithArgs<IntArgs> e, Type MsgType)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        VulcanInterfaceMessages.IntArgs Args = new VulcanInterfaceMessages.IntArgs { IntegerValue = args.i };
                        QueueMessage(MsgType, Args);
                    }
                };
        }

        private void SubscribeToEvent(string eventName, GatedEventWithArgs<BoolArgs> e, Type MsgType)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        VulcanInterfaceMessages.BoolArgs Args = new VulcanInterfaceMessages.BoolArgs { BooleanValue = args.b };
                        QueueMessage(MsgType, Args);
                    }
                };
        }

        private void SubscribeToEvent(string eventName, GatedEventWithArgs<DoubleArgs> e, Type MsgType)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        VulcanInterfaceMessages.DoubleArgs Args = new VulcanInterfaceMessages.DoubleArgs { DoubleValue = args.d };
                        QueueMessage(MsgType, Args);
                    }
                };
        }

        private void SubscribeToEvent(string eventName, GatedEventWithArgs<DOutArgs> e, Type MsgType)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        DigOutArgs Args = new DigOutArgs { BooleanValue = args.On, ChangeCompleted = args.ChangeCompleted };
                        QueueMessage(MsgType, Args);
                    }
                };
        }

        private void SubscribeToEvent(string eventName, GatedEventWithArgs<AOutArgs> e, Type MsgType)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        AnalogOutArgs Args = new AnalogOutArgs() { DoubleValue = args.Value, ChangeCompleted = args.ChangeCompleted };
                        QueueMessage(MsgType, Args);
                    }
                };
        }

        private void SubscribeToEvent(string eventName, GatedEventWithArgs<CommonApp.IntOutArgs> e, Type MsgType)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        var Args = new VulcanInterfaceMessages.IntOutArgs() { IntValue = args.Value, ChangeCompleted = args.ChangeCompleted };
                        QueueMessage(MsgType, Args);
                    }
                };
        }

        private void SubscribeToEvent(string eventName, GatedEventWithArgs<CommonApp.LaserPositionArgs> e, Type MsgType)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        VulcanInterfaceMessages.LaserPositionArgs Args = new VulcanInterfaceMessages.LaserPositionArgs
                        {
                            LaserId = args.LaserId,
                            XVal = args.XVal,
                            YVal = args.YVal,
                            ZVal = args.ZVal
                        };
                        QueueMessage(MsgType, Args);
                    }
                };
        }

        private void SubscribeToEvent(string eventName, GatedEventWithArgs<CommonApp.IntBoolArgs> e, Type MsgType)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        VulcanInterfaceMessages.IntBoolArgs Args = new VulcanInterfaceMessages.IntBoolArgs
                        {
                            LaserId = args.LaserId,
                            BooleanValue = args.b,
                        };
                        QueueMessage(MsgType, Args);
                    }
                };
        }

        private void SubscribeToEvent(string eventName, GatedEventWithArgs<CommonApp.IntIntBoolArgs> e, Type MsgType)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        VulcanInterfaceMessages.IntIntBoolArgs Args = new VulcanInterfaceMessages.IntIntBoolArgs
                        {
                            LaserId = args.ScannerId,
                            J = args.j,
                            ChangeCompleted = args.ChangeCompleted,
                        };
                        QueueMessage(MsgType, Args);
                    }
                };
        }

        private void SubscribeToEvent(string eventName, GatedEventWithArgs<Common.Events.String2Args> e, Type MsgType)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        VulcanInterfaceMessages.String2Args Args = new VulcanInterfaceMessages.String2Args(args.s, args.s2);
                        QueueMessage(MsgType, Args);
                    }
                };
        }

        private void SubscribeToEvent(string eventName, GatedEventWithArgs<Common.Events.BoolStringArgs> e, Type MsgType)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        VulcanInterfaceMessages.BoolStringArgs Args = new VulcanInterfaceMessages.BoolStringArgs()
                        {
                            S = args.s,
                            B = args.b
                        };
                        QueueMessage(MsgType, Args);
                    }
                };
        }

        private void SubscribeToEvent(string eventName, GatedEventBase e, Type MsgType)
        {
            System.Diagnostics.Debug.WriteLine("Not a recognized argument type for MsgType: " + MsgType.Name + ", EventName:" + eventName);
        }

        public void QueueMessage(Type MsgType, object args)
        {
            BaseMessage Msg = Activator.CreateInstance(MsgType) as BaseMessage;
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

            if (args != null)
            {
                PropertyInfo prop = Msg.GetType().GetProperty("Args", BindingFlags.Public | BindingFlags.Instance);

                if (null != prop && prop.CanWrite)
                {
                    prop.SetValue(Msg, args, null);
                }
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

        protected void StopMotionPartsPistonHandler(Object Sender, GatedEventBase ThisEvent, EventArgs args)
        {
            CommonEvents.DebugLog(this, "StopMotionPartsPistonHandler ");
            BaseMessage Msg = new StopMotionPartsPiston();
            Comms.QueueMessage(Msg);            
        }

        protected void StopMotionRecoaterHandler(Object Sender, GatedEventBase ThisEvent, EventArgs args)
        {
            CommonEvents.DebugLog(this, "StopMotionRecoaterHandler ");
            BaseMessage Msg = new StopMotionRecoater();
            Comms.QueueMessage(Msg);
        }

        protected void AnubisStartPrintHandler(Object Sender, GatedEventBase ThisEvent, StartArgs args)
        {
            _currentBuildFileJobId = args.JobId;

            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "AnubisStartPrintHandler ");
                BaseMessage Msg = new AnubisStartPrint() { JobId = args.JobId, 
                                                           FromSlice = args.StartingLayer, 
                                                           DoubleScanCurrentLayerEnable = args.DoubleScanCurrentLayerEnable,
                                                           DoubleScanNextLayerEnable = args.DoubleScanNextLayerEnable,
                                                           VacuumBackfill = args.VacuumBackfill,
                                                           BuildName = args.BuildName
                                                         };
                Comms.QueueMessage(Msg);
            }
        }

        protected void AnubisStopPrintHandler(Object Sender, GatedEventBase ThisEvent, StringArgs Args)
        {
            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "AnubisStopPrintHandler ");
                BaseMessage Msg = new AnubisStopPrint { JobId = _currentBuildFileJobId };
                Comms.QueueMessage(Msg);
            }
        }

        protected void PauseHandler(Object Sender, GatedEventBase ThisEvent, EventArgs Args)
        {
            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "PauseHandler ");
                BaseMessage Msg = new AnubisPausePrint { JobId = _currentBuildFileJobId };
                Comms.QueueMessage(Msg);
            }
        }

        protected void ResumeHandler(Object Sender, GatedEventBase ThisEvent, ResumeArgs Args)
        {
            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "ResumeHandler ");
                BaseMessage Msg = new AnubisResumePrint { JobId = _currentBuildFileJobId };
                Comms.QueueMessage(Msg);
            }
        }

        protected void JogPartsPistonHandler(Object Sender, GatedEventBase ThisEvent, CommonApp.JogArgs args)
        {
            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "JogPartsPistonHandler ");
                BaseMessage Msg = new JogPartsPiston() { StartJog = args.StartJog, JogPositive = args.JogPositive };
                Comms.QueueMessage(Msg);
            }
        }

        protected void JogRecoaterHandler(Object Sender, GatedEventBase ThisEvent, CommonApp.JogArgs args)
        {
            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "JogRecoaterHandler ");
                BaseMessage Msg = new JogRecoater() { StartJog = args.StartJog, JogPositive = args.JogPositive };
                Comms.QueueMessage(Msg);
            }
        }

        protected void LaserControlHandler(Object Sender, GatedEventBase ThisEvent, LaserControlArgs args)
        {
            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "LaserExternalPowerOnHandler ");
                BaseMessage Msg = new LaserControl(args);
                Comms.QueueMessage(Msg);
            }
        }

        protected void PointerLaserPowerOnHandler(Object Sender, GatedEventBase ThisEvent, LaserPowerStateArgs args)
        {
            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "PointerLaserPowerOnHandler ");
                BaseMessage Msg = new PointerLaserPowerOn() { LaserId = args.LaserId, PowerOn = args.PowerOn, ChangeCompleted = args.ChangeCompleted };
                Comms.QueueMessage(Msg);
            }
        }

        protected void LaserManualPowerSetPointHandler(Object Sender, GatedEventBase ThisEvent, LaserPowerSetPointArgs args)
        {
            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "LaserManualPowerSetPointHandler ");
                BaseMessage Msg = new LaserPowerSetPoint() { LaserId = args.LaserId, SetPointValue = args.SetPointValue, ChangeCompleted = args.ChangeCompleted };
                Comms.QueueMessage(Msg);
            }
        }

        protected void LaserChangeStatusHandler(Object Sender, GatedEventBase ThisEvent, LaserStatusArgs args)
        {
            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "LaserChangeStatusHandler ");
                BaseMessage Msg = new LaserChangeStatus() { LaserId = args.LaserId, LaserStatus = (eLaserStatus)args.LaserStatus, ChangeCompleted = args.ChangeCompleted };
                Comms.QueueMessage(Msg);
            }
        }

        protected void PointerLaserPowerSetPointHandler(Object Sender, GatedEventBase ThisEvent, LaserPowerSetPointArgs args)
        {
            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "PointerLaserPowerSetPointHandler ");
                BaseMessage Msg = new PointerLaserPowerSetPoint() { LaserId = args.LaserId, SetPointValue = args.SetPointValue, ChangeCompleted = args.ChangeCompleted };
                Comms.QueueMessage(Msg);
            }
        }
        
        
        protected void MovePartsPistonHandler(Object Sender, GatedEventBase ThisEvent, CommonApp.MovementArgs args)
        {
            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "MovePartsPistonHandler ");
                BaseMessage Msg = new MovePartsPiston() { Args = new VulcanInterfaceMessages.MovementArgs() { Position = (float)args.Position, IsRelativeMove = args.IsRelativeMove } };
                Comms.QueueMessage(Msg);
            }
        }

        protected void MovePartsPistonToLimitHandler(Object Sender, GatedEventBase ThisEvent, CommonApp.MoveToLimitArgs args)
        {
            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "MovePartsPistonToLimitHandler ");
                BaseMessage Msg = new MovePartsPistonToLimit() { MoveToForwardLimit = args.MoveToForwardLimit, Done = args.Done };
                Comms.QueueMessage(Msg);
            }
        }

        protected void NamedMoveHandler(Object Sender, GatedEventBase ThisEvent, CommonApp.NamedMoveArgs arg)
        {
            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "NamedMoveHandler ");
                BaseMessage Msg = new NamedMove()
                {
                    Location = (VulcanInterfaceMessages.NamedLocations)arg.Location,
                    MoveCompleted = arg.MoveCompleted
                };
                Comms.QueueMessage(Msg);
            }
        }

        protected void TiltPartsPistonHandler(Object Sender, GatedEventBase ThisEvent, CommonApp.TiltArgs args)
        {
            if (Sender != this)
            {
                CommonEvents.DebugLog(this, "TiltPartsPistonHandler ");
                BaseMessage Msg = new TiltPartsPiston()
                {
                    TiltDirection = (VulcanInterfaceMessages.eTiltSide)args.TiltSide,
                    TiltUp = args.TiltUp,
                    StartTilting = args.StartTilting,
                    TiltAmount = args.TiltAmount,
                    Jog = args.Jog
                };
                Comms.QueueMessage(Msg);
            }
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