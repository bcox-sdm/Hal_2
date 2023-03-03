using Common.Events;
using Common.GatedEvents;

using Essentium3D.Hse240.API.Events;

namespace CommonApp
{
    public static class AppEvents
    {
        // List all GatedEventBase Descendants existing in the application here

        public static GatedEventWithArgs<XPosMsg>       XPos;                       // Report x position
        // MachineMaker Events
        public static GatedEventWithArgs<String2Args>   LoadModule;                 // Received. Command to load a new module. s = Module Name, eg. LowerModule, s2 = ModuleId
        public static GatedEventWithArgs<String2Args>   UnloadModule;               // Received. Command to unload a module. s = Module Name, eg. LowerModule, s2 = ModuleId

        public static GatedEventWithArgs<DoubleArgs>    EvacuatePressureSetpoint;   // Sent/received when setpoint is changed by new material file or startup, Torr
        // Outside communication Events
        public static GatedEvent                        MachineInfoRequest;         // Received. Request all machine information

        // DataLogger Events   
        public static GatedEventWithArgs<LogDataArgs>   LogData;                    // Received when Monitored input Alarm status changes
        public static GatedEventWithArgs<DOutArgs>      LogMachineData;             // Log Machine data if true

        // Special Events
        public static GatedEvent                        NullEvent;                  // This event is a null event that should not be subscribed to, but can be "sent" 
                                                                                    //      from a state machine to itself to invoke a state machine when the state has 
        // Digital Inputs
        public static IOPointEventWithArgs<BoolArgs>    GalvoAirFlowing;            // Sent. True - Flow detected
        public static IOPointEventWithArgs<BoolArgs>    OpticalDoorOpen;            // Sent. True - Door Open
        public static IOPointEventWithArgs<BoolArgs>    PyroCoolingFlowing;         // Sent. True - Flow detected
        public static IOPointEventWithArgs<BoolArgs>    LeftCameraCoverOpen;        // Sent. True - Door Open
        public static IOPointEventWithArgs<BoolArgs>    HeatExchangerFlowing;       // Sent. True - Flow detected
        public static IOPointEventWithArgs<BoolArgs>    HighVoltageCabinetOpen;     // Sent. True - Door Open
        public static IOPointEventWithArgs<BoolArgs>    OpticalEStopPressed;        // Sent. True - EStop pressed

        public static IOPointEventWithArgs<BoolArgs>    UpperChamberEStopPressed;   // Sent. True - EStop pressed
        public static IOPointEventWithArgs<BoolArgs>    LeftChamberDoorOpen;        // Sent. True - Door Open
        public static IOPointEventWithArgs<BoolArgs>    RightChamberDoorOpen;       // Sent. True - Door Open
        public static IOPointEventWithArgs<BoolArgs>    LowerChamberInPlace;        // Sent. True - Door Open
        public static IOPointEventWithArgs<BoolArgs>    FeedHopperPinchOpen;        // Sent. True - Valve Open
        public static IOPointEventWithArgs<BoolArgs>    IBCPinchOpen;               // Sent. True - Valve Open

        public static IOPointEventWithArgs<BoolArgs>    DoorBypass;                 // Sent. True - Door bypass switch activated
        public static IOPointEventWithArgs<BoolArgs>    LaserReady;                 // Sent. True - Laser is ready to lase (output from laser)
        public static IOPointEventWithArgs<BoolArgs>    LaserEmissionOn;            // Sent. True - Laser is emitting energy (output from laser)
        public static IOPointEventWithArgs<BoolArgs>    LaserAlarmOn;               // Sent. True - Laser alarm is on (output from laser)
        public static IOPointEventWithArgs<BoolArgs>    FeedHopperHighLevel;        // Sent. Feed Hopper high level is asserted
        public static IOPointEventWithArgs<BoolArgs>    FeedHopperLowLevel;         // Sent. Feed Low high level is asserted
        public static IOPointEventWithArgs<BoolArgs>    FeedHopperEmptyLevel;       // Sent. Feed Empty high level is asserted

        // Digital Outputs
        public static IOPointEventWithArgs<DOutArgs> O2SensorHeaterEnable;          // Received. True - Turn O2 Sensor Heater Power Supply on
        public static IOPointEventWithArgs<DOutArgs> BlueStackLightOn;              // Received. True - Light on
        public static IOPointEventWithArgs<DOutArgs> OpenWindowReturnValve;         // Received. True - Open Valve
        public static IOPointEventWithArgs<DOutArgs> GreenStackLightOn;             // Received. True - Light on
        public static IOPointEventWithArgs<DOutArgs> OpenAntiRecirculationValve;    // Received. True - Light on
        public static IOPointEventWithArgs<DOutArgs> YellowStackLightOn;            // Received. True - Light on
        public static IOPointEventWithArgs<DOutArgs> SetReturnBalancePinchValve;    // Received. True - Close Valve to position controlled by manual regulator
        public static IOPointEventWithArgs<DOutArgs> RedStackLightOn;               // Received. True - Light on

