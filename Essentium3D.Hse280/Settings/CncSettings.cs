using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse280.Settings
{
    public class CncSettings : CncSettingsCommon
    {
        public override double VerticalAcceleration { get; set; } = 1000;

        public override double VerticalDeceleration { get; set; } = 1000;

        public virtual double[] CopyModeXOffset { get; set; } = new double[] { 0, 400 };

        public virtual double MirrorModeCenter { get; set; } = 450;

        public virtual int ToolHeadSafeDistance { get; set; } = 150;

        public new CncSettings Copy()
        {
            var copy = base.Copy() as CncSettings;

            copy.CopyModeXOffset = CopyModeXOffset;
            copy.MirrorModeCenter = MirrorModeCenter;

            return copy;
        }
    }
}
