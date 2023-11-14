using Common.Config;
using CommonApp.Events;
using XirisWeldSDK;
using XirisWeldSDK.MV;

namespace Essentium3D.WeldView
{
    public class CameraSettings : HseSerializableSettings<CameraSettings>
    {
        public bool LeftCamera { get; set; } = false;               // true if left camera exists
        public bool RightCamera { get; set; } = false;              // true if right camera exists
        public Camera.ShutterModes ShutterMode { get; set; } = Camera.ShutterModes.Rolling;
        public float ExposureTimeGlobal { get; set; } = 5000;
        public bool GSFrameRateLimitEnabled { get; set; } = false;
        public int GSFrameRateLimit { get; set; } = 0;
        public Camera.PixelDepths PixelDepth { get; set; } = Camera.PixelDepths.Bpp8;
        public bool TriggerType { get; set; } = true;               // True == hardware trigger, false = software trigger
        public Camera.TriggerModes TriggerMode { get; set; } = Camera.TriggerModes.FixedExposure;
        public MVImageType ImageToProcess { get; set; } = MVImageType.Unpacked;
        public double LowerThreshold { get; set; } = 0.25;          // Look for a bright object from 25% of full-scale to 100% of full scale
        public double HigherThreshold { get; set; } = 1.0;
        public AOIArgs LeftAOI { get; set; } = new AOIArgs(0, 0, 0, 0);
        public AOIArgs RightAOI { get; set; } = new AOIArgs(0, 0, 0, 0);
    }
}
