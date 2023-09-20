using Common.GatedEvents;

namespace CommonApp.Events
{
    public static class AppEvents
    {
        // List all GatedEventBase Descendants existing in the application here

        public static PrinterStateEvent                     PrinterState;           // Current printer state sent when changed
        public static SafetyStatusEvent                     SafetyStatus;
        public static GatedEventWithArgs<IntDoubleArgs>     Position;               // I: axis number (1-based), D: value)
        public static GatedEventWithArgs<IntDoubleArgs>     ExtruderPosition;       // I: toolhead number (0-based), D: value)
        public static GatedEventWithArgs<IntDoubleArgs>     Velocity;               // I: axis number (1-based), D: value)
        public static GatedEventWithArgs<IntDoubleArgs>     Current;                // I: axis number (1-based), D: value)
        public static GatedEventWithArgs<IntDoubleArgs>     PositionError;          // I: axis number (1-based), D: value)
        public static GatedEventWithArgs<DoubleArgs>        H0Temperature;           // Report Temperature, Deg C
        public static GatedEventWithArgs<DoubleArgs>        H0TargetTemperature;     // Report Temperature, Deg C
        public static GatedEventWithArgs<DoubleArgs>        H1Temperature;           // Report Temperature, Deg C
        public static GatedEventWithArgs<DoubleArgs>        H1TargetTemperature;     // Report Temperature, Deg C
        public static GatedEventWithArgs<DoubleArgs>        VacuumPressure;          // Report Vacuum Pressure, kPa
        public static GatedEventWithArgs<Int2String2Args>   MotorOn;               
        public static GatedEventWithArgs<IntArgs>           ActiveToolhead;                
        public static GatedEventWithArgs<IntArgs>           PartFanDuty;                
        public static GatedEventWithArgs<IntArgs>           PartFan1Duty;                
        public static GatedEventWithArgs<Int2String2Args>   PartFanEnable;
        public static GatedEventWithArgs<BoolArgs>          TouchSensed;
        public static GatedEventWithArgs<BoolArgs>          TouchSensed1;
        public static GatedEventWithArgs<IntBoolArgs>       ToolHeadRelayOn;
        public static GatedEventWithArgs<IntArgs>           HomingStatX;                
        public static GatedEventWithArgs<IntArgs>           HomingStatY;                
        public static GatedEventWithArgs<IntArgs>           HomingStatZ;                
        public static GatedEventWithArgs<DoubleArgs>        KValue;
        public static GatedEventWithArgs<Int2String2Args>   ControllerFault;
        public static GatedEventWithArgs<IntIntArgs>        HWProtectBits;
        public static GatedEventWithArgs<IntIntArgs>        StatusRegister;
        public static GatedEventWithArgs<IntIntArgs>        CiStatus1;
        public static GatedEventWithArgs<IntArgs>           JammingCounter;
        public static GatedEventWithArgs<Int2String2Args>   MotionReason;
        public static GatedEventWithArgs<Int2String2Args>   MotionStatus;
        public static GatedEventWithArgs<HseEventArgs>      HseEvent;
        public static GatedEventWithArgs<HseEventArgs>      TriagedEvent;
        public static GatedEvent                            ResetEventLatch;            // Will reset event latch
        public static GatedEventWithArgs<SelectTabArgs>     SelectTab;
        public static GatedEventWithArgs<BoolArgs>          DisplayStatusWindow;        // Display Status window if true, Hide otherwise
        public static GatedEventWithArgs<DigitalStateArgs>  BuildVolumeDoorOpen;
        public static GatedEventWithArgs<MonitorActionArgs> MonitorAction;              // Register something to be monitored
        public static GatedEventWithArgs<MonitorActionArgs> AlarmMonitorAction;         // Register alarm to be monitored

        public static GatedEventWithArgs<BoolArgs>          InnerBedHeaterEnabled;  
        public static GatedEventWithArgs<DoubleArgs>        InnerBedHeaterSetpoint;     // Deg C
        public static GatedEventWithArgs<DoubleArgs>        InnerBedHeaterTemperature;  // Deg C

