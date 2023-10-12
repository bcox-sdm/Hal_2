using Common.GatedEvents;
using System;
using System.Reflection;
using System.Threading.Tasks;


namespace Common.Events
{
    public enum gEventID
    {
        PrinterState = 1,
        Position,                       // IntDoubleArgs, I: axis number (1-based), D: value)
        ExtruderPosition,               // IntDoubleArgs, I: toolhead number (0-based), D: value)
        Velocity,                       // IntDoubleArgs, I: axis number (1-based), D: value)
        Current,                        // IntDoubleArgs, I: axis number (1-based), D: value)
        PositionError,                  // IntDoubleArgs, I: axis number (1-based), D: value)
        H0Temperature,                  // DoubleArgs, Report Temperature, Deg C
        H0TargetTemperature,            // DoubleArgs, Report Temperature, Deg C
        H1Temperature,                  // DoubleArgs, Report Temperature, Deg C
        H1TargetTemperature,            // DoubleArgs, Report Temperature, Deg C
        VacuumPressure,                 // DoubleArgs, Report Vacuum Pressure, kPa
        MotorOn,                        // Int2String2Args, 
        ActiveToolhead,                 // IntArgs, 
        H0PartFanDuty,                  // IntArgs, 
        H1PartFanDuty,                  // IntArgs, 
        PartFanEnable,                  // Int2String2Args, 
        TouchSensed,                    // BoolArgs
        TouchSensed1,                   // BoolArgs
        ToolHeadRelayOn,                // IntBoolArgs
        HomingStatX,                    // IntArgs, 
        HomingStatY,                    // IntArgs, 
        HomingStatZ,                    // IntArgs, 
        KValue,                         // DoubleArgs, 
        ControllerFault,                // Int2String2Args, 
        HWProtectBits,                  // IntIntArgs
        StatusRegister,                 // IntIntArgs
        CiStatus1,                      // IntIntArgs
        JammingCounter,                 // IntArgs
        MotionReason,                   // Int2String2Args, 
        MotionStatus,                   // Int2String2Args, 
        SelectTab,                      // SelectTabArgs
        DisplayStatusWindow,            // Display Status window if true, Hide otherwise

        InnerBedHeaterEnabled,          // BoolArgs
        InnerBedHeaterSetpoint,         // DoubleArgs, Deg C
        InnerBedHeaterTemperature,      // DoubleArgs, Deg C

        OuterBedHeaterEnabled,          // BoolArgs
        OuterBedHeaterSetpoint,         // DoubleArgs, Deg C
        OuterBedHeaterTemperature,      // DoubleArgs, Deg C

        InfraredHeater1Enabled,         // BoolArgs
        InfraredHeater1Setpoint,        // DoubleArgs, Deg C
        InfraredHeater1Temperature,     // DoubleArgs, Deg C

        InfraredHeater2Enabled,         // BoolArgs
        InfraredHeater2Setpoint,        // DoubleArgs, Deg C
        InfraredHeater2Temperature,     // DoubleArgs, Deg C

        RedBuildVolumeLightOn,          // DigitalStateArgs
        GreenBuildVolumeLightOn,        // DigitalStateArgs
        YellowBuildVolumeLightOn,       // DigitalStateArgs
        Alarm1LightOn,                  // DigitalStateArgs
        Alarm2LightOn,                  // DigitalStateArgs
        SpareLightOn,                   // DigitalStateArgs

        Dryer1On,                       // DigitalStateArgs
        Dryer2On,                       // DigitalStateArgs

        Canister0Closed,                // DigitalStateArgs
        Canister1Closed,                // DigitalStateArgs
        Canister2Closed,                // DigitalStateArgs
        Canister3Closed,                // DigitalStateArgs
        Canister4Closed,                // DigitalStateArgs
        Canister5Closed,                // DigitalStateArgs

        Button1Pressed,                 // DigitalStateArgs
        Button2Pressed,                 // DigitalStateArgs
        Button3Pressed,                 // DigitalStateArgs
        Button4Pressed,                 // DigitalStateArgs
        Button5Pressed,                 // DigitalStateArgs
        Button6Pressed,                 // DigitalStateArgs

        PwmBlower1Frequency,            // IntArgs, 
        PwmBlower1Enabled,              // BoolArgs
        PwmBlower1DutyCycle,            // DoubleArgs, 

