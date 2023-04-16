using Essentium3D.Hse.Models;

namespace Essentium3D.Hse240.Settings
{
    public class SwapSettings : HseSerializableSettings<SwapSettings>
    {

        // ****************Dither***********************
        public virtual double DitherAmplitude { get; set; } = 800;

        public virtual double DitherRate { get; set; } = 12000;

        public virtual int DitherWait { get; set; } = 5;

        // *****************General Swap*******************
        public virtual int SwapMaxTries { get; set; } = 5;
        public int SwapSpeed { get; set; } = 2000;


        // *****************SwapToolhead*******************
        public virtual int[] PreloadSteps { get; set; } = new int[] { 47, 47 };

        public virtual int[] PrintSteps { get; set; } = new int[] { 1267 , 1267 };   // ~30 deg SD-1415
    }
}