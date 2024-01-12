using Common.Config;

namespace Essentium3D.Hse.Settings.Peripherals
{
    public class SwapSettings : HseSerializableSettings<SwapSettings>
    {
        // *****************SwapAxis*******************
        public int FastHome { get; set; } = 2000; // steps/s
        public int SlowHome { get; set; } = 1500; // steps/s
        public int BacklashCompensation { get; set; } = 1520; // steps
        public int JamRecoverSpeed { get; set; } = 2000; // steps/s
        public virtual int SwapMaxTries { get; set; } = 5;
        public int SwapSpeed { get; set; } = 1456; // steps/s
        public int SlowFlagLift { get; set; } = 500; // steps/s

        // ****************Dither***********************

        public virtual double DitherAmplitude { get; set; } = 800;

        public virtual double DitherRate { get; set; } = 12000;

        public virtual int DitherWait { get; set; } = 5;


        // *****************SwapToolhead*******************
        public virtual int[] PreloadSteps { get; set; } = new int[] { 42, 42 }; // ~1 deg SD-1415

        public virtual int[] PrintSteps { get; set; } = new int[] { 1267, 1267 };   // ~30 deg SD-1415
        public virtual int[] JamRecoverDistance { get; set; } = new int[] { 1000, -1000 };
    }
}