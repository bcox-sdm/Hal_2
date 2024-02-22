using Common.GatedEvents;
using System;
using System.Reflection;
using System.Threading.Tasks;

namespace Common.Events
{
    public class CommonEvents
    {
        // Event Declarations

        // ControllerAgito Events

        public static GatedEventWithArgs<MonitorArgs>       MonitorItem;                // Received. Register an item to be monitored
        public static GatedEventWithArgs<MonitorArgs>       MonitorMethod;              // Received. Register a method to be run during the monitor loop
        public static GatedEventWithArgs<BoolArgs>          IsPrinting;
        public static GatedEventWithArgs<BoolArgs>          IsPaused;
        public static GatedEventWithArgs<BoolArgs>          EnableDataLogging;          // True to enable, false to disable
        public static GatedEventWithArgs<StringArgs>        FileBeingPrinted;           // Complete Path and name of file being process without extension
        public static GatedEventWithArgs<IntStringArgs>     DataLoggingHeaderText;      // Text to add to description in each data logger file for the Controller number specified

        // Toolhead Events

        public static GatedEventWithArgs<MovementArgs>      StartMove;                  // Received. Start to move an axis as specified, event will complete as soon as move started 
        public static GatedEventWithArgs<MovementArgs>      StartMoveRelative;          // Received. Start to move an axis relative to current position, event will complete as soon as move started 
        public static GatedEventWithArgs<MovementArgs>      StartIndMove;               // Received. Start to move a linked axis independently as specified, event will complete as soon as move started 
        public static GatedEventWithArgs<MovementArgs>      StartIndMoveRelative;       // Received. Start to move a linked axis independently relative to current position, event will complete as soon as move started 
        public static GatedEventWithArgs<MovementArgs>      WaitForMove;                // Received. Wait for move to complete.  Event will block until move is complete
        public static GatedEventWithArgs<GantryMoveArgs>    GantryMove;                 // Received. Move multiple axes as specified, event will complete as soon as move started 
        public static GatedEventWithArgs<GantryMoveArgs>    WaitForGantryMove;          // Received. Wait for motion to complete
        public static GatedEventWithArgs<BoolArgs>          InMotion;                   // Sent when IsMotion Status Changes. True if any axes in any toolhead is in motion
        public static GatedEventWithArgs<IntDoubleArgs>     Position;                   // IntDoubleArgs, I: axis number (1-based), D: value)
        public static GatedEventWithArgs<IntDoubleArgs>     ExtruderPosition;           // IntDoubleArgs, I: toolhead number (0-based), D: value)
        public static GatedEventWithArgs<IntDoubleArgs>     Velocity;                   // IntDoubleArgs, I: axis number (1-based), D: value)
        public static GatedEventWithArgs<IntDoubleArgs>     Current;                    // IntDoubleArgs, I: axis number (1-based), D: value)
        public static GatedEventWithArgs<IntDoubleArgs>     PositionError;              // IntDoubleArgs, I: axis number (1-based), D: value)

        // Hardware Events

        public static GatedEventWithArgs<MonitorActionArgs> MonitorAction;              // Register something to be monitored
        public static GatedEventWithArgs<MonitorActionArgs> AlarmMonitorAction;         // Register alarm to be monitored
        public static GatedEventWithArgs<DigitalStateArgs>  BuildVolumeDoorOpen;

        // System Events

        public static GatedEventWithArgs<BaseArgs>          EventCancelled;             // Sent when event cancelled  BaseArgs.SequenceNo contains SequenceNo of event cancelled
        public static GatedEvent                            GUIReady;                   // Sent by GUI when it is ready for operation
        public static GatedEventWithArgs<HseEventArgs>      HseEvent;
        public static GatedEventWithArgs<HseEventArgs>      TriagedEvent;
        public static GatedEvent                            ResetEventLatch;            // Will reset event latch
        public static GatedEvent                            HardwareComplete;           // Sent at initialization.  Models should gate event until all hardware-related initialization events are finished.


