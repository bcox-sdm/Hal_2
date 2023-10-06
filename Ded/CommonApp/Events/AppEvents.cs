using Common.Events;
using Common.GatedEvents;

namespace CommonApp.Events
{
    public static class AppEvents
    {
        // Ded Specific events

        public static GatedEventWithArgs<BoolArgs>          EStopPressed;           // True if estop pressed
        public static GatedEventWithArgs<BoolArgs>          LaserEnable;            // True if laser enabled

        // WeldView Events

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
    }
}
