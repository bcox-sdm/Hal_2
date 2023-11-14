using Common.Events;
using XirisWeldSDK;

namespace CommonApp.Events
{
    public class BitDepthArgs : BaseArgs
    {
        public Camera.PixelDepths PixelDepth;

        public BitDepthArgs(Camera.PixelDepths PixelDepth)
        {
            this.PixelDepth = PixelDepth;
        }

        public override string Describe(string Preface = "") { return $"{Preface}PixelDepth: {PixelDepth}"; }
    }
}
