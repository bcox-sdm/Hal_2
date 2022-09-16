using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Settings;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    public abstract class ConversionStateBase : IConversionState
    {
        public PrintModeHse PrintMode { get; set; } = PrintModeHse.SEQUENTIAL_MODE;
        public double[] LastEratio { get; set; } = new double[] { 0, 0 };
        public int LastBedPositionInCounts { get; set; } 
        public bool IsLastMotionBlocking { get; set; } = true;
        public bool IsLastZMotion { get; set; } = false;
        public double BedMaxLimit { get; set; } = 600;
        public CncSettingsCommon CNCParameters { get; protected set; }
        public IBedSettings BedParameters { get; protected set; }

        public ConversionStateBase()
        {

        }

        public void InitializeParameters(CncSettingsCommon cncParameters, IBedSettings bedParameters)
        {
            PrintMode = PrintModeHse.SEQUENTIAL_MODE;
            CNCParameters = cncParameters.Copy();
            LastEratio = new double[] { 0, 0 };
            BedParameters = bedParameters;
            IsLastMotionBlocking = true;
            IsLastZMotion = false;
        }

        public void UpdatePositions(List<CNCSegment> segmentList)
        {
            if (segmentList == null)
            {
                return;
            }

            foreach (var segment in segmentList)
            {
                switch (segment.Type)
                {
                    case SegmentType.T1_LinearMotion:
                    case SegmentType.T2_ArcMotion:
                    case SegmentType.T3_HelixMotion:
                    case SegmentType.T13_SetPositions:
                        if (segment.InvolvedAxes.Contains(PortId.C))
                        {
                            LastBedPositionInCounts = segment.TargetPositions[segment.InvolvedAxes.IndexOf(PortId.C)];
                        }
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