        PwmBlower2Frequency,            // IntArgs, 
        PwmBlower2Enabled,              // BoolArgs
        PwmBlower2DutyCycle,            // DoubleArgs, 

        PwmLight1Frequency,             // IntArgs, 
        PwmLight1Enabled,               // BoolArgs
        PwmLight1DutyCycle,             // DoubleArgs, 

        PwmLight2Frequency,             // IntArgs, 
        PwmLight2Enabled,               // BoolArgs
        PwmLight2DutyCycle,             // DoubleArgs, 

        PwmFan1Frequency,               // IntArgs, 
        PwmFan1Enabled,                 // BoolArgs
        PwmFan1DutyCycle,               // DoubleArgs, 

        PwmFan2Frequency,               // IntArgs, 
        PwmFan2Enabled,                 // BoolArgs
        PwmFan2DutyCycle,               // DoubleArgs, 

        PwmFan3Frequency,               // IntArgs, 
        PwmFan3Enabled,                 // BoolArgs
        PwmFan3DutyCycle,               // DoubleArgs, 

        PwmFan4Frequency,               // IntArgs, 
        PwmFan4Enabled,                 // BoolArgs
        PwmFan4DutyCycle,               // DoubleArgs, 

        PwmFan5Frequency,               // IntArgs, 
        PwmFan5Enabled,                 // BoolArgs
        PwmFan5DutyCycle,               // DoubleArgs, 

        PwmFan6Frequency,               // IntArgs, 
        PwmFan6Enabled,                 // BoolArgs
        PwmFan6DutyCycle,               // DoubleArgs, 

        IOBoardConnected,               // BoolArgs

        CanisterStatus,                 // IntIntArgs

        T0ZOffset,                      // DoubleArgs
        T1ZOffset,                      // DoubleArgs
        T1XOffset,                      // DoubleArgs
        T1YOffset,                      // DoubleArgs
        MeasurePartPrepare,             // BaseArgs
        MeasurePartHeight,              // BaseArgs
    }

public class CommonEvents
    {
        // Event Declarations

        // Hardware Events

        public static GatedEventWithArgs<MonitorActionArgs> MonitorAction;              // Register something to be monitored
        public static GatedEventWithArgs<MonitorActionArgs> AlarmMonitorAction;         // Register alarm to be monitored
        public static GatedEventWithArgs<DigitalStateArgs>  BuildVolumeDoorOpen;

        // System Events

        public static GatedEventWithArgs<HseEventArgs>      HseEvent;
        public static GatedEventWithArgs<HseEventArgs>      TriagedEvent;
        public static GatedEvent                            ResetEventLatch;            // Will reset event latch


        public static GatedEvent HardInit;           // Initialize processor and start completely over.  All event and gate subscriptions will be re-initialized.
        public static GatedEvent SoftInit;           // Should reinitialize all device models with exception of subscribing to events and gates.
                                                     // Settings will already be pre-loaded. Errors should be reported, but it should be assumed that other models
                                                     // are not active until an event is received from one.  Full operation proceeds after the InitComplete Event is processed.
        public static GatedEvent SoftInitMachine;    // Restart events processors and then generate SoftInit Sequence
                                                     // Errors should be reported, but it should be assumed that other models are not active until an event is received
                                                     // from one.  Full operation proceeds after the InitComplete Event is processed.
        public static GatedEvent IOInitComplete;     // IO engine is done initializing. All IO models should gate this event until they are done initializing, whether
                                                     // successful (enter idle state) or not (enter fault state).
        public static GatedEvent SoftInitComplete;   // Sent after all models have finished initializing.  All models should gate this event until they are done initializing,
                                                     // whether successful (enter idle state) or not (enter fault state).

        public static GatedEventWithArgs<StartArgs> Start;                  // Models should move to "Operating" state and commence building a part. Models that potentially might not be read to build immediately should gate this event.
                                                                            // String contains the build file to be built
                                                                            // Information/action servers should be ready to receive a command event before gate is released.
        public static GatedEvent Pause;                                     // Models should pause building, but be ready to resume
        public static GatedEventWithArgs<ResumeArgs> Resume;                // Models should resume as per argument specified

        public static GatedEventWithArgs<ErrorEventArgs> Error;             // Error notification
        public static GUIThreadEvent<ErrorListUpdateArgs> ErrorListUpdate;  // Error notification to GUI
        public static GUIThreadEvent<EventUpdateArgs> EventUpdate;          // Update Event list on UI thread
        public static GUIThreadEvent<EventUpdateArgs> GateUpdate;           // Update Gate list on UI thread
        public static GUIThreadEvent<EventUpdateArgs> StateUpdate;          // Update Current State of this model listed on UI Thread