        public static GatedEvent HardInit;                                              // Initialize processor and start completely over.  All event and gate subscriptions will be re-initialized.
        public static GatedEvent SoftInit;                                              // Should reinitialize all device models with exception of subscribing to events and gates.
                                                                                        // Settings will already be pre-loaded. Errors should be reported, but it should be assumed that other models
                                                                                        // are not active until an event is received from one.  Full operation proceeds after the InitComplete Event is processed.
        public static GatedEvent SoftInitMachine;                                       // Restart events processors and then generate SoftInit Sequence
                                                                                        // Errors should be reported, but it should be assumed that other models are not active until an event is received
                                                                                        // from one.  Full operation proceeds after the InitComplete Event is processed.
        public static GatedEvent IOInitComplete;                                        // IO engine is done initializing. All IO models should gate this event until they are done initializing, whether
                                                                                        // successful (enter idle state) or not (enter fault state).
        public static GatedEvent SoftInitComplete;                                      // Sent after all models have finished initializing.  All models should gate this event until they are done initializing,
                                                                                        // whether successful (enter idle state) or not (enter fault state).
        public static GatedEvent                            SetupComplete;              // MachineSetup complete
        public static GatedEventWithArgs<BoolArgs>          IsAborted;                  // Sent when IsAborted Status Changes. True if aborted

        public static GatedEventWithArgs<StartArgs>         Start;                      // Models should move to "Operating" state and commence building a part. Models that potentially might not be read to build immediately should gate this event.
                                                                                        // String contains the build file to be built
                                                                                        // Information/action servers should be ready to receive a command event before gate is released.
        public static GatedEvent                            Pause;                      // Models should pause building, but be ready to resume
        public static GatedEventWithArgs<ResumeArgs>        Resume;                     // Models should resume as per argument specified

        public static GatedEventWithArgs<ErrorEventArgs>    Error;                      // Error notification
        public static GUIThreadEvent<ErrorListUpdateArgs>   ErrorListUpdate;            // Error notification to GUI
        public static GUIThreadEvent<EventUpdateArgs>       EventUpdate;                // Update Event list on UI thread
        public static GUIThreadEvent<EventUpdateArgs>       GateUpdate;                 // Update Gate list on UI thread
        public static GUIThreadEvent<EventUpdateArgs>       StateUpdate;                // Update Current State of this model listed on UI Thread

        //public static GatedEventWithArgs<IOEventArgs>   RequestValue;                   // Request an event conveying current value to be sent for event specified.  Value will be sent out as a normal event.
        public static GatedEvent                            Terminate;                  // Models should terminate immediately, no matter what state they are in.  Shutdown any hardware devices opened unless some action may be requested by other models.
        public static GatedEvent                            TerminateMachine;           // Sent by gui to machine to terminate the API or by the API to terminate itself.
        public static GatedEvent                            TerminateComplete;          // Sent when all modules have received and processed the Terminate event.  
                                                                                        // Models should gate this event until they have completed shutdown or queued up all events necessary to shutdown.
                                                                                        // Some models that process events for other models (eg. I/O Expansion) should not shutdown until their Dispose()
                                                                                        // routine is called Event processor will be shutdown once this event (and all other events in the queue) are processed
        public static GatedEventWithArgs<PrinterStateArgs>  PrinterState;               // Current printer state sent when changed
        public static GatedEventWithArgs<SafetyStatusArgs>  SafetyStatus;
        public static GatedEventWithArgs<WaitForEventArgs>  WaitForThisTaskToFinish;
                                                                                        // Trigger AutoResetEvent specified when event processed
        public static GatedEventWithArgs<CallBackArgs>      CallBack;                   // Execute call back function when event processed

        // EventBridge Model

        public static GatedEventWithArgs<BridgeInfoArgs>    BridgeInfo;                 // Information to set up event bridge

        // Printer Model

