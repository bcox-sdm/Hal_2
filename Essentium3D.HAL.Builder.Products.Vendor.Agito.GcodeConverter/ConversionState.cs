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
        public MachineParametersType MachineParameters { get; internal set; }
        #region Singleton
        private static ConversionState instance = null;
        private static object padlock = new object();

        ConversionState()
        {

        }

        public static ConversionState Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new ConversionState();
                    }
                }
                return instance;
            }
            set
            {
                lock (padlock)
                {
                    instance = value;
                }
            }
        }
        #endregion


        public bool IsLastMotionBlocking { get; set; } = true;
        public bool IsLastZMotion { get; set; } = false;
        public double[] LastEratio { get; set; } = new double[] {0, 0};
        public PrintMode PrintMode { get; set; } = PrintMode.SEQUENTIAL_MODE;
        public double[] CopyModeXOffset { get; set; } = new double[] { 0, 0 };
        public double MirrorModeCenter { get; set; }
        public int[] LastPosition = new int[(int)PortId.Last];

        public void InitializeParameters(CNCParametersType cncParameters, MachineParametersType machineParameters)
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

            PrintMode = PrintMode.SEQUENTIAL_MODE;
            CopyModeXOffset = CNCParameters.CopyModeXOffset;
            MirrorModeCenter = CNCParameters.MirrorModeCenter;
            LastEratio = new double[] { 0, 0 };
            IsLastMotionBlocking = true;
            IsLastZMotion = false;

            MachineParameters = machineParameters;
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
