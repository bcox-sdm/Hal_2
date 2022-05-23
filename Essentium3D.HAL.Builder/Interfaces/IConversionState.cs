using Essentium3D.Agito.Core.Segments;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Settings;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Models
{
    public interface IConversionState
    {
        double BedMaxLimit { get; set; }
        IBedSettings BedParameters { get; }
        CncSettingsCommon CNCParameters { get; }
        bool IsLastMotionBlocking { get; set; }
        bool IsLastZMotion { get; set; }
        double[] LastEratio { get; set; }
        PrintModeHse PrintMode { get; set; }

        void InitializeParameters(CncSettingsCommon cncParameters, IBedSettings bedParameters);
        void UpdatePositions(List<CNCSegment> segmentList);
    }
}
