using Common.Events;
using XirisWeldSDK.MV;

namespace CommonApp.Events
{
    public class BlobImageTypeArgs : BaseArgs
    {
        public MVImageType ImageType;

        public BlobImageTypeArgs(MVImageType ImageType)
        {
            this.ImageType = ImageType;
        }

        public override string Describe(string Preface = "") { return $"{Preface}MVImageType: {ImageType}"; }
    }
}
