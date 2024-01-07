using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Settings;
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
        public IBedSettings BedParameters { get; protected set; } //TODO: Remove if not needed

        public ConversionStateBase()
        {

        }

        // TODO: Move to Constructor
        public void InitializeParameters(CncSettingsCommon cncParameters, IBedSettings bedParameters)
        {
            PrintMode = PrintModeHse.SEQUENTIAL_MODE;
            CNCParameters = cncParameters.Copy();
            LastEratio = new double[] { 0, 0 };
            BedParameters = bedParameters;
            IsLastMotionBlocking = true;
            IsLastZMotion = false;
        }

        /// <summary>
        /// Handles E ratio on Segments and internal ConversionState
        /// </summary>
        /// <param name="result"></param>
        /// <param name="registerExtRatio"></param>
        /// <param name="eRatio"></param>
        /// <param name="toolHeadId"></param>
        public void SetERatio(List<CNCSegment> result, Register registerExtRatio, int eRatio, int toolHeadId)
        {
            if (LastEratio[toolHeadId] != eRatio) //Check if E ratio is different from 0
            {
                result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(
                       registerExtRatio.ArrayType,
                       registerExtRatio.Index,
                       eRatio,
                       registerExtRatio.PortId));

            }
            LastEratio[toolHeadId] = eRatio;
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

        /// <summary>
        /// Returns involved toolheads depending of the current Print Mode 
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <returns></returns>
        public List<int> GetInvolvedToolHeads(Gnode.Gnode node)
        {
            List<int> involvedToolHeads = new List<int>();
            switch (PrintMode)
            {
                case PrintModeHse.SEQUENTIAL_MODE:
                case PrintModeHse.INDEPENDENT_MODE:
                    involvedToolHeads.Add(node.Machine.ActiveTool);
                    break;
                case PrintModeHse.COPY_MODE:
                    involvedToolHeads.Add(0);
                    involvedToolHeads.Add(1);
                    break;
                case PrintModeHse.MIRROR_MODE:
                    involvedToolHeads.Add(0);
                    involvedToolHeads.Add(1);
                    break;
                default:
                    break;
            }

            return involvedToolHeads;
        }
    }
}
