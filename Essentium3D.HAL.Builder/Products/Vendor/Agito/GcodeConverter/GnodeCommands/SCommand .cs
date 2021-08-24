using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.AMC;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Interfaces;
using System.Collections.Generic;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Interfaces;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands
{
    public class SCommand : IGnodeConverter
    {
        private Gnode.Gnode _Node;
        private List<AgitoToolhead> _ToolHeads;
        private ConversionState _conversionState;
        public SCommand(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            _Node = node;
            _ToolHeads = toolHeads;
            _conversionState = conversionState;
        }

        public List<CNCSegment> Parse()
        {
            List<CNCSegment> result = new List<CNCSegment>();
            switch (_Node.Code)
            {
                case 0: //AMC Codes
                    switch ((AMCCommands)_Node.SubCode)
                    {
                        case AMCCommands.ACCEL: //"ACCEL"
                            _conversionState.CNCParameters.PathAcceleration = _Node.Machine.CNC_XY_accel;
                            break;

                        case AMCCommands.DECEL: //"DECEL"
                            _conversionState.CNCParameters.PathDeceleration = _Node.Machine.CNC_XY_decel;
                            break;

                        case AMCCommands.JERK: //"JERK"
                            //_conversionState.CNCParameters.PathAcceleration = _Node.Machine.CNC_XY_jerk;
                            break;

                        default:
                            break;
                    }
                    int pathVectorUnitsToCounts(double x) => ((Axis)_ToolHeads[0].X).ConvertToCounts(x);
                    
                    //Recover Path Vector Parameters
                    result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(_conversionState.CNCParameters.AgitoInternalFeedRateOverride,
                                                                    pathVectorUnitsToCounts(_conversionState.CNCParameters.PathAcceleration),
                                                                    pathVectorUnitsToCounts(_conversionState.CNCParameters.PathDeceleration),
                                                                    (JerkType)(_conversionState.CNCParameters.PathJerk)));
                    break;
                default:
                    break;
            }
            return result;
        }
    }
}
