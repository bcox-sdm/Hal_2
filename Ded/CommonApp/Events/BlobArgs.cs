using Common.Events;
using System.Drawing;
using XirisWeldSDK.MV;

namespace CommonApp
{
    public class BlobArgs : BaseArgs
    {
        public bool IsLeftCamera;       // True if left camera, false if right
        public MBlob Blob;              // blob found
        public Bitmap bitmap;           // Camera view bitmap

        public BlobArgs(bool IsLeftCamera, MBlob Blob, Bitmap bitmap)
        {
            this.IsLeftCamera = IsLeftCamera;
            this.Blob = Blob;
            this.bitmap = bitmap;
        }

        public override string Describe(string Preface = "") { return Preface + (IsLeftCamera ? "Left" : "Right") + " Blob"; }
    }
}