        public static GatedEventWithArgs<BoolArgs>          OuterBedHeaterEnabled;  
        public static GatedEventWithArgs<DoubleArgs>        OuterBedHeaterSetpoint;     // Deg C
        public static GatedEventWithArgs<DoubleArgs>        OuterBedHeaterTemperature;  // Deg C

        public static GatedEventWithArgs<BoolArgs>          InfraredHeater1Enabled;  
        public static GatedEventWithArgs<DoubleArgs>        InfraredHeater1Setpoint;    // Deg C
        public static GatedEventWithArgs<DoubleArgs>        InfraredHeater1Temperature; // Deg C

        public static GatedEventWithArgs<BoolArgs>          InfraredHeater2Enabled;  
        public static GatedEventWithArgs<DoubleArgs>        InfraredHeater2Setpoint;    // Deg C
        public static GatedEventWithArgs<DoubleArgs>        InfraredHeater2Temperature; // Deg C

        public static GatedEventWithArgs<DigitalStateArgs>  RedBuildVolumeLightOn;
        public static GatedEventWithArgs<DigitalStateArgs>  GreenBuildVolumeLightOn;
        public static GatedEventWithArgs<DigitalStateArgs>  YellowBuildVolumeLightOn;
        public static GatedEventWithArgs<DigitalStateArgs>  Alarm1LightOn;
        public static GatedEventWithArgs<DigitalStateArgs>  Alarm2LightOn;
        public static GatedEventWithArgs<DigitalStateArgs>  SpareLightOn;

        public static GatedEventWithArgs<DigitalStateArgs>  Dryer1On;
        public static GatedEventWithArgs<DigitalStateArgs>  Dryer2On;

        public static GatedEventWithArgs<DigitalStateArgs>  Canister0Closed;
        public static GatedEventWithArgs<DigitalStateArgs>  Canister1Closed;
        public static GatedEventWithArgs<DigitalStateArgs>  Canister2Closed;
        public static GatedEventWithArgs<DigitalStateArgs>  Canister3Closed;
        public static GatedEventWithArgs<DigitalStateArgs>  Canister4Closed;
        public static GatedEventWithArgs<DigitalStateArgs>  Canister5Closed;

        public static GatedEventWithArgs<DigitalStateArgs>  Button1Pressed;
        public static GatedEventWithArgs<DigitalStateArgs>  Button2Pressed;
        public static GatedEventWithArgs<DigitalStateArgs>  Button3Pressed;
        public static GatedEventWithArgs<DigitalStateArgs>  Button4Pressed;
        public static GatedEventWithArgs<DigitalStateArgs>  Button5Pressed;
        public static GatedEventWithArgs<DigitalStateArgs>  Button6Pressed;

        public static GatedEventWithArgs<IntArgs>           PwmBlower1Frequency;
        public static GatedEventWithArgs<BoolArgs>          PwmBlower1Enabled;  
        public static GatedEventWithArgs<DoubleArgs>        PwmBlower1DutyCycle;

        public static GatedEventWithArgs<IntArgs>           PwmBlower2Frequency;
        public static GatedEventWithArgs<BoolArgs>          PwmBlower2Enabled;  
        public static GatedEventWithArgs<DoubleArgs>        PwmBlower2DutyCycle;

        public static GatedEventWithArgs<IntArgs>           PwmLight1Frequency;
        public static GatedEventWithArgs<BoolArgs>          PwmLight1Enabled;  
        public static GatedEventWithArgs<DoubleArgs>        PwmLight1DutyCycle;

        public static GatedEventWithArgs<IntArgs>           PwmLight2Frequency;
        public static GatedEventWithArgs<BoolArgs>          PwmLight2Enabled;  
        public static GatedEventWithArgs<DoubleArgs>        PwmLight2DutyCycle;

        public static GatedEventWithArgs<IntArgs>           PwmFan1Frequency;
        public static GatedEventWithArgs<BoolArgs>          PwmFan1Enabled;  
        public static GatedEventWithArgs<DoubleArgs>        PwmFan1DutyCycle;

        public static GatedEventWithArgs<IntArgs>           PwmFan2Frequency;
        public static GatedEventWithArgs<BoolArgs>          PwmFan2Enabled;  
        public static GatedEventWithArgs<DoubleArgs>        PwmFan2DutyCycle;

