using CommonNet6.Settings;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Models;
using Essentium3D.Hse280.Settings;

namespace Essentium3D.Hse280.Models
{
    public sealed class Hse280ConversionState : ConversionStateBase
    {
        public Hse280ConversionState(CncSettingsCommon cncParameters) : base(cncParameters)
        {

        }

        public double[] CopyModeXOffset { get; set; } = new double[] { 0, 0 };
        public double MirrorModeCenter { get; set; }

        public void InitializeParameters(CncSettings cncParameters)
        {
            MirrorModeCenter = (CNCParameters as CncSettings).MirrorModeCenter;
            CopyModeXOffset = (CNCParameters as CncSettings).CopyModeXOffset;
            PrintMode = PrintModeHse.SEQUENTIAL_MODE;
            CNCParameters = cncParameters.Copy();
            LastEratio = new double[] { 0, 0 };
            IsLastMotionBlocking = true;
            IsLastZMotion = false;
        }
    }
}