        public static GatedEvent                            Connect;                    // Connect to machine and all devices
        public static GatedEvent                            Disconnect;                 // Disconnect machine and all devices
        //public static GatedEventWithArgs<IntStringArgs>     SetRegisterInt;             // Received.  Set register S to I
        //public static GatedEventWithArgs<BoolStringArgs>    SetRegisterBool;            // Received.  Set register S to B

        public static GatedEventWithArgs<DoubleArgs>        H0Temperature;              // DoubleArgs, Report Temperature, Deg C
        public static GatedEventWithArgs<DoubleArgs>        H0TargetTemperature;        // DoubleArgs, Report Temperature, Deg C
        public static GatedEventWithArgs<DoubleArgs>        H1Temperature;              // DoubleArgs, Report Temperature, Deg C
        public static GatedEventWithArgs<DoubleArgs>        H1TargetTemperature;        // DoubleArgs, Report Temperature, Deg C
        public static GatedEventWithArgs<DoubleArgs>        VacuumPressure;             // DoubleArgs, Report Vacuum Pressure, kPa
        public static GatedEventWithArgs<Int2String2Args>   MotorOn;                    // Int2String2Args, 
        public static GatedEventWithArgs<IntArgs>           ActiveToolhead;             // IntArgs, 
        public static GatedEventWithArgs<IntArgs>           H0PartFanDuty;              // IntArgs, 
        public static GatedEventWithArgs<IntArgs>           H1PartFanDuty;              // IntArgs, 
        public static GatedEventWithArgs<Int2String2Args>   PartFanEnable;              // Int2String2Args, 
        public static GatedEventWithArgs<BoolArgs>          TouchSensed;                // BoolArgs
        public static GatedEventWithArgs<BoolArgs>          TouchSensed1;               // BoolArgs
        public static GatedEventWithArgs<IntBoolArgs>       ToolHeadRelayOn;            // IntBoolArgs
        public static GatedEventWithArgs<IntArgs>           HomingStatX;                // IntArgs, 
        public static GatedEventWithArgs<IntArgs>           HomingStatY;                // IntArgs, 
        public static GatedEventWithArgs<IntArgs>           HomingStatZ;                // IntArgs, 
        public static GatedEventWithArgs<DoubleArgs>        KValue;                     // DoubleArgs, 
        public static GatedEventWithArgs<Int2String2Args>   ControllerFault;            // Int2String2Args, 
        public static GatedEventWithArgs<IntIntArgs>        HWProtectBits;              // IntIntArgs
        public static GatedEventWithArgs<IntIntArgs>        StatusRegister;             // IntIntArgs
        public static GatedEventWithArgs<IntIntArgs>        CiStatus1;                  // IntIntArgs
        public static GatedEventWithArgs<IntArgs>           JammingCounter;             // IntArgs
        public static GatedEventWithArgs<Int2String2Args>   MotionReason;               // Int2String2Args, 
        public static GatedEventWithArgs<Int2String2Args>   MotionStatus;               // Int2String2Args, 
        public static GatedEventWithArgs<IntIntArgs>        MapType;                    // IntIntArgs, 
        public static GatedEventWithArgs<SelectTabArgs>     SelectTab;                  // SelectTabArgs
        public static GatedEventWithArgs<BoolArgs>          DisplayStatusWindow;        // Display Status window if true, Hide otherwise

        public static GatedEventWithArgs<BoolArgs>          InnerBedHeaterEnabled;      // BoolArgs
        public static GatedEventWithArgs<DoubleArgs>        InnerBedHeaterSetpoint;     // DoubleArgs, Deg C
        public static GatedEventWithArgs<DoubleArgs>        InnerBedHeaterTemperature;  // DoubleArgs, Deg C

        public static GatedEventWithArgs<BoolArgs>          OuterBedHeaterEnabled;      // BoolArgs
        public static GatedEventWithArgs<DoubleArgs>        OuterBedHeaterSetpoint;     // DoubleArgs, Deg C
        public static GatedEventWithArgs<DoubleArgs>        OuterBedHeaterTemperature;  // DoubleArgs, Deg C