        public static GatedEventWithArgs<IntArgs>           PwmFan3Frequency;
        public static GatedEventWithArgs<BoolArgs>          PwmFan3Enabled;  
        public static GatedEventWithArgs<DoubleArgs>        PwmFan3DutyCycle;

        public static GatedEventWithArgs<IntArgs>           PwmFan4Frequency;
        public static GatedEventWithArgs<BoolArgs>          PwmFan4Enabled;  
        public static GatedEventWithArgs<DoubleArgs>        PwmFan4DutyCycle;

        public static GatedEventWithArgs<IntArgs>           PwmFan5Frequency;
        public static GatedEventWithArgs<BoolArgs>          PwmFan5Enabled;  
        public static GatedEventWithArgs<DoubleArgs>        PwmFan5DutyCycle;

        public static GatedEventWithArgs<IntArgs>           PwmFan6Frequency;
        public static GatedEventWithArgs<BoolArgs>          PwmFan6Enabled;  
        public static GatedEventWithArgs<DoubleArgs>        PwmFan6DutyCycle;

        public static GatedEventWithArgs<BoolArgs>          IOBoardConnected;

        public static GatedEventWithArgs<IntIntArgs>        CanisterStatus;
        public static GatedEventWithArgs<DoubleMethodArgs>  LaserPowerControlMethod;

        public static GatedEventWithArgs<BoolArgs>          ShutterMode;
        public static GatedEventWithArgs<DoubleArgs>        ExposureTime;
        public static GatedEventWithArgs<BoolArgs>          FrameRateLimitEnable;
        public static GatedEventWithArgs<IntArgs>           FrameRateLimit;
        public static GatedEventWithArgs<BoolArgs>          BitDepth;
        public static GatedEventWithArgs<BoolArgs>          TriggerMode;
        public static GatedEventWithArgs<BoolArgs>          FrameRateEnable;
        public static GatedEventWithArgs<IntArgs>           HardwareTriggerFPS;
        public static GatedEventWithArgs<BoolArgs>          HardwareTriggerStart;
        public static GatedEventWithArgs<BoolArgs>          HardwareTriggerSingle;
        public static GatedEventWithArgs<AOIArgs>           LeftAOI;
        public static GatedEventWithArgs<AOIArgs>           RightAOI;
        public static GatedEventWithArgs<BoolArgs>          BlobProcessAsType;
        public static GatedEventWithArgs<DoubleArgs>        LowerThreshold;
        public static GatedEventWithArgs<DoubleArgs>        HigherThreshold;
        public static GatedEventWithArgs<BlobArgs>          BlobFound;
        public static GatedEventWithArgs<BoolArgs>          SendCameraImages;       // True if to video information to be shown on a gui
        public static GatedEventWithArgs<BoolArgs>          LeftCameraEnable;       // True if to enable left camera
        public static GatedEventWithArgs<BoolArgs>          RightCameraEnable;      // True if to enable right camera
        public static GatedEventWithArgs<BoolArgs>          EStopPressed;           // True if estop pressed
        public static GatedEventWithArgs<BoolArgs>          LaserEnable;            // True if laser enabled

        // ******************************************************
        //
        //  Stuff below here is from Vulcan, not used for 240

        // MachineMaker Events
        public static GatedEventWithArgs<String2Args>   LoadModule;                 // Received. Command to load a new module. s = Module Name, eg. LowerModule, s2 = ModuleId
        public static GatedEventWithArgs<String2Args>   UnloadModule;               // Received. Command to unload a module. s = Module Name, eg. LowerModule, s2 = ModuleId

        public static GatedEventWithArgs<DoubleArgs>    EvacuatePressureSetpoint;   // Sent/received when setpoint is changed by new material file or startup, Torr
        // Outside communication Events
        public static GatedEvent                        MachineInfoRequest;         // Received. Request all machine information

        // DataLogger Events   
        public static GatedEventWithArgs<LogDataArgs>   LogData;                    // Received when Monitored input Alarm status changes
        public static GatedEventWithArgs<DigitalOutArgs>LogMachineData;             // Log Machine data if true

