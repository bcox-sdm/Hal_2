using Common.Events;
using Common.GatedEvents;

namespace CommonApp.Events
{
    public static class AppEvents
    {
        // TooHead events
        
        public static GatedEventWithArgs<AdjustZOffsetArgs> AdjustZOffset;          // Measure part height and adjust z offset accordingly
        public static GatedEventWithArgs<DoubleArgs>        FinalPartHeight;        // Sent. part height (axis coordinates) to be used for the next layer (averaged from measurements after outliers thrown out)
        public static GatedEventWithArgs<DoubleArgs>        ActualPartHeight;       // Sent. part height just measured (part coordinates)
        public static GatedEventWithArgs<DoubleArgs>        DesignPartHeight;       // Sent. part design height for last layer (part coordinates)
        public static GatedEventWithArgs<DoubleArgs>        NormalXYSpeed;          // Sent. Current default normal xy speed, mm/sec
        public static GatedEventWithArgs<DoubleArgs>        SlowXYSpeed;            // Sent. Current default slow xy speed, mm/sec
        public static GatedEventWithArgs<DoubleArgs>        NormalZSpeed;           // Sent. Current default normal z speed, mm/sec
        public static GatedEventWithArgs<DoubleArgs>        SlowZSpeed;             // Sent. Current default slow z speed, mm/sec
        public static GatedEventWithArgs<DoubleArgs>        NormalESpeed;           // Sent. Current default normal z speed, mm/sec
        public static GatedEventWithArgs<DoubleArgs>        SlowESpeed;             // Sent. Current default slow z speed, mm/sec
        public static GatedEventWithArgs<IntArgs>           Home;                   // Received. I = mask (1 << AxisID) for axis or -1 for all
        public static GatedEventWithArgs<IntArgs>           HomingComplete;         // Received. I = mask (1 << AxisID) for axis or -1 for all
        public static GatedEvent                            RecoverAxes;            // Recover axes: reset and resynch
        public static GatedEvent                            RecoverAxesComplete;    // Sent when recover Axes operation is complete
        public static GatedEventWithArgs<IntArgs>           CouponType;             // Select Coupon Type I = CouponType (see enum CouponTypes)
        public static GatedEventWithArgs<DoubleArgs>        SetLimitButton1;        // User pressed SetLimit button 1.  D = value for some coupon types
        public static GatedEventWithArgs<DoubleArgs>        SetLimitButton2;        // User pressed SetLimit button 2.  D = value for some coupon types
        public static GatedEventWithArgs<DoubleArgs>        SetLimitButton3;        // User pressed SetLimit button 3.  D = value for some coupon types
        public static GatedEventWithArgs<DoubleArgs>        CouponSize;             // Coupon size found (mm)
        public static GatedEventWithArgs<IntArgs>           SelectOrigin;           // I = Origin location selected
        public static GatedEventWithArgs<DoubleArgs>        OriginX;                // Sent. Origin X coordinate
        public static GatedEventWithArgs<DoubleArgs>        OriginY;                // Sent. Origin Y coordinate
        public static GatedEvent                            MeasureCoupon;          // Measure Coupon Height as appropriate for coupon type
        public static GatedEvent                            MoveToOrigin;           // Move to Current Origin
        public static GatedEventWithArgs<IntArgs>           DryRun;                 // Move the head around the layer specified without feeding wire and turning on only the aiming laser
        public static GatedEventWithArgs<DoubleArgs>        WorkingDistance;        // Received. Current working distance
        public static GatedEventWithArgs<IntDoubleArgs>     HeightDiff;             // Measured heights for coupon type I = Point number, D = Height at that point
        public static GatedEvent                            LevelBed;               // Level the bed
        public static GatedEventWithArgs<DoubleArgs>        Z3OffsetFromHome;       // Received. Difference between C and Z3 in front
        public static GatedEventWithArgs<DoubleArgs>        Z2OffsetFromHome;       // Received. Differnce between C and Z3 in read
        public static GatedEvent                            SetLevelButton1;        // User pressed SetLevel button 1
        public static GatedEvent                            SetLevelButton2;        // User pressed SetLevel button 2
        public static GatedEvent                            SetLevelButton3;        // User pressed SetLevel button 3
        public static GatedEventWithArgs<DoubleArgs>        LevelHeight1;           // Height at SetLevel button 1 position
        public static GatedEventWithArgs<DoubleArgs>        LevelHeight2;           // Height at SetLevel button 2 position
        public static GatedEventWithArgs<DoubleArgs>        LevelHeight3;           // Height at SetLevel button 3 position
        public static GatedEvent                            ApplyLevelOffsets;      // Calculate offsets using present level Button measurement, move axes
        public static GatedEvent                            SaveLevelOffsets;       // Save offsets in config file

