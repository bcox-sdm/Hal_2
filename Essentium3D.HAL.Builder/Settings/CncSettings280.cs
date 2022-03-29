namespace Essentium3D.HAL.Builder.Settings
{
    public class CncSettings280 : CncSettings1
    {
        public override double VerticalAcceleration { get; set; } = 1000;

        public override double VerticalDeceleration { get; set; } = 1000;

        public virtual double[] CopyModeXOffset { get; set; } = new double[] { 0, 400 };

        public virtual double MirrorModeCenter { get; set; } = 450;

        public virtual int ToolHeadSafeDistance { get; set; } = 150;
    }
}
