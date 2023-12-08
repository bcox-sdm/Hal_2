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

        public bool HasBlob => Blob != null;
        public int Area => Blob.Area;
        public double FormFactor => Blob.FormFactor;
        public double Eccentricity => Blob.Eccentricity;
        public double FeritDiameter0 => Blob.FeretDiameter0;
        public double FeritDiameter90 => Blob.FeretDiameter90;
        public double CentroidX => Blob.Cx;
        public double CentroidY => Blob.Cy;

        public BlobArgs(bool IsLeftCamera, MBlob Blob, Bitmap bitmap)
        {
            this.IsLeftCamera = IsLeftCamera;
            this.Blob = Blob;
            this.bitmap = bitmap;
        }

        public override string Describe(string Preface = "") { return Preface + (IsLeftCamera ? "Left" : "Right") + " Blob"; }
    }
}