        public static IOPointEventWithArgs<DOutArgs> LowerChamberPowerEnable;       // Received. True - Close contactor
        public static IOPointEventWithArgs<DOutArgs> UnlockRightChamberDoor;        // Received. True - Unlock Door
        public static IOPointEventWithArgs<DOutArgs> OpenDeflectionGasValve;        // Received. True - Open valve to enable deflection gas flow
        public static IOPointEventWithArgs<DOutArgs> UnlockLeftChamberDoor;         // Received. True - Unlock Door
        public static IOPointEventWithArgs<DOutArgs> VacuumPumpEnable;              // Received. True - Turn On vacuum pump
        public static IOPointEventWithArgs<DOutArgs> CalibrateChamberO2Sensor;      // Received. True - Calibrate Build Chamber O2 Sensor
        public static IOPointEventWithArgs<DOutArgs> UnlockLowerChamberDoor;        // Received. True - Unlock Door
        public static IOPointEventWithArgs<DOutArgs> CalibrateExhaustO2Sensor;      // Received. True - Calibrate Exhaust O2 Sensor

        public static IOPointEventWithArgs<DOutArgs> OpenPartBedCurtainValve;       // Received. True - Open valve 
        public static IOPointEventWithArgs<DOutArgs> OpenSlowExhaustValve;          // Received. True - Open valve
        public static IOPointEventWithArgs<DOutArgs> OpenAtmosphericGateValve;      // Received. True - Open valve
        public static IOPointEventWithArgs<DOutArgs> LeftCameraFanEnable;           // Received. True - Turn On Fan
        public static IOPointEventWithArgs<DOutArgs> OpenVacuumPumpLowInletValve;   // Received. True - Open valve
        public static IOPointEventWithArgs<DOutArgs> PureAirO2SensorPower;          // Received. True - Turn On power to Pure Air O2 sensor
        public static IOPointEventWithArgs<DOutArgs> OpenVacuumPumpHighInletValve;  // Received. True - Open valve
        public static IOPointEventWithArgs<DOutArgs> TestO2Sensors;                 // Received. True - Test both oxygen sensors

        public static IOPointEventWithArgs<DOutArgs> ESPOilPumpEnable;              // Received. True - Turn Pump on

        public static IOPointEventWithArgs<DOutArgs> OpenIBCSolidsValve;            // Received. True - Open normally closed pinch valve (spring)
        public static IOPointEventWithArgs<DOutArgs> OpenFeedHopperValve;           // Received. True - Open normally closed pinch valve (spring)
        public static IOPointEventWithArgs<DOutArgs> OpenConveyingGasSupply;        // Received. True - Open Conveying gas supply air valve
        public static IOPointEventWithArgs<DOutArgs> OpenConveyingGasReturn;        // Received. True - Open Conveying gas return air valve
        public static IOPointEventWithArgs<DOutArgs> OpenNitrogenValve;             // Received. True - Open Valve
        public static IOPointEventWithArgs<DOutArgs> OpenArgonValve;                // Received. True - Open Valve
        public static IOPointEventWithArgs<DOutArgs> OpenOxygenValve;               // Received. True - Open Valve
        public static IOPointEventWithArgs<DOutArgs> EspSupplyEnable;               // Received. True - Turn ESP Power Supply on
        public static IOPointEventWithArgs<DOutArgs> OpenHydrogenValve;             // Received. True - Open Valve
        public static IOPointEventWithArgs<DOutArgs> OpenCO2Valve;                  // Received. True - Open Valve
        public static IOPointEventWithArgs<DOutArgs> OpenHeliumValve;               // Received. True - Open Valve
        public static IOPointEventWithArgs<DOutArgs> BlowerEnable;                  // Received. True - Close Contactor

        public static IOPointEventWithArgs<DOutArgs> OpenWindowPurgeFlowValve;      // Received. True - Open valve
        public static IOPointEventWithArgs<DOutArgs> OpenESPPurgeValve;             // Received. True - Open valve
        public static IOPointEventWithArgs<DOutArgs> OpenPurgeGasLowFlowValve;      // Received. True - Open valve
        public static IOPointEventWithArgs<DOutArgs> PinchValvePressure;            // Received. True - Open valve
        public static IOPointEventWithArgs<DOutArgs> OpenFastExhaustValve;          // Received. True - Open valve
        public static IOPointEventWithArgs<DOutArgs> PinchValvePurge;               // Received. True - Open valve
        public static IOPointEventWithArgs<DOutArgs> OpenPurgeGasHighFlowValve;     // Received. True - Open valve
        public static IOPointEventWithArgs<DOutArgs> OpenAirPurgeSupplyValve;       // Received. True - Open valve. Not used at present, will eventually be used to purge system of hazardous gases
        public static IOPointEventWithArgs<DOutArgs> LaserPowerModulation;          // Received. True - Laser Power PWM.  Must be high for CW Operation (command to laser)
        public static IOPointEventWithArgs<DOutArgs> LaserEnable;                   // Received. True - Enable laser energy (command to laser)
        public static IOPointEventWithArgs<DOutArgs> LaserPointerOn;                // Received. True - Turn on Laser Pointer beam (command to laser)

