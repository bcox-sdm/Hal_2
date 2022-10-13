using Essentium3D.Agito.Core.Segments;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Settings;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    public interface IConversionState
    {
        double BedMaxLimit { get; set; }
        IBedSettings BedParameters { get; }
        CncSettingsCommon CNCParameters { get; }
        bool IsLastMotionBlocking { get; set; }
        bool IsLastZMotion { get; set; }
        double[] LastEratio { get; set; }
        int LastBedPositionInCounts { get; set; }
        PrintModeHse PrintMode { get; set; }

        void InitializeParameters(CncSettingsCommon cncParameters, IBedSettings bedParameters);
        void UpdatePositions(List<CNCSegment> segmentList);
    }
}