        // Special Events
        public static GatedEvent                        NullEvent;                  // This event is a null event that should not be subscribed to, but can be "sent" 
                                                                                    //      from a state machine to itself to invoke a state machine when the state has 
        // Digital Inputs
        //public static IOPointEventWithArgs<BoolArgs>    GalvoAirFlowing;            // Sent. True - Flow detected
        //public static IOPointEventWithArgs<BoolArgs>    OpticalDoorOpen;            // Sent. True - Door Open
        //public static IOPointEventWithArgs<BoolArgs>    PyroCoolingFlowing;         // Sent. True - Flow detected
        //public static IOPointEventWithArgs<BoolArgs>    LeftCameraCoverOpen;        // Sent. True - Door Open
        //public static IOPointEventWithArgs<BoolArgs>    HeatExchangerFlowing;       // Sent. True - Flow detected
        //public static IOPointEventWithArgs<BoolArgs>    HighVoltageCabinetOpen;     // Sent. True - Door Open
        //public static IOPointEventWithArgs<BoolArgs>    OpticalEStopPressed;        // Sent. True - EStop pressed

        //public static IOPointEventWithArgs<BoolArgs>    UpperChamberEStopPressed;   // Sent. True - EStop pressed
        //public static IOPointEventWithArgs<BoolArgs>    LeftChamberDoorOpen;        // Sent. True - Door Open
        //public static IOPointEventWithArgs<BoolArgs>    RightChamberDoorOpen;       // Sent. True - Door Open
        //public static IOPointEventWithArgs<BoolArgs>    LowerChamberInPlace;        // Sent. True - Door Open
        //public static IOPointEventWithArgs<BoolArgs>    FeedHopperPinchOpen;        // Sent. True - Valve Open
        //public static IOPointEventWithArgs<BoolArgs>    IBCPinchOpen;               // Sent. True - Valve Open

        //public static IOPointEventWithArgs<BoolArgs>    DoorBypass;                 // Sent. True - Door bypass switch activated
        //public static IOPointEventWithArgs<BoolArgs>    LaserReady;                 // Sent. True - Laser is ready to lase (output from laser)
        //public static IOPointEventWithArgs<BoolArgs>    LaserEmissionOn;            // Sent. True - Laser is emitting energy (output from laser)
        //public static IOPointEventWithArgs<BoolArgs>    LaserAlarmOn;               // Sent. True - Laser alarm is on (output from laser)
        //public static IOPointEventWithArgs<BoolArgs>    FeedHopperHighLevel;        // Sent. Feed Hopper high level is asserted
        //public static IOPointEventWithArgs<BoolArgs>    FeedHopperLowLevel;         // Sent. Feed Low high level is asserted
        //public static IOPointEventWithArgs<BoolArgs>    FeedHopperEmptyLevel;       // Sent. Feed Empty high level is asserted

        //// Digital Outputs
        //public static IOPointEventWithArgs<DigitalOutArgs> O2SensorHeaterEnable;        // Received. True - Turn O2 Sensor Heater Power Supply on
        //public static IOPointEventWithArgs<DigitalOutArgs> BlueStackLightOn;            // Received. True - Light on
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenWindowReturnValve;       // Received. True - Open Valve
        //public static IOPointEventWithArgs<DigitalOutArgs> GreenStackLightOn;           // Received. True - Light on
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenAntiRecirculationValve;  // Received. True - Light on
        //public static IOPointEventWithArgs<DigitalOutArgs> YellowStackLightOn;          // Received. True - Light on
        //public static IOPointEventWithArgs<DigitalOutArgs> SetReturnBalancePinchValve;  // Received. True - Close Valve to position controlled by manual regulator
        //public static IOPointEventWithArgs<DigitalOutArgs> RedStackLightOn;             // Received. True - Light on

