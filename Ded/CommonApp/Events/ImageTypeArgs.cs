using Common.Events;
using XirisWeldSDK.MV;

namespace CommonApp.Events
{
    public class ImageTypeArgs : BaseArgs
    {
        public MVImageType ImageType;

        public ImageTypeArgs(MVImageType ImageType)
        {
            this.ImageType = ImageType;
        }

        public override string Describe(string Preface = "") { return $"{Preface}MVImageType: {ImageType}"; }
    }
}
