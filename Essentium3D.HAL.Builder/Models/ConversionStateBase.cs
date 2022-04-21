using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Settings;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Models
{
    public class ConversionStateCommon : ConversionStateBase
    {

    }

    public interface IConversionState
    {
        double BedMaxLimit { get; set; }
        IBedSettings BedParameters { get; }
        CncSettingsCommon CNCParameters { get; }
        bool IsLastMotionBlocking { get; set; }
        bool IsLastZMotion { get; set; }
        double[] LastEratio { get; set; }
        PrintMode PrintMode { get; set; }

        void InitializeParameters(CncSettingsCommon cncParameters, IBedSettings bedParameters);
        void UpdatePositions(List<CNCSegment> segmentList);
    }

    public abstract class ConversionStateBase : IConversionState
    {
        public PrintMode PrintMode { get; set; } = PrintMode.SEQUENTIAL_MODE;
        public double[] LastEratio { get; set; } = new double[] { 0, 0 };
        public int[] LastPosition = new int[(int)PortId.Last];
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
            PrintMode = PrintMode.SEQUENTIAL_MODE;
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
                for (int i = (int)PortId.A; i <= (int)PortId.Last; i++)
                {
                    switch (segment.Type)
                    {
                        case SegmentType.T1_LinearMotion:
                        case SegmentType.T2_ArcMotion:
                        case SegmentType.T3_HelixMotion:
                        case SegmentType.T13_SetPositions:
                            if (segment.InvolvedAxes.Contains((PortId)i))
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
