using System;
using System.Reflection;
using System.Xml.Linq;

using VulcanInterfaceMessages;
using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using Device_Comms_NetMQ;

using BoolArgs = Common.Events.BoolArgs;
using DoubleArgs = Common.Events.DoubleArgs;

namespace Model_Vulcan_Gui
{
    public class VulcanGui : ModelBase
    {
        private enum ErrorCodes
        {
            PlaceHolder = 14000,
            MissingMessageDeclaration = 14001,
        }

        public override bool Faulted { get { return false; } }      // Model doesn't have a fault state

        private bool _disposed;

        private CommsNetMQ Comms;

        public string PublisherEndpoint { get; set; }
        public string PullEndpoint { get; set; }

        public VulcanGui(string Name) : base(Name)
        {
            Comms = new CommsNetMQ(this, typeof(VulcanInterfaceMessageIds), VulcanInterfaceMessages.VulcanInterfaceMessagesReflection.Descriptor);

            SubscribeToEvents(typeof(CommonEvents));
            SubscribeToEvents(typeof(AppEvents));

            AppEvents.MachineStatus.Event += MachineStatusHandler;
            AppEvents.MachineInfoRequest.Event += MachineInfoRequestHandler;
            AppEvents.JobFileReady.Event += JobFileReadyHandler;
            AppEvents.JobStartReady.Event += JobStartReadyHandler;
            AppEvents.NamedMove.Event += NamedMoveHandler;
            AppEvents.MovePartsPistonToLimit.Event += MovePartsPistonToLimitHandler;
            AppEvents.LayerData.Event += LayerDataHandler;
            AppEvents.DrawArc.Event += DrawArcHandler;
            AppEvents.PrepareBuild.Event += PrepareBuildHandler;
            CommonEvents.BuildComplete.Event += BuildCompleteHandler;
            AppEvents.LaserInfo.Event += LaserInfoHandler;
            AppEvents.LaserChangeStatus.Event += LaserChangeStatusHandler;
            AppEvents.LaserControl.Event += LaserControlHandler;
            AppEvents.LaserPowerSetPoint.Event += LaserPowerSetPointHandler;
            AppEvents.LaserCurrentPower.Event += LaserCurrentPowerHandler;
            AppEvents.PointerLaserPowerOn.Event += PointerLaserPowerOnHandler;
            AppEvents.PointerLaserPowerSetPoint.Event += PointerLaserPowerSetPointHandler;
            AppEvents.PyroData.Event += PyroDataHandler;
            AppEvents.CalibrationData.Event += CalibrationDataHandler;
            AppEvents.GalvoCalLaserScan.Event += GalvoCalLaserScanHandler;
            AppEvents.GalvoCalBeginTestPhase.Event += GalvoCalBeginTestPhaseHandler;
            AppEvents.GalvoCalHoleData.Event += GalvoCalHoleDataHandler;
            AppEvents.GalvoCalProcessingStatus.Event += GalvoCalProcessingStatusHandler;

            CommonEvents.ErrorListUpdate.Event += ErrorListUpdateHandler;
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
                        log.Debug(Field.Name);
                        dynamic EventBase = Field.GetValue(Field);
                        SubscribeToEvent(Field.Name, EventBase, MsgType);
                    }
                    else
                        log.Debug(Field.Name + " Not a proto message");
                }
                else
                {
                    log.Debug(Field.Name+" Not an event");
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

        private void SubscribeToEvent(string eventName, GatedEventWithArgs<Common.Events.IntArgs> e, Type MsgType)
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
                        if (args.ChangeCompleted)
                        {
                            DigOutArgs Args = new DigOutArgs() { BooleanValue = args.On, ChangeCompleted = args.ChangeCompleted };
                            QueueMessage(MsgType, Args);
                        }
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
                        if (args.ChangeCompleted)
                        {
                            AnalogOutArgs Args = new AnalogOutArgs() { DoubleValue = args.Value, ChangeCompleted = args.ChangeCompleted };
                            QueueMessage(MsgType, Args);
                        }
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
                        if (args.ChangeCompleted)
                        {
                            var Args = new VulcanInterfaceMessages.IntOutArgs() { IntValue = args.Value, ChangeCompleted = args.ChangeCompleted };
                            QueueMessage(MsgType, Args);
                        }
                    }
                };
        }

        private void SubscribeToEvent(string eventName, GatedEventWithArgs<CommonApp.MotionRptArgs> e, Type MsgType)
        {
            e.Event +=
                (sender, @event, args) =>
                {
                    if (sender != this)
                    {
                        VulcanInterfaceMessages.MotionRptArgs Args = new VulcanInterfaceMessages.MotionRptArgs
                        {
                            Position = args.Position,
                            IsMoving = args.IsMoving,
                            IsFaulted = args.IsFaulted
                        };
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
                            ChangeCompleted = args.ChangeCompleted,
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
            log.Debug("Not a recognized argument type for MsgType: " + MsgType.Name + ", EventName:" + eventName);
        }

        /// <summary>
        /// Queue up a message following pattern: Id, Args where Args is name of a submessage that contains the real data
        /// </summary>
        /// <param name="MsgType"></param>
        /// <param name="args"></param>
        public void QueueMessage(Type MsgType, object args)
        {
            BaseMessage Msg = Activator.CreateInstance(MsgType) as BaseMessage;

            if (Msg == null)
            {
                CommonEvents.Processor.AddTask(new TaskEvent(this, CommonEvents.Error, new ErrorEventArgs(MachineStates.Warning, Name, "", 
                                                             (uint)ErrorCodes.MissingMessageDeclaration,
                                                             Resource.ResourceManager.GetString(ErrorCodes.MissingMessageDeclaration.ToString()) + MsgType.ToString())));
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

        public override void SoftInit()
        {
        }

        protected void MachineStatusHandler(IDescribe Sender, GatedEventBase ThisEvent, MachineStatusArgs args)
        {
            if (Sender != this)
            {
                log.Debug("MachineStatusHandler: " + args.State);
                BaseMessage Msg = new MachineStatus() { Status = MachineStatus.MachineStatusFromOperationState(args.State) };
                Comms.QueueMessage(Msg);
            }
        }

        protected void MachineInfoRequestHandler(Object Sender, GatedEventBase ThisEvent, EventArgs args)
        {
            if (Sender == this)                                     // Event sender is who requested the info.  Is it me?
            {
                // todo report info.  Is there any info to report for this model?
            }
        }

        private void JobFileReadyHandler(IDescribe Sender, GatedEventBase ThisEvent, JobReadyArgs Args)
        {
            if (Sender != this)
            {
                log.Debug("EventHandler:" + ThisEvent.Describe() + ", args:" + Args.Describe());
                BaseMessage Msg = new JobFileReady() { JobId = Args.JobId, Filename = Args.Filename, Error = Args.Error };
                Comms.QueueMessage(Msg);
            }
        }

        private void JobStartReadyHandler(IDescribe Sender, GatedEventBase ThisEvent, JobReadyArgs Args)
        {
            if (Sender != this)
            {
                log.Debug("EventHandler:" + ThisEvent.Describe() + ", args:" + Args.Describe());
                BaseMessage Msg = new JobStartReady() { JobId = Args.JobId, Filename = Args.Filename, Error = Args.Error };
                Comms.QueueMessage(Msg);
            }
        }

        private void NamedMoveHandler(IDescribe Sender, GatedEventBase ThisEvent, NamedMoveArgs Args)
        {
            if (Sender != this)
            {
                log.Debug("NamedMoveHandler, event:" + ThisEvent.Describe() + ", args:" + Args.Describe());
                BaseMessage Msg = new NamedMove() { Location = (VulcanInterfaceMessages.NamedLocations)Args.Location };
                Comms.QueueMessage(Msg);
            }
        }

        private void MovePartsPistonToLimitHandler(IDescribe Sender, GatedEventBase ThisEvent, MoveToLimitArgs Args)
        {
            if (Sender != this)
            {
                log.Debug("MoveToLimit, event:" + ThisEvent.Describe() + ", args:" + Args.Describe());
                BaseMessage Msg = new MovePartsPistonToLimit() { MoveToForwardLimit = Args.MoveToForwardLimit, Done = Args.Done };
                Comms.QueueMessage(Msg);
            }
        }

        private void LayerDataHandler(IDescribe Sender, GatedEventBase ThisEvent, LayerDataArgs Args)
        {
            if (Sender != this)
            {
                //log.Debug("Event: " + ThisEvent.Describe() + ", layer: " + Args.LayerNo + ", Seq: " + Args.SequenceNo); // + ", args:" + Args.Describe());
                VulcanInterfaceMessages.LayerData Msg = new VulcanInterfaceMessages.LayerData(Args);
                Comms.QueueMessage(Msg);
            }
        }

        private void DrawArcHandler(IDescribe Sender, GatedEventBase ThisEvent, ArcArgs Args)
        {
            if (Sender != this)
            {
                //log.Debug("Event: " + ThisEvent.Describe() + ", layer: " + Args.LayerNo + ", Seq: " + Args.SequenceNo); // + ", args:" + Args.Describe());
                VulcanInterfaceMessages.DrawArc Msg = new VulcanInterfaceMessages.DrawArc(Args);
                Comms.QueueMessage(Msg);
            }
        }

        private void PrepareBuildHandler(IDescribe Sender, GatedEventBase ThisEvent, BuildDataArgs Args)
        {
            if (Sender != this)
            {
                log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
                PrepareBuild Msg = new PrepareBuild(Args);
                Comms.QueueMessage(Msg);
            }
        }

        private void BuildCompleteHandler(IDescribe Sender, GatedEventBase ThisEvent, BuildCompleteArgs Args)
        {
            if (Sender != this)
            {
                log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
                BuildComplete Msg = new BuildComplete(Args);
                Comms.QueueMessage(Msg);
            }
        }

        private void LaserInfoHandler(IDescribe Sender, GatedEventBase ThisEvent, LaserInfoArgs Args)
        {
            log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
            LaserInfo Msg = new LaserInfo();
            Msg.StuffValues(Args);
            Comms.QueueMessage(Msg);
        }

        private void LaserChangeStatusHandler(IDescribe Sender, GatedEventBase ThisEvent, LaserStatusArgs Args)
        {
            log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
            LaserChangeStatus Msg = new LaserChangeStatus();
            Msg.StuffValues(Args);
            Comms.QueueMessage(Msg);
        }

        private void LaserControlHandler(IDescribe Sender, GatedEventBase ThisEvent, LaserControlArgs Args)
        {
            log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
            LaserControl Msg = new LaserControl(Args);
            Comms.QueueMessage(Msg);
        }

        private void LaserCurrentPowerHandler(IDescribe Sender, GatedEventBase ThisEvent, LaserCurrentPowerArgs Args)
        {
            log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
            LaserCurrentPower Msg = new LaserCurrentPower();
            Msg.StuffValues(Args);
            Comms.QueueMessage(Msg);
        }

        private void LaserPowerSetPointHandler(IDescribe Sender, GatedEventBase ThisEvent, LaserPowerSetPointArgs Args)
        {
            log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
            LaserPowerSetPoint Msg = new LaserPowerSetPoint(Args);
            Comms.QueueMessage(Msg);
        }

        private void PointerLaserPowerOnHandler(IDescribe Sender, GatedEventBase ThisEvent, LaserPowerStateArgs Args)
        {
            log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
            PointerLaserPowerOn Msg = new PointerLaserPowerOn();
            Msg.StuffValues(Args);
            Comms.QueueMessage(Msg);
        }

        private void PointerLaserPowerSetPointHandler(IDescribe Sender, GatedEventBase ThisEvent, LaserPowerSetPointArgs Args)
        {
            log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
            PointerLaserPowerSetPoint Msg = new PointerLaserPowerSetPoint(Args);
            Comms.QueueMessage(Msg);
        }

        private void PyroDataHandler(IDescribe Sender, GatedEventBase ThisEvent, PyroDataArgs Args)
        {
            if (Args.DisplayData)
            {
                //log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
                PyroData Msg = new PyroData(Args);
                Comms.QueueMessage(Msg);
            }
        }

        private void CalibrationDataHandler(IDescribe Sender, GatedEventBase ThisEvent, CalibrationDataArgs Args)
        {
            log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
            CalibrationData Msg = new CalibrationData(Args);
            Comms.QueueMessage(Msg);
        }

        private void GalvoCalLaserScanHandler(IDescribe Sender, GatedEventBase ThisEvent, GalvoCalLaserScanArgs Args)
        {
            log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
            GalvoCalLaserScan Msg = new GalvoCalLaserScan(Args);
            Comms.QueueMessage(Msg);
        }

        private void GalvoCalBeginTestPhaseHandler(IDescribe Sender, GatedEventBase ThisEvent, GalvoCalBeginTestPhaseArgs Args)
        {
            log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
            GalvoCalBeginTestPhase Msg = new GalvoCalBeginTestPhase(Args);
            Comms.QueueMessage(Msg);
        }

        private void GalvoCalHoleDataHandler(IDescribe Sender, GatedEventBase ThisEvent, GalvoCalHoleDataArgs Args)
        {
            log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
            GalvoCalHoleData Msg = new GalvoCalHoleData(Args);
            Comms.QueueMessage(Msg);
        }

        private void GalvoCalProcessingStatusHandler(IDescribe Sender, GatedEventBase ThisEvent, GalvoCalProcessingStatusArgs Args)
        {
            log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
            GalvoCalProcessingStatus Msg = new GalvoCalProcessingStatus(Args);
            Comms.QueueMessage(Msg);
        }

        private void ErrorListUpdateHandler(IDescribe Sender, GatedEventBase ThisEvent, ErrorListUpdateArgs Args)
        {
            if (Sender != this)
            {
                log.Debug("Event: " + ThisEvent.Describe() + ", args:" + Args.Describe());
                var Msg = new ErrorListUpdate(Args);
                Comms.QueueMessage(Msg);
            }
        }

        public override void SaveSettings(XElement SettingsRoot = null)
        {
            XElement ModuleSettings = SettingsHandler.ReturnBranch(Name, SettingsRoot);
            SettingsHandler.SetValue("PublisherEndpoint", PublisherEndpoint, ModuleSettings);
            SettingsHandler.SetValue("PullEndpoint", PullEndpoint, ModuleSettings);
        }

        public override void RestoreSettings(XElement SettingsRoot = null)
        {
            string s;

            XElement ModuleSettings = SettingsHandler.ReturnBranch(Name, SettingsRoot);
            SettingsHandler.GetValue("PublisherEndpoint", out s, "tcp://127.0.0.1:3003", ModuleSettings); PublisherEndpoint = s;
            SettingsHandler.GetValue("PullEndpoint", out s, "tcp://127.0.0.1:3002", ModuleSettings); PullEndpoint = s;

            Comms.SetupOneToMany(PullEndpoint, PublisherEndpoint);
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
