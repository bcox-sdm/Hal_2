using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Enums;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter
{
    public sealed class ConversionState
    {
        public CNCParametersType CNCParameters { get; internal set; }
        public BedParametersType BedParameters { get; internal set; }

        public ConversionState()
        {

        }

        public double BedMaxLimit { get; set; } = 600;
        public bool IsLastMotionBlocking { get; set; } = true;
        public bool IsLastZMotion { get; set; } = false;
        public double[] LastEratio { get; set; } = new double[] {0, 0};
        public PrintMode PrintMode { get; set; } = PrintMode.SEQUENTIAL_MODE;
        public double[] CopyModeXOffset { get; set; } = new double[] { 0, 0 };
        public double MirrorModeCenter { get; set; }
        public int[] LastPosition = new int[(int)PortId.Last];

        public void InitializeParameters(CNCParametersType cncParameters, BedParametersType bedParameters)
        {
            CNCParameters = new CNCParametersType
            {
                AgitoInternalFeedRateOverride = cncParameters.AgitoInternalFeedRateOverride,
                PathAcceleration = cncParameters.PathAcceleration,
                PathDeceleration = cncParameters.PathDeceleration,
                PathJerk = cncParameters.PathJerk,
                VerticalAcceleration = cncParameters.VerticalAcceleration,
                VerticalDeceleration = cncParameters.VerticalDeceleration,
                VerticalJerk = cncParameters.VerticalJerk,
                HomingXYSpeed = cncParameters.HomingXYSpeed,
                ApplyJumpVelocity = cncParameters.ApplyJumpVelocity,
                CopyModeXOffset = cncParameters.CopyModeXOffset,
                MirrorModeCenter = cncParameters.MirrorModeCenter

            };

            BedParameters = bedParameters;

            PrintMode = PrintMode.SEQUENTIAL_MODE;
            CopyModeXOffset = CNCParameters.CopyModeXOffset;
            MirrorModeCenter = CNCParameters.MirrorModeCenter;
            LastEratio = new double[] { 0, 0 };
            IsLastMotionBlocking = true;
            IsLastZMotion = false;

        }

        internal void UpdatePositions(List<CNCSegment> segmentList)
        {
            if (segmentList == null)
                return;
            foreach (CNCSegment segment in segmentList)
            {
                for (int i = (int)PortId.A; i <= (int)PortId.Last; i++)
                {
                    switch (segment.Type)
                    {
                        case SegmentType.T1_LinearMotion:
                        case SegmentType.T2_ArcMotion:
                        case SegmentType.T3_HelixMotion:
                        case SegmentType.T13_SetPositions:
                            if(segment.InvolvedAxes.Contains((PortId)i))
                            {
                                LastPosition[i] = segment.TargetPositions[segment.InvolvedAxes.IndexOf((PortId)i)];
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
        }
    }
}