        // Analog Outputs
        public static IOPointEventWithArgs<AOutArgs> StaticDeflectionVoltageLimit;  // Received. Set Static Deflection Power Supply voltage limit
        public static IOPointEventWithArgs<AOutArgs> StaticDeflectionCurrentLimit;  // Received. Set Static Deflection Power Supply current limit
        public static IOPointEventWithArgs<AOutArgs> EspVoltageSetpoint;            // Received. Set ESP Power Supply voltage limit. Volts
        public static IOPointEventWithArgs<AOutArgs> ExhaustPinchValveControlPressure;
                                                                                    // Received. Set control pressure.

        // Analog Inputs
        public static IOPointEventWithArgs<DoubleArgs>  ConveyingFlowTemperature;   // Sent.  
        public static IOPointEventWithArgs<DoubleArgs>  ConveyingFlowVelocity;      // Sent.  
        public static IOPointEventWithArgs<DoubleArgs>  BlowerOutletPressure;       // Sent.  
        public static IOPointEventWithArgs<DoubleArgs>  NitrogenSupplyPressure;     // Sent.  
        public static IOPointEventWithArgs<DoubleArgs>  HeliumSupplyPressure;       // Sent. 
        public static IOPointEventWithArgs<DoubleArgs>  CO2SupplyPressure;          // Sent. 
        public static IOPointEventWithArgs<DoubleArgs>  ArgonSupplyPressure;        // Sent.
        public static IOPointEventWithArgs<DoubleArgs>  OxygenSupplyPressure;       // Sent. 
        public static IOPointEventWithArgs<DoubleArgs>  WaterSupplyPressure;        // Sent. 
        public static IOPointEventWithArgs<DoubleArgs>  HydrogenSupplyPressure;     // Sent. 
        public static IOPointEventWithArgs<DoubleArgs>  PinchValveCavityPressure;   // Sent. Note that this not present on all machines.
        public static IOPointEventWithArgs<DoubleArgs>  PlantAirPressure;           // Sent. 

        public static IOPointEventWithArgs<DoubleArgs>  ChamberManifoldDiffPressure;// Sent. 
        public static IOPointEventWithArgs<DoubleArgs>  AtmosFilterDiffPressure;    // Sent.
        public static IOPointEventWithArgs<DoubleArgs>  StaticDeflectionCurrent;    // Sent. Amps
        public static IOPointEventWithArgs<DoubleArgs>  EspOutputCurrent;           // Sent. mA
        public static IOPointEventWithArgs<DoubleArgs>  StaticDeflectionVoltage;    // Sent. Volts
        public static IOPointEventWithArgs<DoubleArgs>  ChamberPressure;            // Sent. psia
        public static IOPointEventWithArgs<DoubleArgs>  OilFilterDiffPressure;      // Sent. 
        public static IOPointEventWithArgs<DoubleArgs>  EspOutputVoltage;           // Sent. Volts

        public static IOPointEventWithArgs<DoubleArgs>  WaterSupplyTemperature;     // Sent. deg. C
        public static IOPointEventWithArgs<DoubleArgs>  WaterReturnTemperature;     // Sent. deg. C
        public static IOPointEventWithArgs<DoubleArgs>  BuildChamberO2;             // Sent. %
        public static IOPointEventWithArgs<DoubleArgs>  PureAirO2Sensor;            // Sent. ppm
        public static IOPointEventWithArgs<DoubleArgs>  FeedHopperLevel;            // Sent. %full
        public static IOPointEventWithArgs<DoubleArgs>  ArgonFlow;                  // Sent. L/min
        public static IOPointEventWithArgs<DoubleArgs>  ExhaustO2;                  // Sent. %

        public static IOPointEventWithArgs<DoubleArgs>  BlowerDP;                   // Sent. InH2O
        public static IOPointEventWithArgs<DoubleArgs>  ArgonLowFlow;               // Sent. L/min

        public static IOPointEventWithArgs<DoubleArgs>  XPlatformAngle;             // Sent. degrees
        public static IOPointEventWithArgs<DoubleArgs>  YPlatformAngle;             // Sent. degrees
    }
}
