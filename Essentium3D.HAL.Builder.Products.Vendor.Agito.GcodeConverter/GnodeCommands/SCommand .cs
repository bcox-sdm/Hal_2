using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Interfaces;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.AMC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands
{
    public class SCommand : IGnodeConverter
    {
        private Gnode.Gnode _Node;
        private List<IToolHeadConvertable> _ToolHeads;
        public SCommand(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            _Node = node;
            _ToolHeads = toolHeads;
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
                            ConversionState.Instance.CNCParameters.PathAcceleration = _Node.Machine.CNC_XY_accel;
                            break;

                        case AMCCommands.DECEL: //"DECEL"
                            ConversionState.Instance.CNCParameters.PathDeceleration = _Node.Machine.CNC_XY_decel;
                            break;

                        case AMCCommands.JERK: //"JERK"
                            //ConversionState.Instance.CNCParameters.PathAcceleration = _Node.Machine.CNC_XY_jerk;
                            break;

                        default:
                            break;
                    }
                    int pathVectorUnitsToCounts(double x) => _ToolHeads[0].getX().ConvertToCounts(x);
                    
                    //Recover Path Vector Parameters
                    result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(ConversionState.Instance.CNCParameters.AgitoInternalFeedRateOverride,
                                                                    pathVectorUnitsToCounts(ConversionState.Instance.CNCParameters.PathAcceleration),
                                                                    pathVectorUnitsToCounts(ConversionState.Instance.CNCParameters.PathDeceleration),
                                                                    (JerkType)(ConversionState.Instance.CNCParameters.PathJerk)));
                    break;
                default:
                    break;
            }
            return result;
        }
    }
}
