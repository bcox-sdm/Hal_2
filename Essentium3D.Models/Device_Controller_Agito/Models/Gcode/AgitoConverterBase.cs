using CommonNet6;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Gnode;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.ToolHeads;
using System.Threading.Tasks.Dataflow;

namespace Essentium3D.Hse.Models.Gcode
{
    public abstract class AgitoConverterBase
    {
        protected IConversionState _conversionState;
        public Dictionary<string, ICode> Codes = new Dictionary<string, ICode>();

        public List<IToolhead> ToolHeads { get; }

        public int ComputerBufferSize { get; set; } = 10000;

        public AgitoConverterBase(List<IToolhead> toolHeads, Dictionary<string, ICode> codes) 
        {
            ToolHeads = toolHeads;
            Codes = codes;                  // Change AgitoConverterBase descendants to add to the dictionary as per that machine.  Eliminate this constructor BDC
        }

        public AgitoConverterBase(List<IToolhead> toolHeads, GnodeFactory gnodeFactory)
        {
            ToolHeads = toolHeads;

            CreateGCodes();

            gnodeFactory.InitializeMachineState();

            foreach (var th in toolHeads)
            {
                gnodeFactory.CreateGnode($"T{th.ID}");
                gnodeFactory.CreateGnode($"M205 X{th.X.JumpVelocity} Y{th.Y.JumpVelocity} Z{th.Z.JumpVelocity}");
                gnodeFactory.CreateGnode($"G92 X{th.X.Position} Y{th.Y.Position} Z{th.Z.Position}");
            }
        }

        public virtual void CreateGCodes()
        {
            Codes.Add("G4", new Gcode4());
            Codes.Add("G28", new Gcode28());
            Codes.Add("G92", new Gcode92());
        }

        /// <summary>
        /// Creates the Agito CNC Segment list of initial parameters loaded from Configuration file.
        /// </summary>
        /// <returns></returns>
        public List<CNCSegment> CreateInitialConfigurations()
        {
            List<CNCSegment> configuration = new List<CNCSegment>();

            // Initialize Path Vector Parameters
            configuration.AddRange(ConversionUtilities.GetPathVectorParameters(_conversionState.CNCParameters.PathAcceleration, _conversionState.CNCParameters.PathDeceleration));

            if (_conversionState.CNCParameters.ApplyJumpVelocity)
            {
                List<AxisMove> auxMoves = new List<AxisMove>();
                var toolHead = ToolHeads[0];

                // Get Jump Velocities from the Axis information
                Axis axis = (Axis)toolHead.X;
                auxMoves.Add(new AxisMove() { Port = axis.PortId, TargetPosition = axis.ConvertToCounts(axis.JumpVelocity) });
                axis = (Axis)toolHead.Y;
                auxMoves.Add(new AxisMove() { Port = axis.PortId, TargetPosition = axis.ConvertToCounts(axis.JumpVelocity) });
                axis = (Axis)toolHead.Z;
                auxMoves.Add(new AxisMove() { Port = axis.PortId, TargetPosition = axis.ConvertToCounts(axis.JumpVelocity) });

                //Create Segment and return
                T15SetMaximalVelocityJumpParams jumpVelocityConfiguration = new T15SetMaximalVelocityJumpParams(auxMoves, VelocityJumpMode.ApplyJumpMode);
                CNCSegment jumpVelocitySegment = jumpVelocityConfiguration.GetSegment();
                jumpVelocitySegment.GcodeSource = "; Jump Velocity ";
                configuration.Add(jumpVelocitySegment);
            }

            return configuration;
        }

        internal void InitializeBedPosition()
        {
            _conversionState.LastBedPositionInCounts = ToolHeads[0].Z.ConvertToCounts(ToolHeads[0].Z.Position);
        }

        public IEnumerable<CNCSegment> GetInitialESync()
        {

            List<CNCSegment> segments = new List<CNCSegment>();
            foreach (IToolhead toolhead in ToolHeads)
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
        /// <param name="node"> Gnode, Essentium structure that represents a line of gcode </param>
        /// <returns></returns>
        public List<CNCSegment> ParseGnodeToSegment(Gnode.Gnode node)
        {
            // New way
            if (Codes.ContainsKey(node.Command.ToString() + node.Code.ToString()))
            {
                List<CNCSegment> gcodeSegments = Codes[node.Command.ToString() + node.Code.ToString()].Convert(node, _conversionState);
                _conversionState.UpdatePositions(gcodeSegments);

                return gcodeSegments;
            }

            return null;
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
                    // Logger.WriteError("Read line {0}", lineNo);
                    try
                    {
                        if (line.Length == 0 || line[0] == ';')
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
                                if (window.Count > ComputerBufferSize)
                                {
                                    //Logger.WriteError("SendPackage");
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
            CNCSegment lastMotion = null;

            using (FileStream fs = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (BufferedStream bs = new BufferedStream(fs))
            using (StreamReader sr = new StreamReader(bs))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    lineNo++;
                    // Logger.WriteError("Read line {0}", lineNo);
                    try
                    {
                        if (line.Length == 0 || line[0] == ';')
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
                                        notSameInvolvedAxes = !currentMotion.InvolvedAxes.All(lastMotion.InvolvedAxes.Contains) || currentMotion.InvolvedAxes.Count != lastMotion.InvolvedAxes.Count;
                                    }
                                    //Check if end velocity = 0 is needed
                                    if (lastMotion != null && (notSameInvolvedAxes || list.Any(s => s.isMotionBlocking)))
                                    {
                                        lastMotion.EndVelocity = 0;
                                    }
                                    if (currentMotion != null)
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
