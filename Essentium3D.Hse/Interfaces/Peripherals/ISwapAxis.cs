using Essentium3D.Agito.Core;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Settings;
using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces.Peripherals
{
    public interface ISwapAxis
    {
        List<ISwapToolhead> SwapToolHeadList { get; }

        int FastHome { get; set; }

        int SlowHome { get; set; }

        int SwapSpeed { get; set; }

        int BacklashCompensation { get; set; }

        int ActiveHead { get; set; }

        int JamRecoverSpeed { get; set; }

        double DitherRate { get; set; }

        double DitherAmplitude { get; set; }

        int DitherWait { get; set; }

        int SwapMaxTries { get; set; }

        int SlowFlagLift { get; set; }
    }
}