        //public static IOPointEventWithArgs<DigitalOutArgs> LowerChamberPowerEnable;     // Received. True - Close contactor
        //public static IOPointEventWithArgs<DigitalOutArgs> UnlockRightChamberDoor;      // Received. True - Unlock Door
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenDeflectionGasValve;      // Received. True - Open valve to enable deflection gas flow
        //public static IOPointEventWithArgs<DigitalOutArgs> UnlockLeftChamberDoor;       // Received. True - Unlock Door
        //public static IOPointEventWithArgs<DigitalOutArgs> VacuumPumpEnable;            // Received. True - Turn On vacuum pump
        //public static IOPointEventWithArgs<DigitalOutArgs> CalibrateChamberO2Sensor;    // Received. True - Calibrate Build Chamber O2 Sensor
        //public static IOPointEventWithArgs<DigitalOutArgs> UnlockLowerChamberDoor;      // Received. True - Unlock Door
        //public static IOPointEventWithArgs<DigitalOutArgs> CalibrateExhaustO2Sensor;    // Received. True - Calibrate Exhaust O2 Sensor

        //public static IOPointEventWithArgs<DigitalOutArgs> OpenPartBedCurtainValve;     // Received. True - Open valve 
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenSlowExhaustValve;        // Received. True - Open valve
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenAtmosphericGateValve;    // Received. True - Open valve
        //public static IOPointEventWithArgs<DigitalOutArgs> LeftCameraFanEnable;         // Received. True - Turn On Fan
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenVacuumPumpLowInletValve; // Received. True - Open valve
        //public static IOPointEventWithArgs<DigitalOutArgs> PureAirO2SensorPower;        // Received. True - Turn On power to Pure Air O2 sensor
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenVacuumPumpHighInletValve;// Received. True - Open valve
        //public static IOPointEventWithArgs<DigitalOutArgs> TestO2Sensors;               // Received. True - Test both oxygen sensors

        //public static IOPointEventWithArgs<DigitalOutArgs> ESPOilPumpEnable;            // Received. True - Turn Pump on

        //public static IOPointEventWithArgs<DigitalOutArgs> OpenIBCSolidsValve;          // Received. True - Open normally closed pinch valve (spring)
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenFeedHopperValve;         // Received. True - Open normally closed pinch valve (spring)
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenConveyingGasSupply;      // Received. True - Open Conveying gas supply air valve
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenConveyingGasReturn;      // Received. True - Open Conveying gas return air valve
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenNitrogenValve;           // Received. True - Open Valve
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenArgonValve;              // Received. True - Open Valve
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenOxygenValve;             // Received. True - Open Valve
        //public static IOPointEventWithArgs<DigitalOutArgs> EspSupplyEnable;             // Received. True - Turn ESP Power Supply on
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenHydrogenValve;           // Received. True - Open Valve
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenCO2Valve;                // Received. True - Open Valve
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenHeliumValve;             // Received. True - Open Valve
        //public static IOPointEventWithArgs<DigitalOutArgs> BlowerEnable;                // Received. True - Close Contactor

        //public static IOPointEventWithArgs<DigitalOutArgs> OpenWindowPurgeFlowValve;    // Received. True - Open valve
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenESPPurgeValve;           // Received. True - Open valve
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenPurgeGasLowFlowValve;    // Received. True - Open valve
        //public static IOPointEventWithArgs<DigitalOutArgs> PinchValvePressure;          // Received. True - Open valve
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenFastExhaustValve;        // Received. True - Open valve
        //public static IOPointEventWithArgs<DigitalOutArgs> PinchValvePurge;             // Received. True - Open valve
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenPurgeGasHighFlowValve;   // Received. True - Open valve
        //public static IOPointEventWithArgs<DigitalOutArgs> OpenAirPurgeSupplyValve;     // Received. True - Open valve. Not used at present, will eventually be used to purge system of hazardous gases
        //public static IOPointEventWithArgs<DigitalOutArgs> LaserPowerModulation;        // Received. True - Laser Power PWM.  Must be high for CW Operation (command to laser)
        //public static IOPointEventWithArgs<DigitalOutArgs> LaserEnable;                 // Received. True - Enable laser energy (command to laser)
        //public static IOPointEventWithArgs<DigitalOutArgs> LaserPointerOn;              // Received. True - Turn on Laser Pointer beam (command to laser)