        // BuildControl Events

        public static GatedEvent                            Print;
        public static GatedEvent                            PausePrint;
        public static GatedEvent                            CancelPrint;
        public static GatedEvent                            ResumePrint;
        public static GatedEventWithArgs<StringArgs>        SelectFile;             // S = complete path of build file selected
        public static GatedEventWithArgs<Int2String2Args>   SelectFileResponse;     // S = complete path of build file selected or "" if error with file,
                                                                                    // I = number of layers in the file, S2, I2 not used
        public static GatedEventWithArgs<IntArgs>           CurrentLayer;           // I = Current layer

        // Laser Events
        public static GatedEventWithArgs<DigitalStateArgs>  LaserEnabled;           // True if laser enabled (must be present to lase)
        public static GatedEventWithArgs<DigitalStateArgs>  LaserPulse;             // True if laser pulse enabled (must be present to use analog power input to lase at high power)
        public static GatedEventWithArgs<DigitalStateArgs>  LaserAimingOn;          // True if aiming laser enabled
        public static GatedEventWithArgs<IntIntArgs>        LaserTestFire;          // Fire laser manually at I watts for I2 milliseconds
        public static GatedEventWithArgs<IntArgs>           MaxLaserPower;          // Maximum laser power this machine can deliver (rounded to nearest watt)
        public static GatedEventWithArgs<DoubleArgs>        PowerCalSlope;          // Current value of laser power calibration slope
        public static GatedEventWithArgs<DoubleArgs>        PowerCalYIntercept;     // Current value of laser power calibration Y intercept
        public static GatedEventWithArgs<IntArgs>           MaxLaserVoltage;        // Current value of maximum voltage for laser power input

        // Inputs
        public static GatedEventWithArgs<BoolArgs>          BLTouchDepressed;       // True if depressed, false if extended
        public static GatedEventWithArgs<BoolArgs>          EStopPressed;           // True if the emergency button is pressed
        public static GatedEventWithArgs<BoolArgs>          WireInContact;          // True if wire is contacting the substrate
        public static GatedEventWithArgs<BoolArgs>          LaserWarning;           // True if laser is reporting a warning
        public static GatedEventWithArgs<BoolArgs>          LaserError;             // True if laser is reporting an error
        public static GatedEventWithArgs<BoolArgs>          LaserStatus;            // True if laser is emitting
        public static GatedEventWithArgs<BoolArgs>          InnerAnteDoorOpen;   // True if condition is asserted
        public static GatedEventWithArgs<BoolArgs>          OuterAnteDoorOpen;   // True if condition is asserted
        public static GatedEventWithArgs<BoolArgs>          GlovePortOpen;          // True if condition is asserted
        public static GatedEventWithArgs<BoolArgs>          MainDoorOpen;           // True if condition is asserted
        public static GatedEventWithArgs<BoolArgs>          SystemUnsafe;           // True if safety relay is not in a normal condition

        // Outputs
        public static GatedEventWithArgs<DigitalStateArgs>  ArgonValveOpen;         // True if valve open
        public static GatedEventWithArgs<DigitalStateArgs>  InnerAnteDoorLockRelease;
                                                                                    // True if door is unlocked
        public static GatedEventWithArgs<DigitalStateArgs>  OuterAnteDoorLockRelease;
                                                                                    // True if door is unlocked
        public static GatedEventWithArgs<DigitalStateArgs>  MainDoorLockRelease;    // True if door is unlocked
        public static GatedEventWithArgs<DigitalStateArgs>  GasSamplePumpOn;        // True if gas sampling pump is on

        // MeasurePart events
        
