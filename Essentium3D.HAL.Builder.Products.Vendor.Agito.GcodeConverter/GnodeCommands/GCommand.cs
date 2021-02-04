using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using System.Linq;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GNodeCommand
{
    public class GCommand : IGnodeConverter
    {
        private Gnode.Gnode _Node;
        private List<IToolHeadConvertable> ToolHeads;
        public GCommand(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            _Node = node;
            ToolHeads = toolHeads;
        }

        public List<CNCSegment> Parse()
        {
            switch (_Node.Code)
            {
                case 0:
                case 1:
                    return Parse_G0_1(_Node, ToolHeads);
                case 12:
                    return Parse_G12(_Node, ToolHeads);
                case 28:
                    return Parse_G28(_Node, ToolHeads);
                case 4:
                    return Parse_G4(_Node);
                case 92:
                    return Parse_G92(_Node, ToolHeads);

            }
            return null;
        }


        private List<CNCSegment> Parse_G4(Gnode.Gnode node)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            int msTime = 0;
            if(node.Arguments.ContainsKey('S') && node.Arguments['S'] != null) //Check Seconds Command
            {
                msTime = (int)node.Arguments['S']*AuxiliaryConstants.SEC_TO_MS;
                
            }
            else
            {
                if(node.Arguments.ContainsKey('P') && (node.Arguments['P'] != null)) // Check miliseconds command
                {
                    msTime = (int)node.Arguments['P'];
                }
            }
            if(msTime > 0)
                result.Add(CNCSegmentTypes.Get_T4_DelaySegment(msTime));
            return result;
        }

        private List<CNCSegment> Parse_G0_1(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            
            List<CNCSegment> result = new List<CNCSegment>();

            List<AxisMove> axis = new List<AxisMove>();
            List<AxisMove> axisZ = new List<AxisMove>();

            IToolHeadConvertable toolHead = toolHeads[node.Machine.ActiveTool];

            double[] offsets = toolHead.Offsets;
            IAxisConvertable xAxis = toolHead.getX();
            IAxisConvertable yAxis = toolHead.getY();
            IAxisConvertable zAxis = toolHead.getZ();
            IExtruderConvertable eAxis = toolHead.getExtruder();
            Register registerExtRatio = eAxis.CncRatio;
            Register registerExtTarget = eAxis.CncTarget;
            Register registerMotionMode = eAxis.CncMotionMode;
            Register registerExtSpeed = eAxis.CncSpeed;
             
            //TODO: Change to Enum (Probably on Gnode library)
            if (node.Arguments.ContainsKey('X'))
            {
                axis.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(node.X + offsets[0]) });
            }
            if (node.Arguments.ContainsKey('Y'))
            {
                axis.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(node.Y + offsets[1]) });
            }


            if (node.Arguments.ContainsKey('Z'))  //Assuming we only have Z only motions
            {
                //Prepare Z Motion Segments
                int feedRate = zAxis.ConvertToCounts(node.Machine.Feedrate);
                if (node.Code == 28)
                {
                    feedRate = AuxiliaryConstants.G28_FEEDRATE_Z_TEMPORARY_MM_S;
                }
                axisZ.Add(new AxisMove() { Port = zAxis.PortId, TargetPosition = zAxis.ConvertToCounts(node.Z + offsets[2]) });
                var newSegmentZ = new T1LinearMove(axisZ, feedRate, endSpeed: 0);

                
                if(!ConversionState.Instance.IsLastZMotion) //Check if first Z Motion
                {
                    result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(ConversionState.Instance.CNCParameters.AgitoInternalFeedRateOverride,
                                                                   zAxis.ConvertToCounts(ConversionState.Instance.CNCParameters.VerticalAcceleration),
                                                                   zAxis.ConvertToCounts(ConversionState.Instance.CNCParameters.VerticalDeceleration),
                                                                   (JerkType)(ConversionState.Instance.CNCParameters.VerticalJerk)));
                }

                SetERatio(result, registerExtRatio, 0);
                result.Add(newSegmentZ.GetSegment());
                ConversionState.Instance.IsLastZMotion = true;
            }

            if (node.Arguments.ContainsKey('E'))
            {
                if (node.IsOnlyEMove)  //Only E motion || node.IsOnlyEMove
                {
                    //Conversion to Micrometers
                    int feedRate = eAxis.ConvertToCounts(node.Machine.Feedrate);
                    int distance = eAxis.ConvertToCounts(node.E_delta);  // [um] 
                    if (distance == 0)
                        distance = 1;
                    if (node.Code == 28)
                    {
                        feedRate = eAxis.ConvertToCounts(AuxiliaryConstants.G28_FEEDRATE_E_TEMPORARY_MM_S);  // [um/s] TODO: Use CNCInit default Home Speed
                    }
                    var eOnlyMotion = new T18MultipleWriteToUserArrayAndWait(
                                registerExtTarget.ArrayType,
                                registerExtTarget.Index,
                                new int[] { distance, feedRate, 1, (int)ExtruderMotionModeType.PTP },
                                registerMotionMode.Index,
                                TriggerType.EqualTo,
                                (int)ExtruderMotionModeType.STANDBY,
                                cncAxisId: registerExtTarget.PortId);

                    SetERatio(result, registerExtRatio, 0);
                    result.Add(eOnlyMotion.GetSegment());
                }
                else
                {
                    double eRatio = node.ERatio;
                    SetERatio(result, registerExtRatio, (int)(eRatio * AuxiliaryConstants.E_RATIO_MULTIPLIER * xAxis.UserUnits.UnitsPerCountRatio * eAxis.UserUnits.CountsPerUnitRatio));
                }
            }
            else
            {
                SetERatio(result, registerExtRatio, 0);
            }

            if (axis.Count > 0)
            {
                if (ConversionState.Instance.IsLastZMotion) //Check if last is Z Motion
                {
                    //Recover Path Vector Parameters
                    result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(ConversionState.Instance.CNCParameters.AgitoInternalFeedRateOverride,
                                                                    xAxis.ConvertToCounts(ConversionState.Instance.CNCParameters.PathAcceleration),
                                                                    xAxis.ConvertToCounts(ConversionState.Instance.CNCParameters.PathDeceleration),
                                                                    (JerkType)(ConversionState.Instance.CNCParameters.PathJerk)));

                    ConversionState.Instance.IsLastZMotion = false;
                }
                if (node.Length < double.Epsilon)
                    return result;
                int feedRate = xAxis.ConvertToCounts(node.Machine.Feedrate);
                T1LinearMove newSegment = new T1LinearMove(axis, feedRate, feedRate);
                result.Add(newSegment.GetSegment());
            }

            return result;
        }

        /// <summary>
        /// Cleaning Routine: 
        /// G12: Both heads perform cleaning routine
        /// G12 T[0-9]: Selected T[0-9] performs cleaning routine
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <returns></returns>
        private List<CNCSegment> Parse_G12(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            if (ConversionState.Instance.IsLastZMotion) //Check if last is Z Motion
            {
                //Recover Path Vector Parameters
                result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(ConversionState.Instance.CNCParameters.AgitoInternalFeedRateOverride,
                                                                toolHeads[0].getX().ConvertToCounts(ConversionState.Instance.CNCParameters.PathAcceleration),
                                                                toolHeads[0].getX().ConvertToCounts(ConversionState.Instance.CNCParameters.PathDeceleration),
                                                                (JerkType)(ConversionState.Instance.CNCParameters.PathJerk)));

                ConversionState.Instance.IsLastZMotion = false;
            }

            if (node.Arguments.ContainsKey('T')) // Specific head is selected
            {
                IToolHeadConvertable toolHead = toolHeads[(int)node.Arguments['T']];
                
                IAxisConvertable xAxis = toolHead.getX();
                IAxisConvertable yAxis = toolHead.getY();
                double[] wipePosition = toolHead.WipePosition;
                int wipeFeedrateCounts = xAxis.ConvertToCounts(toolHead.WipeFeedrate);
                List<double[]> wipeMoves = toolHead.WipeMoves;

                IExtruderConvertable eAxis = toolHead.getExtruder();
                Register registerExtRatio = eAxis.CncRatio;
                SetERatio(result, registerExtRatio, 0);

                foreach (double[] move in wipeMoves)
                {

                    List<AxisMove> axisMotions = new List<AxisMove>();
                    axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(wipePosition[0] + move[0] ) });
                    axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(wipePosition[1] + move[1] ) });
                    T1LinearMove newSegment = new T1LinearMove(axisMotions, wipeFeedrateCounts, wipeFeedrateCounts);
                    result.Add(newSegment.GetSegment());
                }
            }
            else // All Heads move
            {
                List<IToolHeadConvertable> tools = (from toolhead in toolHeads
                                                    select toolhead as IToolHeadConvertable).ToList();

                int wipeFeedrateCounts = tools[0].getX().ConvertToCounts(tools[0].WipeFeedrate);

                for (int i = 0; i < tools[0].WipeMoves.Count; ++i)
                {
                    List<AxisMove> axisMotions = new List<AxisMove>();

                    foreach (IToolHeadConvertable toolHead in tools)
                    {

                        IExtruderConvertable eAxis = toolHead.getExtruder();
                        Register registerExtRatio = eAxis.CncRatio;
                        SetERatio(result, registerExtRatio, 0);
                        IAxisConvertable xAxis = toolHead.getX();
                        IAxisConvertable yAxis = toolHead.getY();
                        double[] wipePosition = toolHead.WipePosition;
                        double[] wipeMove = toolHead.WipeMoves[i];

                        axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(wipePosition[0] + wipeMove[0]) });
                        axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(wipePosition[1] + wipeMove[1]) });
                    }

                    T1LinearMove newSegment = new T1LinearMove(axisMotions, wipeFeedrateCounts, wipeFeedrateCounts);
                    result.Add(newSegment.GetSegment());
                }
            }
            if(result.Count > 0)
            {
                result.Last().EndVelocity = 0;
            }

            return result;
        }

        private List<CNCSegment> Parse_G28(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {

            List<CNCSegment> result = new List<CNCSegment>();
            List<AxisMove> axisMotions = new List<AxisMove>();

            IToolHeadConvertable toolHead = toolHeads[node.Machine.ActiveTool];

            double[] offsets = toolHead.Offsets;
            IAxisConvertable xAxis = toolHead.getX();
            IAxisConvertable yAxis = toolHead.getY();
            IAxisConvertable zAxis = toolHead.getZ();

            int feedRate = xAxis.ConvertToCounts(ConversionState.Instance.CNCParameters.HomingXYSpeed);


            axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(node.X) });
            axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(node.Y) });

            T1LinearMove newSegment = new T1LinearMove(axisMotions, feedRate, 0);
            result.Add(newSegment.GetSegment());
        
            return result;
        }

        private void SetERatio(List<CNCSegment> result, Register registerExtRatio, int eRatio)
        {
            if (ConversionState.Instance.LastEratio != eRatio) //Check if E ratio is different from 0
            {
                result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(
                       registerExtRatio.ArrayType,
                       registerExtRatio.Index,
                       eRatio,
                       registerExtRatio.PortId));

            }
            ConversionState.Instance.LastEratio = eRatio;
        }


        private List<CNCSegment> Parse_G92(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            List<AxisMove> axis = new List<AxisMove>();
            var toolHead = toolHeads[node.Machine.ActiveTool];

            IAxisConvertable xAxis = toolHead.getX();
            IAxisConvertable yAxis = toolHead.getY();
            IAxisConvertable zAxis = toolHead.getZ();
            IExtruderConvertable eAxis = toolHead.getExtruder();
            Register registerExtRatio = eAxis.CncRatio;
            Register registerExtTarget = eAxis.CncTarget;
            Register registerMotionMode = eAxis.CncMotionMode;
            Register registerExtSpeed = eAxis.CncSpeed;

            if (node.Arguments.ContainsKey('X'))
            {
                axis.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(node.X) });
            }
            if (node.Arguments.ContainsKey('Y'))
            {
                axis.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(node.Y) });
            }
            if (node.Arguments.ContainsKey('Z'))
            {
                axis.Add(new AxisMove() { Port = zAxis.PortId, TargetPosition = zAxis.ConvertToCounts(node.Z) });
            }
            if (node.Arguments.ContainsKey('E'))
            {
                int targetPosition = eAxis.ConvertToCounts(node.E);  
                var wait = new T18MultipleWriteToUserArrayAndWait(
                    registerExtTarget.ArrayType, registerExtTarget.Index,
                    new int[] { targetPosition, 0, 1, (int)ExtruderMotionModeType.SET_POSITION }, // 0 is for extruderSpeed, 1 is for extruderSynchronizationEnabled
                    registerMotionMode.Index,
                    TriggerType.EqualTo,
                    (int)ExtruderMotionModeType.STANDBY,
                    cncAxisId: registerExtTarget.PortId);
                result.Add(wait.GetSegment());
            }
            if (axis.Count > 0)
            {
                T13SetPositions newSegment = new T13SetPositions(axis);
                result.Add(newSegment.GetSegment());
            }
            return result;
        }
    }
}
