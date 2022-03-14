using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    public class SwapSettings : HseSerializableSettings
    {
        public virtual double DitherAmplitude { get; set; }

        public virtual double DitherRate { get; set; }

        public virtual int DitherWait { get; set; }

        public virtual int TouchDistance_T0 { get; set; }

        public virtual int TouchDistance_T1 { get; set; }

        public virtual int RefDistance_T0 { get; set; }
    }
}