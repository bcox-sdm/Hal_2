using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    public abstract class TCodeBase : ICode
    {
        abstract protected List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState);

        public List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            return _convert(node, toolHeads, conversionState);
        }

        protected List<CNCSegment> GetParkSegmentsForToolhead(int toolheadID, List<AgitoToolheadBase> toolHeads, ConversionStateBase cs)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            GCodeUtilities gCodeUtilites = new GCodeUtilities();

            foreach (AgitoToolheadBase t in toolHeads)
            {
                AgitoExtruder eAxis = (AgitoExtruder)t.Extruder;
                Register registerExtRatio = eAxis.CncRatio;
                gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)t.ID, cs);
            }

            ParkOptions parkOption = ParkOptions.G27_M125;
            Axis zAxis = (Axis)toolHeads[0].Z;

            int verticalVectorUnitsToCounts(double x) => zAxis.ConvertToCounts(x);

            bool skipZMotion = cs.LastBedPositionInCounts > verticalVectorUnitsToCounts(toolHeads[0].ParkParameters[parkOption][(int)ParkArgs.Z]);

            // Return early if the new Z position is above the previous position or below the position limits
            int newZPositionCnts = verticalVectorUnitsToCounts(toolHeads[0].G27_P0_1_Z);

            skipZMotion &= newZPositionCnts < cs.LastBedPositionInCounts || verticalVectorUnitsToCounts(zAxis.MaxPositionLimit) <= newZPositionCnts;

            if (!skipZMotion)
            {
                // Add Vertical Vector Params if needed
                if (!cs.IsLastZMotion) //Check if first Z Motion
                {
                    result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(cs.CNCParameters.AgitoInternalFeedRateOverride,
                                                                   verticalVectorUnitsToCounts(cs.CNCParameters.VerticalAcceleration),
                                                                   verticalVectorUnitsToCounts(cs.CNCParameters.VerticalDeceleration),
                                                                   (JerkType)cs.CNCParameters.VerticalJerk));
                }

                // Add Z Motion
                int feedRate = verticalVectorUnitsToCounts(toolHeads[0].ParkParameters[parkOption][(int)ParkArgs.ZSpeed]);
                result.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { zAxis.PortId },
                    new int[] { newZPositionCnts },
                    feedRate, endSpeed: 0));
                cs.IsLastZMotion = true;
            }

            /////////////

            int pathVectorUnitsToCounts(double x) => ((Axis)toolHeads[0].X).ConvertToCounts(x);
            if (cs.IsLastZMotion) //Check if last is Z Motion
            {
                //Recover Path Vector Parameters
                result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(cs.CNCParameters.AgitoInternalFeedRateOverride,
                                                                pathVectorUnitsToCounts(cs.CNCParameters.PathAcceleration),
                                                                pathVectorUnitsToCounts(cs.CNCParameters.PathDeceleration),
                                                                (JerkType)cs.CNCParameters.PathJerk));

                cs.IsLastZMotion = false;
            }

            result.AddRange(gCodeUtilites.GenerateParkSegments(parkOption, toolHeads[toolheadID]));

            return result;
        }

        protected List<CNCSegment> GetEnableTopoSegmentsForToolhead(int toolheadID)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            var registers = new RegistersCommon101();

            // Populate the RequestSetParameterList with this MCodes possible request sets. One per argument per head (if head specific). 
            RequestSetParameters requestSetParameters = new RequestSetParameters()
            {
                CodeChar = 'L',
                Blocking = true,
                RequestRegister = new Register(registers.ERR_MAP_SWAP_ACTIVE),
                SetpointRegister = new Register(registers.ERRMAP_TOOLHEAD),
                RequestValue = 1,
                SetpointValue = toolheadID
            };

            result.Add(new T9WriteToArray(requestSetParameters.RequestRegister.ArrayType, requestSetParameters.RequestRegister.Index, requestSetParameters.RequestValue).GetSegment());
            result.Add(new T9WriteToArray(requestSetParameters.SetpointRegister.ArrayType, requestSetParameters.SetpointRegister.Index, requestSetParameters.SetpointValue).GetSegment());

            TriggerType _blockingTrigger = TriggerType.EqualTo;
            int _blockingValue = 0;
            int _blockingRegister = requestSetParameters.RequestRegister.Index;

            CNCSegment startCncWaitSegment = CNCSegmentTypes.Get_T12_WaitUsingArray(ArrayType.GenData, _blockingRegister, _blockingTrigger, _blockingValue);
            result.Add(startCncWaitSegment);

            return result;
        }
    }
}
