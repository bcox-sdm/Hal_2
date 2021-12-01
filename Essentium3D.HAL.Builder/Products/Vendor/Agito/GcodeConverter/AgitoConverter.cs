using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Gnode;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Factory;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.HSEBaseGcodeClasses.Interfaces;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter
{
    public class AgitoConverter
    {
        List<AgitoToolhead> ToolHeads { get; }
        public int ComputerBufferSize { get; set; } = 10000;
        
        private ConversionState _conversionState = new ConversionState();
        private Dictionary<int, ICode> _mCodes = new Dictionary<int, ICode>();

        public AgitoConverter(List<AgitoToolhead> toolHeads, CNCParametersType cncParameters, BedParametersType bedParameters, Dictionary<int, ICode> mCodes) // Update all instances of AgitoConverter to intake a codes dictionary. Alexi
        {
            ToolHeads = toolHeads;
            _conversionState.InitializeParameters(cncParameters, bedParameters);
            _mCodes = mCodes;  // Change the pass in to be all inclusive codes dictionary. Alexi
        }

        /// <summary>
        /// Creates the Agito CNC Segment list of initial parameters loaded from Configuration file.
        /// </summary>
        /// <returns></returns>
        public List<CNCSegment> CreateInitialConfigurations()
        {


            List<CNCSegment> configuration = new List<CNCSegment>();
            Axis axis = (Axis)ToolHeads[0].X;
            T5SetVectorParams vectorConfiguration = new T5SetVectorParams(_conversionState.CNCParameters.AgitoInternalFeedRateOverride,
                                                                        axis.ConvertToCounts(_conversionState.CNCParameters.PathAcceleration),
                                                                        axis.ConvertToCounts(_conversionState.CNCParameters.PathDeceleration),
                                                                        (int)_conversionState.CNCParameters.PathJerk);
            CNCSegment vectorParamsSegments = vectorConfiguration.GetSegment();
            vectorParamsSegments.GcodeSource = ";Initial Vector Params";
            configuration.Add(vectorParamsSegments);
            
            /*
            T6SetCornerParams cornerConfiguration = new T6SetCornerParams(InitialCncConfiguration.Corner.Type, (int)InitialCncConfiguration.Corner.RadiusMethod, (int)InitialCncConfiguration.Corner.RadiusOnError, InitialCncConfiguration.Corner.AxisAcceleration, InitialCncConfiguration.Corner.MinimalAngle, (int)InitialCncConfiguration.Corner.LimitType);
            configuration.Add(cornerConfiguration.GetSegment());

            */
            
            
            if(_conversionState.CNCParameters.ApplyJumpVelocity)
            {
                List<AxisMove> auxMoves = new List<AxisMove>();

                foreach (IToolHeadHSE toolHead in ToolHeads)
                {
                    axis = (Axis)toolHead.X;
                    auxMoves.Add(new AxisMove() { Port = axis.PortId, TargetPosition = axis.ConvertToCounts(axis.JumpVelocity) });
                    axis = (Axis)toolHead.Y;
                    auxMoves.Add(new AxisMove() { Port = axis.PortId, TargetPosition = axis.ConvertToCounts(axis.JumpVelocity) });
                    if (toolHead.ID == 0)
                    {
                        axis = (Axis)toolHead.Z;
                        auxMoves.Add(new AxisMove() { Port = axis.PortId, TargetPosition = axis.ConvertToCounts(axis.JumpVelocity) });
                    }
                }
                T15SetMaximalVelocityJumpParams maximalVelocityConfiguration = new T15SetMaximalVelocityJumpParams(auxMoves, VelocityJumpMode.ApplyJumpMode);
                CNCSegment jumpVelocitySegment = maximalVelocityConfiguration.GetSegment();
                jumpVelocitySegment.GcodeSource = "; Initial JumpVelocity";
                configuration.Add(jumpVelocitySegment);

                auxMoves.Clear();
            }
            

            /*
            foreach (IToolHeadConvertable toolHead in ToolHeads)
            {
                axis = toolHead.getX();
                auxMoves.Add(new AxisMove() { Port = axis.PortId, MaxAcceleration = axis.ConvertToCounts(axis.MaxAcceleration) });
                axis = toolHead.getY();
                auxMoves.Add(new AxisMove() { Port = axis.PortId, MaxAcceleration = axis.ConvertToCounts(axis.MaxAcceleration) });
                if (toolHead.getId() == 0)
                {
                    axis = toolHead.getZ();
                    auxMoves.Add(new AxisMove() { Port = axis.PortId, MaxAcceleration = axis.ConvertToCounts(axis.MaxAcceleration) });
                }
            }
            T16SetAxesMaximalAccelerations maximalAccelerationsConfiguration = new T16SetAxesMaximalAccelerations(auxMoves);
            configuration.Add(maximalAccelerationsConfiguration.GetSegment());
            */
            return configuration;
        }

        public IEnumerable<CNCSegment> GetInitialESync()
        {

            List<CNCSegment> segments = new List<CNCSegment>();
            foreach(IToolHeadHSE toolhead in ToolHeads)
            {

                AgitoExtruder eAxis = (AgitoExtruder)toolhead.Extruder;
                Register registerExtRatio = eAxis.CncRatio;
                Register registerExtTarget = eAxis.CncTarget;
                Register registerMotionMode = eAxis.CncMotionMode;
                Register registerExtSpeed = eAxis.CncSpeed;
                Register registerKValue = eAxis.CncKValue;

                //Set Eratio to 0
                segments.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(
                   registerExtRatio.ArrayType,
                   registerExtRatio.Index,
                   0,
                   registerExtRatio.PortId));
                segments.Last().GcodeSource = $"Initial Eratio = 0 T{toolhead.ID}";
                //Set Kfactor to 0
                segments.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(
                   registerKValue.ArrayType,
                   registerKValue.Index,
                   0,
                   registerKValue.PortId));

                segments.Last().GcodeSource = $"Initial M900 K0 T{toolhead.ID}";
                //Enable Synchronized
                int targetPosition = 0;
                segments.Add(CNCSegmentTypes.Get_T18_MultipleWriteToArrayAndWait(
                    registerExtTarget.ArrayType, registerExtTarget.Index,
                    new int[] { targetPosition, 0, 1, (int)ExtruderMotionModeType.SET_POSITION }, // 0 is for extruderSpeed, 1 is for extruderSynchronizationEnabled
                    registerMotionMode.Index,
                    TriggerType.EqualTo,
                    (int)ExtruderMotionModeType.STANDBY,
                    cncAxisId: registerExtTarget.PortId));
                segments.Last().GcodeSource = $"Initial G92 E0 T{toolhead.ID}";
            }
            return segments;
        }

        /// <summary>
        /// Convert a sequence of <paramref name="nodes"/> to a list of Agito CNC segments
        /// </summary>
        /// <param name="nodes"> Gnode list</param>
        /// <returns></returns>
        public List<CNCSegment> ParseGnodeToSegment(List<Gnode.Gnode> nodes, List<AgitoToolhead> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            foreach (Gnode.Gnode node in nodes)
            {
                IGnodeConverter converter = GnodeCommandsConverterFactory.Instance.Create(node, toolHeads, _conversionState);
                List<CNCSegment> segment = converter?.Parse();
                if (segment != null)
                {
                    result.AddRange(segment);
                }
            }
            _conversionState.UpdatePositions(result);
            return result;
        }


        /// <summary>
        /// Convert a sequence of <paramref name="nodes"/> to a list of Agito CNC segments
        /// </summary>
        /// <param name="node"> Gnode, Essentium structure that represents a line of gcode </param>
        /// <returns></returns>
        public List<CNCSegment> ParseGnodeToSegment(Gnode.Gnode node)
        {
            // Old way
            IGnodeConverter converter = GnodeCommandsConverterFactory.Instance.Create(node, ToolHeads, _conversionState);
            List<CNCSegment> segmentList = converter?.Parse();
            _conversionState.UpdatePositions(segmentList);

            // New way
            List<CNCSegment> alexisSEgmentList = _mCodes[node.Code].Convert(node, ToolHeads, _conversionState); // Probablyy want to change to all inclusive codes dictionary
            _conversionState.UpdatePositions(alexisSEgmentList);
            return segmentList;
        }

        /// <summary>
        /// Convert GcodeFile to Segments, user need to preload initial configuration first
        /// </summary>
        /// <param name="target"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        public async Task ConvertFileAsync(ITargetBlock<IEnumerable<CNCSegment>> target, string file)
        {
            List<CNCSegment> window = new List<CNCSegment>();
            int lineNo = 0;
            GnodeFactory gnodeFactory = new GnodeFactory(); //Similar to a GnodeFactory 
            gnodeFactory.InitializeMachineState();
            //TO Read Only SegmentsFiles
            // List<CNCSegment> list = UserProgram.ConvertToSegments(file);
            // await target.SendAsync(list);

            using (StreamReader reader = File.OpenText(file))
            {

                while (!reader.EndOfStream)
                {
                    string line = await reader.ReadLineAsync();
                    lineNo++;
                    // Logger.WriteLine("Read line {0}", lineNo);
                    try
                    {
                        if ((line.Length == 0 || line[0] == ';'))
                            continue;
                        Gnode.Gnode gnode = gnodeFactory.CreateGnode(line);
                        if (gnode.Code != -1)
                        {
                            List<CNCSegment> list = ParseGnodeToSegment(gnode);

                            if (list == null)
                            {
                            }
                            else
                            {
                                window.AddRange(list);
                                //int bufferAvalible = InitialCncConfiguration.ComputerBufferSize > Controllers[0].CNC.FreeSpace ? InitialCncConfiguration.ComputerBufferSize : InitialCncConfiguration.ComputerBufferSize; 
                                if (window.Count > this.ComputerBufferSize)
                                {
                                    //Logger.WriteLine("SendPackage");
                                    await target.SendAsync(window);
                                    window.Clear();
                                }
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Error in Segment Conversion on line:{line} \n Base Error{ex}");
                    }
                }
            }
            if (window.Any())
            {
                await target.SendAsync(window);
            }
            target.Complete();

        }

        /// <summary>
        /// Convert File to List of CNC Segments using Gnode, user needs to push configuration segments first
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public List<CNCSegment> ConvertFileSync(string file)
        {

            List<CNCSegment> window = new List<CNCSegment>();

            int lineNo = 0;
            GnodeFactory gnodeFactory = new GnodeFactory(); //Similar to a GnodeFactory 
            gnodeFactory.InitializeMachineState();
            //TO Read Only SegmentsFiles
            // List<CNCSegment> list = UserProgram.ConvertToSegments(file);
            // await target.SendAsync(list);
            CNCSegment lastMotion= null;

            using (FileStream fs = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (BufferedStream bs = new BufferedStream(fs))
            using (StreamReader sr = new StreamReader(bs))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    lineNo++;
                    // Logger.WriteLine("Read line {0}", lineNo);
                    try
                    {
                        if ((line.Length == 0 || line[0] == ';'))
                            continue;
                        Gnode.Gnode gnode = gnodeFactory.CreateGnode(line);
                        if (gnode.Code != -1)
                        {
                            List<CNCSegment> list = ParseGnodeToSegment(gnode);

                            if (list != null)
                            {
                                if (window.Count > 0)
                                {
                                    //Set end velocity to 0 of last motion (Using Last to cover G12 case where it returns a list of multiple motions using the same involved axes)
                                    CNCSegment currentMotion = list.LastOrDefault(s => s.isMotion); //Get current motion segment (if exists)
                                    
                                    // Involved Axis conditions
                                    bool notSameInvolvedAxes = false;
                                    if (currentMotion != null && lastMotion != null)
                                    {
                                        notSameInvolvedAxes = !(currentMotion.InvolvedAxes.All(lastMotion.InvolvedAxes.Contains)) || (currentMotion.InvolvedAxes.Count != lastMotion.InvolvedAxes.Count);
                                    }
                                    //Check if end velocity = 0 is needed
                                    if (lastMotion != null && (notSameInvolvedAxes || list.Any(s => s.isMotionBlocking)))
                                    {
                                        lastMotion.EndVelocity = 0;
                                    }
                                    if(currentMotion != null)
                                        lastMotion = currentMotion;
                                }
                                list.ForEach(s => s.GcodeSource = $"line {lineNo}: {gnode}");   //Tag segment with current gcode line
                                window.AddRange(list);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Error in Segment Conversion on line:{line} \n Base Error{ex}");
                    }
                }
                //For last segment
                if (window.Count > 0)
                {
                    //Set end velocity to 0 of last motion
                    if (lastMotion != null)
                    {
                        lastMotion.EndVelocity = 0;
                    }
                }
            }
            return window;
        }

    }
}