        public static GatedEvent                            MeasurePartPrepare;     // Prepare to measure part height    
        public static GatedEventWithArgs<IntDoubleArgs>     MeasurePartHeight;      // Do the measurement, D: current Z position, used by some MeasurePart variants
                                                                                    // I: if != 0, maximum movement from current position allowed while looking for touch, used by some variants
                                                                                    // i: if == 0, not used
        public static GatedEventWithArgs<DoubleArgs>        PartHeight;             // Sent after MeasurePartHeight request.  D : Part height or double.MinValue if touch failed
        public static GatedEvent                            MeasurePartDone;        // Done measuring, stow/protect measurement device
        public static GatedEvent                            MeasurePartReset;       // Reset measuring device of any errors so it can measure again
        public static GatedEventWithArgs<DoubleArgs>        PartHeightSensorXOffset;// Sent, Received. Sent at startup from settings, Gui should send this when user changes value
        public static GatedEventWithArgs<DoubleArgs>        PartHeightSensorYOffset;// Sent, Received. Sent at startup from settings, Gui should send this when user changes value
        public static GatedEventWithArgs<DoubleArgs>        PartHeightSensorZOffset;// Sent, Received. Sent at startup from settings, Gui should send this when user changes value

        // Controller events

        public static GatedEventWithArgs<IntDoubleArgs>     TouchPart;              // Received. Touch part at D = specified velocity
                                                                                    // I: if != 0, maximum movement (mm) from current position allowed while looking for touch, used by some variants
                                                                                    // i: if == 0, not used or assumed to be already written
        public static GatedEventWithArgs<DoubleArgs>        TouchPartResult;        // Sent after TouchPart request.  D : Part height or double.MinValue if touch failed
        public static GatedEvent                            FindBed;                // Use PartHeightSensor to find bed at a point and set Z

        // WeldView Events

        public static GatedEvent                            SaveCameraSettings;     // Save current camera settings in settings file
        public static GatedEventWithArgs<DoubleMethodArgs>  LaserPowerControlMethod;
        public static GatedEventWithArgs<ShutterModeArgs>   ShutterMode;
        public static GatedEventWithArgs<DoubleArgs>        ExposureTime;
        public static GatedEventWithArgs<BoolArgs>          FrameRateLimitEnable;
        public static GatedEventWithArgs<IntArgs>           FrameRateLimit;
        public static GatedEventWithArgs<PixelDepthArgs>    PixelDepth;
        public static GatedEventWithArgs<BoolArgs>          TriggerType;            // true == hardware trigger, false = software trigger
        public static GatedEventWithArgs<TriggerModeArgs>   TriggerMode;
        public static GatedEventWithArgs<IntArgs>           TriggerFPS;
        public static GatedEventWithArgs<BoolArgs>          TriggerStart;
        public static GatedEventWithArgs<BoolArgs>          TriggerSingle;
        public static GatedEventWithArgs<AOIArgs>           LeftAOI;
        public static GatedEventWithArgs<AOIArgs>           RightAOI;
        public static GatedEventWithArgs<BlobImageTypeArgs> BlobImageType;
        public static GatedEventWithArgs<DoubleArgs>        LowerThreshold;
        public static GatedEventWithArgs<DoubleArgs>        HigherThreshold;
        public static GatedEventWithArgs<BlobArgs>          BlobFoundLeft;
        public static GatedEventWithArgs<BlobArgs>          BlobFoundRight;
        public static GatedEventWithArgs<BoolArgs>          SendCameraImages;       // True if to video information to be shown on a gui
        public static GatedEventWithArgs<BoolArgs>          LeftCameraEnable;       // True if to enable left camera
        public static GatedEventWithArgs<BoolArgs>          RightCameraEnable;      // True if to enable right camera
        public static GatedEventWithArgs<RecordVideoArgs>   RecordVideo;            // Control video recording on/off/auto
        public static GatedEventWithArgs<BoolStringArgs>    VideoFile;              // Current video file, true if left, false if right

        // XirisCameraLaserControl Events

        public static GatedEventWithArgs<DoubleArgs>        DesiredDiameter;        // Desired melt pool diameter, mm
        public static GatedEventWithArgs<DoubleArgs>        CorrectionFactor;       // Proportional control constant, V/mm^2

        // Oxygen Sensor Events

        public static GatedEventWithArgs<DoubleArgs>        OxygenPercent;          // Current oxygen level in percent (from high level sensor)
        public static GatedEventWithArgs<DoubleArgs>        OxygenPpm;              // Current oxygen level in ppm (from low level sensor)
    }
}
