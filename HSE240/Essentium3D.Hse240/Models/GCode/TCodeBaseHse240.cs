using CommonNet6;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    public abstract class TCodeBaseHse240 : TCodeBase
    {
        protected List<CNCSegment> GetParkSegmentsForToolhead(int toolheadID, IConversionState cs)
        {
            var toolHead = cs.ToolHeads[toolheadID] as HseToolheadBase;
            List<CNCSegment> result = new List<CNCSegment>();

            AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;
            Register registerExtRatio = eAxis.CncRatio;
            cs.SetERatio(result, registerExtRatio, 0, 0); // Disable for T0
            cs.SetERatio(result, registerExtRatio, 0, 1); // Disable for T1

            ParkOptions parkOption = ParkOptions.G27_M125;
            var zAxis = toolHead.Z;

            bool skipZMotion = cs.LastBedPositionInCounts > ConversionUtilities.VerticalUnitsToCounts(toolHead.ParkParameters[parkOption][(int)ParkArgs.Z]);

            // Return early if the new Z position is above the previous position or below the position limits
            int newZPositionCnts = ConversionUtilities.VerticalUnitsToCounts(toolHead.G27_P0_1_Z);

            skipZMotion &= newZPositionCnts < cs.LastBedPositionInCounts || ConversionUtilities.VerticalUnitsToCounts(zAxis.MaxPositionLimit) <= newZPositionCnts;

            if (!skipZMotion)
            {
                // Add Vertical Vector Params if needed
                if (!cs.IsLastVerticalMotion) //Check if first Z Motion
                {
                    result.AddRange(ConversionUtilities.GetVerticalVectorParameters(
                                                                   cs.CNCParameters.VerticalAcceleration,
                                                                   cs.CNCParameters.VerticalDeceleration,
                                                                   cs.CNCParameters.AgitoInternalFeedRateOverride,
                                                                   (JerkType)cs.CNCParameters.VerticalJerk));
                }

                // Add Z Motion
                int feedRate = ConversionUtilities.VerticalUnitsToCounts(toolHead.ParkParameters[parkOption][(int)ParkArgs.ZSpeed]);
                result.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { (zAxis as Axis).PortId },
                    new int[] { newZPositionCnts },
                    feedRate, endSpeed: 0));
                cs.IsLastVerticalMotion = true;
            }

            /////////////

            if (cs.IsLastVerticalMotion) //Check if last is Z Motion
            {
                //Recover Path Vector Parameters
                result.AddRange(ConversionUtilities.GetPathVectorParameters(cs.CNCParameters.PathAcceleration,
                                                                       cs.CNCParameters.PathDeceleration,
                                                                       cs.CNCParameters.AgitoInternalFeedRateOverride,
                                                                       (JerkType)cs.CNCParameters.PathJerk));

                cs.IsLastVerticalMotion = false;
            }

            result.AddRange(ParkUtilities.GenerateParkXYSegments(parkOption, new List<IToolhead> { toolHead}));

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