        public static GatedEventWithArgs<BoolArgs>          InfraredHeater1Enabled;     // BoolArgs
        public static GatedEventWithArgs<DoubleArgs>        InfraredHeater1Setpoint;    // DoubleArgs, Deg C
        public static GatedEventWithArgs<DoubleArgs>        InfraredHeater1Temperature; // DoubleArgs, Deg C

        public static GatedEventWithArgs<BoolArgs>          InfraredHeater2Enabled;     // BoolArgs
        public static GatedEventWithArgs<DoubleArgs>        InfraredHeater2Setpoint;    // DoubleArgs, Deg C
        public static GatedEventWithArgs<DoubleArgs>        InfraredHeater2Temperature; // DoubleArgs, Deg C

        public static GatedEventWithArgs<DigitalStateArgs>  RedBuildVolumeLightOn;      // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  GreenBuildVolumeLightOn;    // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  YellowBuildVolumeLightOn;   // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  Alarm1LightOn;              // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  Alarm2LightOn;              // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  SpareLightOn;               // DigitalStateArgs

        public static GatedEventWithArgs<DigitalStateArgs>  Dryer1On;                   // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  Dryer2On;                   // DigitalStateArgs

        public static GatedEventWithArgs<DigitalStateArgs>  Canister0Closed;            // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  Canister1Closed;            // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  Canister2Closed;            // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  Canister3Closed;            // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  Canister4Closed;            // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  Canister5Closed;            // DigitalStateArgs

        public static GatedEventWithArgs<DigitalStateArgs>  Button1Pressed;             // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  Button2Pressed;             // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  Button3Pressed;             // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  Button4Pressed;             // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  Button5Pressed;             // DigitalStateArgs
        public static GatedEventWithArgs<DigitalStateArgs>  Button6Pressed;             // DigitalStateArgs

        public static GatedEventWithArgs<IntArgs>           PwmBlower1Frequency;        // IntArgs, 
        public static GatedEventWithArgs<BoolArgs>          PwmBlower1Enabled;          // BoolArgs
        public static GatedEventWithArgs<DoubleArgs>        PwmBlower1DutyCycle;        // DoubleArgs, 

        public static GatedEventWithArgs<IntArgs>           PwmBlower2Frequency;        // IntArgs, 
        public static GatedEventWithArgs<BoolArgs>          PwmBlower2Enabled;          // BoolArgs
        public static GatedEventWithArgs<DoubleArgs>        PwmBlower2DutyCycle;        // DoubleArgs, 

        public static GatedEventWithArgs<IntArgs>           PwmLight1Frequency;         // IntArgs, 
        public static GatedEventWithArgs<BoolArgs>          PwmLight1Enabled;           // BoolArgs
        public static GatedEventWithArgs<DoubleArgs>        PwmLight1DutyCycle;         // DoubleArgs, 

        public static GatedEventWithArgs<IntArgs>           PwmLight2Frequency;         // IntArgs, 
        public static GatedEventWithArgs<BoolArgs>          PwmLight2Enabled;           // BoolArgs
        public static GatedEventWithArgs<DoubleArgs>        PwmLight2DutyCycle;         // DoubleArgs, 

        public static GatedEventWithArgs<IntArgs>           PwmFan1Frequency;           // IntArgs, 
        public static GatedEventWithArgs<BoolArgs>          PwmFan1Enabled;             // BoolArgs
        public static GatedEventWithArgs<DoubleArgs>        PwmFan1DutyCycle;           // DoubleArgs, 

        public static GatedEventWithArgs<IntArgs>           PwmFan2Frequency;           // IntArgs, 
        public static GatedEventWithArgs<BoolArgs>          PwmFan2Enabled;             // BoolArgs
        public static GatedEventWithArgs<DoubleArgs>        PwmFan2DutyCycle;           // DoubleArgs, 

