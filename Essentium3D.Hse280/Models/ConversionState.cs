using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Models;
using Essentium3D.Hse280.Settings;

namespace Essentium3D.Hse280.Models
{
    public sealed class ConversionState : ConversionStateBase
    {
        public double[] CopyModeXOffset { get; set; } = new double[] { 0, 0 };
        public double MirrorModeCenter { get; set; }

        public void InitializeParameters(CncSettings cncParameters, BedSettings bedParameters)
        {
            MirrorModeCenter = (CNCParameters as CncSettings).MirrorModeCenter;
            CopyModeXOffset = (CNCParameters as CncSettings).CopyModeXOffset;
            PrintMode = PrintModeHse.SEQUENTIAL_MODE;
            CNCParameters = cncParameters.Copy();
            LastEratio = new double[] { 0, 0 };
            BedParameters = bedParameters;
            IsLastMotionBlocking = true;
            IsLastZMotion = false;
        }
    }
}
