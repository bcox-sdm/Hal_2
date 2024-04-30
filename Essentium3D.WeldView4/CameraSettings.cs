using Common.Config;
using CommonApp.Events;
using XirisWeldSDK;
using XirisWeldSDK.MV;

namespace Essentium3D.WeldView
{
    public class CameraSettings : HseSerializableSettings<CameraSettings>
    {
        public bool LeftCameraEnable { get; set; } = false;         // true if left camera exists
        public string LeftCameraMacID { get; set; } = "00:11:1C:04:E8:53";
        public bool RightCameraEnable { get; set; } = false;        // true if right camera exists
        public string RightCameraMacID { get; set; } = "00:11:1C:05:23:75";
        public Camera.ShutterModes ShutterMode { get; set; } = Camera.ShutterModes.Rolling;
        public float ExposureTimeGlobal { get; set; } = 5000;
        public bool GSFrameRateLimitEnabled { get; set; } = false;
        public int GSFrameRateLimit { get; set; } = 55;
        public Camera.PixelDepths PixelDepth { get; set; } = Camera.PixelDepths.Bpp12;
        public bool TriggerType { get; set; } = false;              // True == hardware trigger, false = software trigger
        public int TriggerFPS { get; set; } = 0;                    // Frames per second for trigger
        public Camera.TriggerModes TriggerMode { get; set; } = Camera.TriggerModes.FreeRunning;
        public MVImageType BlobImageType { get; set; } = MVImageType.Unpacked;
        public AOIArgs LeftAOI { get; set; } = new AOIArgs(0, 0, 0, 0);
        public AOIArgs RightAOI { get; set; } = new AOIArgs(0, 0, 0, 0);
        public double LowerThreshold { get; set; } = 0.25;          // Look for a bright object from 25% of full-scale to 100% of full scale
        public double HigherThreshold { get; set; } = 1.0;
        public double PixelsPermm { get; set; } = 5;                // Need real number here
        public double DesiredDiameter { get; set; } = 0.9;          // Desired melt pool diameter, mm
        public double CorrectionFactor { get; set; } = 1000;        // Proportional control constant, V/mm^2
    }
}
