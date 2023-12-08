using Common.Events;
using XirisWeldSDK;

namespace CommonApp.Events
{
    public class PixelDepthArgs : BaseArgs
    {
        public Camera.PixelDepths PixelDepth;

        public PixelDepthArgs(Camera.PixelDepths PixelDepth)
        {
            this.PixelDepth = PixelDepth;
        }

        public override string Describe(string Preface = "") { return $"{Preface}PixelDepth: {PixelDepth}"; }
    }
}
