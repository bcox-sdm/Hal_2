using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSEBaseGcodeClasses.Mcodes
{
    /// <summary>
    /// Set Advance Settings as defined in MarlinFW: https://marlinfw.org/docs/gcode/M205.html
    /// M205 [B<µs>] [E<jerk>] [J<deviation>] [S<units/s>] [T<units/s>] [X<jerk>] [Y<jerk>] [Z<jerk>]
    ///         Parameters
    ///         [B<µs>] Minimum segment time(µs)  (Not Implemented)
    /// 
    ///         [E<jumpVelocity>] E max jumpVelocity(units/s)
    /// 
    ///         [J<deviation>]   Junction deviation(requires JUNCTION_DEVIATION) (Not Implemented)
    /// 
    ///         [S<units/s>] Minimum feedrate for print moves(units/s) (Not Implemented)
    /// 
    ///         [T<units/s>]  Minimum feedrate for travel moves(units/s) (Not Implemented)
    /// 
    ///         [X<jumpVelocity>]  X max jumpVelocity(units/s)
    /// 
    ///         [Y<jumpVelocity>] Y max jumpVelocity(units/s)
    /// 
    ///         [Z<jumpVelocity>]  Z max jumpVelocity(units/s)
    /// </summary>
    /// <param name="node"></param>
    /// <param name="toolHeads"></param>
    /// <returns></returns>
    public class Mcode205 : Mcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            List<AgitoToolhead> involvedToolHeads = Utilities.GetInvolvedToolHeads(node, toolHeads, conversionState);

            foreach (AgitoToolhead toolHead in involvedToolHeads)
            {

                Axis xAxis = (Axis)toolHead.X;
                Axis yAxis = (Axis)toolHead.Y;
                Axis zAxis = (Axis)toolHead.Z;
                AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;

                if (conversionState.CNCParameters.ApplyJumpVelocity)
                {
                    List<AxisMove> auxMoves = new List<AxisMove>();
                    if (node.Arguments.ContainsKey('X'))
                    {
                        auxMoves.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(node.Arguments['X'] ?? 0) });
                    }
                    if (node.Arguments.ContainsKey('Y'))
                    {
                        auxMoves.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(node.Arguments['Y'] ?? 0) });
                    }
                    if (node.Arguments.ContainsKey('Z'))
                    {
                        auxMoves.Add(new AxisMove() { Port = zAxis.PortId, TargetPosition = zAxis.ConvertToCounts(node.Arguments['Z'] ?? 0) });
                    }
                    if (node.Arguments.ContainsKey('E'))
                    {
                        auxMoves.Add(new AxisMove() { Port = eAxis.PortId, TargetPosition = eAxis.ConvertToCounts(node.Arguments['E'] ?? 0) });
                    }

                    T15SetMaximalVelocityJumpParams maximalVelocityConfiguration = new T15SetMaximalVelocityJumpParams(auxMoves, VelocityJumpMode.ApplyJumpMode);
                    result.Add(maximalVelocityConfiguration.GetSegment());

                    auxMoves.Clear();
                }
            }

            return result;
        }
    }
}