        //// Analog Outputs
        //public static IOPointEventWithArgs<AnalogOutArgs> StaticDeflectionVoltageLimit; // Received. Set Static Deflection Power Supply voltage limit
        //public static IOPointEventWithArgs<AnalogOutArgs> StaticDeflectionCurrentLimit; // Received. Set Static Deflection Power Supply current limit
        //public static IOPointEventWithArgs<AnalogOutArgs> EspVoltageSetpoint;           // Received. Set ESP Power Supply voltage limit. Volts
        //public static IOPointEventWithArgs<AnalogOutArgs> ExhaustPinchValveControlPressure;
        //                                                                                // Received. Set control pressure.

        //// Analog Inputs
        //public static IOPointEventWithArgs<DoubleArgs>  ConveyingFlowTemperature;   // Sent.  
        //public static IOPointEventWithArgs<DoubleArgs>  ConveyingFlowVelocity;      // Sent.  
        //public static IOPointEventWithArgs<DoubleArgs>  BlowerOutletPressure;       // Sent.  
        //public static IOPointEventWithArgs<DoubleArgs>  NitrogenSupplyPressure;     // Sent.  
        //public static IOPointEventWithArgs<DoubleArgs>  HeliumSupplyPressure;       // Sent. 
        //public static IOPointEventWithArgs<DoubleArgs>  CO2SupplyPressure;          // Sent. 
        //public static IOPointEventWithArgs<DoubleArgs>  ArgonSupplyPressure;        // Sent.
        //public static IOPointEventWithArgs<DoubleArgs>  OxygenSupplyPressure;       // Sent. 
        //public static IOPointEventWithArgs<DoubleArgs>  WaterSupplyPressure;        // Sent. 
        //public static IOPointEventWithArgs<DoubleArgs>  HydrogenSupplyPressure;     // Sent. 
        //public static IOPointEventWithArgs<DoubleArgs>  PinchValveCavityPressure;   // Sent. Note that this not present on all machines.
        //public static IOPointEventWithArgs<DoubleArgs>  PlantAirPressure;           // Sent. 

        //public static IOPointEventWithArgs<DoubleArgs>  ChamberManifoldDiffPressure;// Sent. 
        //public static IOPointEventWithArgs<DoubleArgs>  AtmosFilterDiffPressure;    // Sent.
        //public static IOPointEventWithArgs<DoubleArgs>  StaticDeflectionCurrent;    // Sent. Amps
        //public static IOPointEventWithArgs<DoubleArgs>  EspOutputCurrent;           // Sent. mA
        //public static IOPointEventWithArgs<DoubleArgs>  StaticDeflectionVoltage;    // Sent. Volts
        //public static IOPointEventWithArgs<DoubleArgs>  ChamberPressure;            // Sent. psia
        //public static IOPointEventWithArgs<DoubleArgs>  OilFilterDiffPressure;      // Sent. 
        //public static IOPointEventWithArgs<DoubleArgs>  EspOutputVoltage;           // Sent. Volts

        //public static IOPointEventWithArgs<DoubleArgs>  WaterSupplyTemperature;     // Sent. deg. C
        //public static IOPointEventWithArgs<DoubleArgs>  WaterReturnTemperature;     // Sent. deg. C
        //public static IOPointEventWithArgs<DoubleArgs>  BuildChamberO2;             // Sent. %
        //public static IOPointEventWithArgs<DoubleArgs>  PureAirO2Sensor;            // Sent. ppm
        //public static IOPointEventWithArgs<DoubleArgs>  FeedHopperLevel;            // Sent. %full
        //public static IOPointEventWithArgs<DoubleArgs>  ArgonFlow;                  // Sent. L/min
        //public static IOPointEventWithArgs<DoubleArgs>  ExhaustO2;                  // Sent. %

        //public static IOPointEventWithArgs<DoubleArgs>  BlowerDP;                   // Sent. InH2O
        //public static IOPointEventWithArgs<DoubleArgs>  ArgonLowFlow;               // Sent. L/min

        //public static IOPointEventWithArgs<DoubleArgs>  XPlatformAngle;             // Sent. degrees
        //public static IOPointEventWithArgs<DoubleArgs>  YPlatformAngle;             // Sent. degrees
    }
}