        public static GatedEventWithArgs<IntArgs>           PwmFan3Frequency;           // IntArgs, 
        public static GatedEventWithArgs<BoolArgs>          PwmFan3Enabled;             // BoolArgs
        public static GatedEventWithArgs<DoubleArgs>        PwmFan3DutyCycle;           // DoubleArgs, 

        public static GatedEventWithArgs<IntArgs>           PwmFan4Frequency;           // IntArgs, 
        public static GatedEventWithArgs<BoolArgs>          PwmFan4Enabled;             // BoolArgs
        public static GatedEventWithArgs<DoubleArgs>        PwmFan4DutyCycle;           // DoubleArgs, 

        public static GatedEventWithArgs<IntArgs>           PwmFan5Frequency;           // IntArgs, 
        public static GatedEventWithArgs<BoolArgs>          PwmFan5Enabled;             // BoolArgs
        public static GatedEventWithArgs<DoubleArgs>        PwmFan5DutyCycle;           // DoubleArgs, 

        public static GatedEventWithArgs<IntArgs>           PwmFan6Frequency;           // IntArgs, 
        public static GatedEventWithArgs<BoolArgs>          PwmFan6Enabled;             // BoolArgs
        public static GatedEventWithArgs<DoubleArgs>        PwmFan6DutyCycle;           // DoubleArgs, 

        public static GatedEventWithArgs<BoolArgs>          IOBoardConnected;           // BoolArgs

        public static GatedEventWithArgs<IntIntArgs>        CanisterStatus;             // IntIntArgs
        public static GatedEventWithArgs<IntBoolArgs>       CanisterHeadStatus;         // IntBoolArgs
        public static GatedEventWithArgs<IntBoolArgs>       CanisterUpperSensor;        // IntBoolArgs
        public static GatedEventWithArgs<IntDoubleArgs>     CanisterTorque;             // IntDoubleArgs
        public static GatedEventWithArgs<IntDoubleArgs>     CanisterTorqueSetpoint;     // IntDoubleArgs
        public static GatedEventWithArgs<IntDoubleArgs>     CanisterTorqueAverage;      // IntDoubleArgs
        public static GatedEventWithArgs<IntIntArgs>        CanisterVendorState;        // IntIntArgs

        public static GatedEventWithArgs<DoubleArgs>        T0ZOffset;                  // DoubleArgs
        public static GatedEventWithArgs<DoubleArgs>        T1ZOffset;                  // DoubleArgs
        public static GatedEventWithArgs<DoubleArgs>        T1XOffset;                  // DoubleArgs
        public static GatedEventWithArgs<DoubleArgs>        T1YOffset;                  // DoubleArgs

       // Event Helper properties and methods

        public static TaskFactory uiFactory;            // Should be initialized to the task running the UI at initialization time by somone running on the UI thread. 
                                                        //      eg. uiFactory = new TaskFactory(TaskScheduler.FromCurrentSynchronizationContext());

        public static EventProcessor Processor;         // Primary control queue
        public static EventProcessor DataProcessor;     // Control queue for vector data.  Will only have a single thread for data being drawn and will block when a certain amount is in memory to avoid overrun
                                                        //   Having this in a separate queue will not interrupt control events when the scanner is bottlenecking the process

        private static bool _UpdateEventUI = false;
        public static bool UpdateEventUI { get { return _UpdateEventUI; } set { _UpdateEventUI = value; } }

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
                    Logger.WriteDebug("Initializing" + s);
                }
                else
                {
                    Logger.WriteDebug(Field.Name+" Not an event");
                }
                i++;
            }
        }

        public static void DebugLog(IDescribe Sender, string ActionDesc) 
        { 
            if (UpdateEventUI)
                Processor.AddTask(new TaskEvent<EventUpdateArgs>(Sender, EventUpdate, new EventUpdateArgs(Sender.Describe(), ActionDesc)) { LogThis = false });

            if (IsDebugLogging)
                Logger.WriteDebug($"Sender: {Sender.Describe()}, {ActionDesc}");
        }
    }
}
