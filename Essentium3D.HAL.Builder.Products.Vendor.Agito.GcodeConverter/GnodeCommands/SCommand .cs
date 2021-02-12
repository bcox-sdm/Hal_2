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
                            return null;
                            //ConversionState.Instance.CNCParameters.PathAcceleration = _Node.Machine.CNC_XY_jerk;
                            break;

                        default:
                            return null;
                    }
                    break;
                default:
                    return null;
            }
            return null;
        }
    }
}
