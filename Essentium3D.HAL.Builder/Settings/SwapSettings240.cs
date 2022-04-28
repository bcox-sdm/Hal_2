using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    public class SwapSettings240 : HseSerializableSettings<SwapSettings240>
    {
        public virtual double DitherAmplitude { get; set; } = 800;

        public virtual double DitherRate { get; set; } = 12000;

        public virtual int DitherWait { get; set; } = 5;

        public virtual int SwapMaxTries { get; set; } = 5;

        public virtual int TouchDistance_T0 { get; set; } = 200;

        public virtual int TouchDistance_T1 { get; set; } = 200;

        public virtual int RefDistance_T0 { get; set; } = -2400;

        public virtual int RefDistance_T1 { get; set; } = 2400;
    }
}