        //public static GatedEventWithArgs<IOEventArgs>   RequestValue;       // Request an event conveying current value to be sent for event specified.  Value will be sent out as a normal event.
        public static GatedEvent Terminate;                                 // Models should terminate immediately, no matter what state they are in.  Shutdown any hardware devices opened unless some action may be requested by other models.
        public static GatedEvent TerminateMachine;
        public static GatedEvent TerminateComplete;                         // Sent when all modules have received and processed the Terminate event.  
                                                                            // Models should gate this event until they have completed shutdown or queued up all events necessary to shutdown.
                                                                            // Some models that process events for other models (eg. I/O Expansion) should not shutdown until their Dispose()
                                                                            // routine is called Event processor will be shutdown once this event (and all other events in the queue) are processed
        public static PrinterStateEvent PrinterState;                       // Current printer state sent when changed
        public static SafetyStatusEvent SafetyStatus;
        public static GatedEventWithArgs<WaitForEventArgs> WaitForThisTaskToFinish;
                                                                            // Trigger AutoResetEvent specified when event processed
        public static GatedEventWithArgs<CallBackArgs>  CallBack;           // Execute call back function when event processed

        // Event Helper properties and methods

        public static TaskFactory uiFactory;            // Should be initialized to the task running the UI at initialization time by somone running on the UI thread. 
                                                        //      eg. uiFactory = new TaskFactory(TaskScheduler.FromCurrentSynchronizationContext());

        public static EventProcessor Processor;         // Primary control queue
        public static EventProcessor DataProcessor;     // Control queue for vector data.  Will only have a single thread for data being drawn and will block when a certain amount is in memory to avoid overrun
                                                        //   Having this in a separate queue will not interrupt control events when the scanner is bottlenecking the process

        private static bool _IsLogging = true;
        public static bool IsLogging { get { return _IsLogging; } set { _IsLogging = value; } }

        private static bool _IsDebugLogging = true;
        public static bool IsDebugLogging { get { return _IsDebugLogging; } set { _IsDebugLogging = value; } }

        private static bool _AllowNormalFaultProcessing = true;
        public static bool AllowNormalFaultProcessing { get { return _AllowNormalFaultProcessing; } set { _AllowNormalFaultProcessing = value; } }

        public delegate void GUIThreadSoftInitHandler();
        public static event GUIThreadSoftInitHandler GUIThreadSoftInit;

        public static void DoGuiThreadSoftInit()
        {
            if (GUIThreadSoftInit != null)
                GUIThreadSoftInit(); 
        }

        public static void InitializeEvents(Type EventContainer, bool ProcessOnUIThread = false)
        {
            FieldInfo[] Fields = EventContainer.GetFields();
            int i = 0;
            foreach (FieldInfo Field in Fields)
            {
                Type BaseType = Field.FieldType.BaseType;
                if (BaseType == null)
                {
                    Logger.WriteDebug(Field.Name+" Not an event");
                }
                else if ((BaseType == typeof(GatedEventBase)) || (BaseType.BaseType == typeof(GatedEventBase)))
                {
                    string s = Field.Name;
                    GatedEventBase NewEvent = (GatedEventBase)Activator.CreateInstance(Field.FieldType, Field.Name);
                    NewEvent.ProcessOnUIThread |= ProcessOnUIThread;// Create event and assign thread to process on
                    Field.SetValue(Field, NewEvent);                // Assign to static event pointer
                    Logger.WriteDebug(s);
                }
                else
                {
                    Logger.WriteDebug(Field.Name+" Not an event");
                }
                i++;
            }
        }

        public static void LogEvent(IDescribe Sender, string ActionDesc)
        {
            DateTime time = DateTime.Now;
            Sender.Log(ActionDesc);
            if (IsLogging)
            {
                //bdcProcessor.AddTask(new TaskEvent(Sender, EventUpdate, new EventUpdateArgs(Sender.Describe(), ActionDesc)) { LogThis = false });
            }
        }

        public static void DebugLog(IDescribe Sender, string ActionDesc) 
        { 
            if (IsDebugLogging)
                LogEvent(Sender, ActionDesc);
        }
    }
}
