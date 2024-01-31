using CommonNet6.Settings;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Domain.Enums;
using Essentium3D.Gnode;
using Essentium3D.Hse.Interfaces.ToolHeads;

namespace Essentium3D.Hse.Models.Gcode
{
    public abstract class GcodeSegmentStreamerBase
    {
        public int TotalGcodeLines { get; }
        public string FileName { get; }
        public int LastProcessedGcodeLine { get; private set; }
        protected AgitoConverterBase _converter { get; set; }
        private StreamReader _fileStream { get; }
        private StreamWriter _debugStream { get; }
        private FileStream _innerfileStream { get; }
        private FileStream _innerdebugStream { get; }
        protected List<CNCSegment> _segmentBuffer;
        private Dictionary<int, Gnode.Gnode> _gnodeBuffer { get; }
        private readonly GnodeFactory _gnodeFactory;
        private readonly CncSettingsCommon _cncParameters;
        public static List<IToolhead> Toolheads;                    // This is static so that the Toolhead model may assign it without publishing to all models.  Kind of kludgy, but minimizes the linkage between models
                                                                    // may find a better way in the future.

        private int _bufSize { get; }
        private int _currentSegment { get; set; }
        protected readonly List<int> _segmentToGcodeLine = new List<int>();
        private bool _closed;

        public GcodeSegmentStreamerBase(string gcodeFileName, List<IToolhead> toolheads, CncSettingsCommon cncParameters, bool attachToPrint = false) 
                                 : this(gcodeFileName, cncParameters, attachToPrint)
        {
            Toolheads = toolheads;
        }

        public GcodeSegmentStreamerBase(string gcodeFileName, CncSettingsCommon cncParameters, bool attachToPrint = false)
        {
            FileName = gcodeFileName;
            _cncParameters = cncParameters;
            if (Toolheads == null)
            {
                throw new Exception("GcodeSegmentStreamerBase: Toolheads must not be null");
            }

            int bufferSize = cncParameters.StreamBufferSize ?? 50;
            _bufSize = bufferSize == 0 ? 50 : bufferSize;
            LastProcessedGcodeLine = 0;

            _segmentToGcodeLine.Clear();
            _segmentToGcodeLine.Add(0);

            _gnodeFactory = new GnodeFactory(); //Similar to a GnodeFactory 
            _gnodeFactory.InitializeMachineState();
            //TODO: Need to find a way to initialize specific parameters of the machine state
            foreach (var th in Toolheads)
            {
                _gnodeFactory.CreateGnode($"T{th.ID}");
                _gnodeFactory.CreateGnode($"M205 X{th.X.JumpVelocity} Y{th.Y.JumpVelocity} Z{th.Z.JumpVelocity}");
                _gnodeFactory.CreateGnode($"G92 X{th.X.Position} Y{th.Y.Position} Z{th.Z.Position}");
            }
            _gnodeBuffer = new Dictionary<int, Gnode.Gnode>();

            _innerfileStream = new FileStream(FileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            _fileStream = new StreamReader(_innerfileStream);

            string fullFileName = gcodeFileName + "_DEBUG.txt";

            // count lines since we won't be able to estimate progress via segments
            int tempLines = 0;
            using (StreamReader reader = new StreamReader(File.Open(FileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)))
            {
                TotalGcodeLines = 0;
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    tempLines++;
                    if (line.Length > 0 && !line.StartsWith(";"))
                    {
                        TotalGcodeLines = tempLines;
                    }
                }
            }

            File.Delete(fullFileName);
            _innerdebugStream = new FileStream(fullFileName, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
            _debugStream = new StreamWriter(_innerdebugStream);
        }

        /// <summary>
        /// Populates Segment Buffer with initial path segments and Extruder axis segments
        /// </summary>
        public virtual void CreateInitialPrintSegments()
        {
            _segmentBuffer = _converter.CreateInitialConfigurations();
            _segmentBuffer.AddRange(_converter.GetInitialESync());
            _converter.InitializeBedPosition();

            foreach (CNCSegment cs in _segmentBuffer)
            {
                _segmentToGcodeLine.Add(0);
            }
        }

        bool fileEnd = false;
        public CNCSegment GetSegment()
        {
            lock (_segmentBuffer)
            {
                while (_segmentBuffer.Count < _bufSize)
                {
                    string line = _fileStream.ReadLine();
                    if (line == null)
                    {
                        fileEnd = true;
                        break;
                    }

                    LastProcessedGcodeLine += 1;

                    if (_fileStream.Peek() == -1)
                    {
                        Console.WriteLine("EOF");
                    }

                    List<CNCSegment> segmentList =
                        ConvertFileLine(line, LastProcessedGcodeLine, _fileStream.Peek() == -1);

                    if (segmentList != null && segmentList.Count > 0)
                    {
                        foreach (CNCSegment cs in segmentList)
                        {
                            _segmentToGcodeLine.Add(LastProcessedGcodeLine);
                        }

                        _segmentBuffer.AddRange(segmentList);
                    }

                    // TODO: Do all velocity calculations in Gnode domain to allow insertions
                    // TODO: Implement a Look-Ahead (Corner Calculations, Smooth Look-Ahead)
                    // Swep forward 
                    for (int i = 0; i <= _segmentBuffer.Count - 1; i++)
                    {
                        CNCSegment motionA = _segmentBuffer.Where(s => s.isMotion).Skip(i).Take(1).SingleOrDefault();
                        CNCSegment motionB = _segmentBuffer.Where(s => s.isMotion).Skip(i + 1).Take(1).SingleOrDefault();



                        if (motionB != null && motionA != null)
                        {
                            Gnode.Gnode motionGnodeA = _gnodeBuffer[motionA.GcodeLine];
                            Gnode.Gnode motionGnodeB = _gnodeBuffer[motionB.GcodeLine];

                            if (motionGnodeA.IsPlaneMove && motionGnodeB.IsPlaneMove)
                            {
                                // Get StartVelocity for GnodeB and EndVelocity of GnodeA  A\._B
                                Utilities.SetCornerVelocity(motionGnodeA, motionGnodeB, VendorType.AGITO);
                                // Smoothed Look-Ahead
                                // GnodeA has both start and end velocities calculated, GnodeB is new so is missing the end velocity
                                // If Vmax is less than desired feedrate speed:
                                //  Calculate Maximum Velocity reached with half accel/decel values
                                //  Replace current desired feedrate speed with the new maximum velocity
                                //  If end velocity is higher than new speed reduce end velocity 
                                if (_cncParameters.UseSmoothLookAhead)
                                {
                                    double s = motionGnodeA.Length;
                                    double amax = motionGnodeA.Machine.CNC_XY_accel;
                                    double vs = motionGnodeA.StartVelocity;
                                    double ve = motionGnodeA.EndVelocity;
                                    double vf = motionGnodeA.Machine.Feedrate;
                                    double maxMachineV = motionGnodeA.Machine.CNC_XY_MaxSpeed;
                                    double tConst = .06;  // Experimentally found that if constant speed is reached for .06 sec, thats enough of a brake to not current cap. 
                                    double r = maxMachineV * maxMachineV / (maxMachineV * maxMachineV + maxMachineV * tConst * amax); // Ratio that will reduce the currentVMax to a value that we hit constant velocity at for tConst
                                    double currentVMax = Math.Sqrt(s * (amax * r) + (vs * vs + ve * ve) / 2.0);

                                    //Check condition of Smooth Look-ahead, if true replace feedrate with new Vmax with virtual accel
                                    if (vf >= currentVMax)
                                    {
                                        double virtualVMax = Math.Sqrt(s * (_cncParameters.AccelRatio_SmoothLookAhead * amax) + (vs * vs + ve * ve) / 2.0);
                                        motionGnodeA.Machine.Feedrate = (float)virtualVMax;
                                        motionA.Speed = Toolheads[0].X.ConvertToCounts(virtualVMax);
                                        //Check end velocity matches new speed
                                        motionA.EndVelocity = motionA.EndVelocity > motionA.Speed ? motionA.Speed : motionA.EndVelocity;
                                        motionGnodeA.EndVelocity = motionGnodeA.EndVelocity > motionGnodeA.Machine.Feedrate ? motionGnodeA.Machine.Feedrate : motionGnodeA.EndVelocity;
                                        motionA.GcodeSource += $" ;SmA ";
                                    }
                                }
                                // Other Look-ahead functions
                            }

                        }


                    }

                    // TODO: Implement a Look-Back (Decel Smooth, Temperature )

                    if (_cncParameters.UseDecelSmoothing)
                    {
                        for (int i = 0; i < _cncParameters.DecelSmoothingLookBack; i++)
                        {
                            //
                            // motionA ---> motionB
                            // we want to smooth the discontinuity between motionA end velocity and motionB end velocity
                            // which is typically the same as motionB velocity or lower or 0
                            CNCSegment motionC = null;
                            CNCSegment motionB = _segmentBuffer.Where(s => s.isMotion).Reverse().Skip(i).Take(1).SingleOrDefault();
                            CNCSegment motionA = _segmentBuffer.Where(s => s.isMotion).Reverse().Skip(i + 1).Take(1).SingleOrDefault();

                            // assign a C segment if available
                            if (i > 0)
                            {
                                motionC = _segmentBuffer.Where(s => s.isMotion).Reverse().Skip(i - 1).Take(1).SingleOrDefault();
                            }

                            // make sure everything is valid and we have a continuous motion with same axes group
                            if (motionB != null && motionA != null &&
                                motionB.InvolvedAxes.All(motionA.InvolvedAxes.Contains) &&
                                motionB.InvolvedAxes.Count == motionA.InvolvedAxes.Count)
                            {
                                Gnode.Gnode motionGnodeB = _gnodeBuffer[motionB.GcodeLine];
                                Gnode.Gnode motionGnodeA = _gnodeBuffer[motionA.GcodeLine];

                                // Get StartVelocity for GnodeB and EndVelocity of GnodeA
                                Utilities.SetCornerVelocity(motionGnodeA, motionGnodeB, VendorType.AGITO);

                                // will be null if we only have A and B, which means B is the last segment
                                // (and will have a zero end velocity)
                                if (motionC != null &&
                                    motionC.InvolvedAxes.All(motionB.InvolvedAxes.Contains) &&
                                    motionC.InvolvedAxes.Count == motionB.InvolvedAxes.Count)
                                {
                                    Gnode.Gnode motionGnodeC = _gnodeBuffer[motionC.GcodeLine];
                                    var tempEndVelB = motionGnodeB.EndVelocity;
                                    Utilities.SetCornerVelocity(motionGnodeB, motionGnodeC, VendorType.AGITO);
                                    if (tempEndVelB < motionGnodeB.EndVelocity) // prevent wiping out adjusted end velocities
                                    {
                                        motionGnodeB.EndVelocity = tempEndVelB;
                                        motionGnodeC.StartVelocity = tempEndVelB;
                                    }
                                }
                                if (motionA.EndVelocity > motionB.EndVelocity)
                                {
                                    double decel = -Toolheads[0].X.ConvertToCounts(_cncParameters.PathDeceleration);

                                    int speedA = (int)motionA.Speed;
                                    int speedB = (int)motionB.Speed;

                                    // use corner velocities for end velocities
                                    int endSpeedA = Toolheads[0].X.ConvertToCounts(motionGnodeA.EndVelocity);
                                    int endSpeedB = Toolheads[0].X.ConvertToCounts(motionGnodeB.EndVelocity);

                                    List<int> endPosA = motionA.Parameters.GetRange(0, motionA.InvolvedAxes.Count);
                                    List<int> endPosB = motionB.Parameters.GetRange(0, motionB.InvolvedAxes.Count);

                                    // cartesian distance from end positions from end of A to end of B
                                    double distB = Math.Sqrt(endPosB.Zip(endPosA, (a, b) => Math.Pow(b - a, 2)).Sum());

                                    // calculate if we can expect the machine to reach the end speed of B from the end speed of A
                                    // vfB ^ 2 = endSpeedA ^ 2 + 2 * decel * distB
                                    // so vfB is our best case final speed
                                    double speedASq = Math.Pow(endSpeedA, 2);
                                    double decelDist = 2.0 * decel * distB;
                                    double ldSum = speedASq + decelDist;
                                    if (ldSum > 0)
                                    {
                                        double vfB = Math.Sqrt(ldSum); // solve for best possible end velocity
                                                                       // calculate if we can expect the machine to reach the end speed of B from the end speed of A
                                                                       // vfB ^ 2 = endSpeedA ^ 2 + 2 * decel * distB
                                                                       // so vfB is our best case final speed
                                                                       //double speedBSq = Math.Pow(speedB, 2);
                                                                       //double decelDistB = 2.0 * decel * distB;
                                                                       //double ldSumB = speedBSq + decelDist;
                                                                       //double vfBB = Math.Sqrt(ldSumB); // solve for best possible end velocity
                                                                       //if (speedB > endSpeedB && double.IsNaN(vfBB))
                                                                       //{
                                                                       //    vfBB = Math.Sqrt(-ldSumB); // solve for best possible end velocity
                                                                       //} 
                                                                       // check if it's impossible to reach the end velocity
                                        if (vfB > endSpeedB)
                                        {
                                            // solve for new start velocity
                                            // endSpeedB ^ 2 = vo ^ 2 + 2 * decel * distB
                                            // vo ^ 2 = endSpeedB ^ 2 - 2 * decel * distB
                                            double vo = Math.Sqrt(Math.Pow(endSpeedB, 2) - 2 * decel * distB);

                                            // don't speed up the end of the first segment
                                            if (motionA.EndVelocity > (int)vo)
                                            {
                                                // leave a note
                                                motionA.GcodeSource +=
                                                $" ;A old velocity: {motionA.EndVelocity} new velocity: {(int)vo}";

                                                motionA.Parameters[motionA.Parameters.Count - 1] = (int)vo;
                                                motionA.EndVelocity = (int)vo;
                                                _gnodeBuffer[motionA.GcodeLine].EndVelocity =
                                                (float)Toolheads[0].Y.ConvertToUserUnits((int)vo);
                                            }

                                            if (Math.Abs(speedB - vo) < 1.0)
                                            {
                                                break;
                                            }

                                            // leave a note
                                            motionB.GcodeSource += $" ;B old velocity: {speedB} new velocity: {(int)vo}";

                                            // we can increase this velocity to reduce the decel jump
                                            // check for zero to avoid an infinite time segment if we
                                            // get a weird velocity
                                            if (vo != 0)
                                            {
                                                motionB.Parameters[motionB.Parameters.Count - 2] = (int)vo;
                                                _gnodeBuffer[motionB.GcodeLine].StartVelocity =
                                                    (float)Toolheads[0].X.ConvertToUserUnits((int)vo);
                                            }
                                        }
                                        else
                                        {
                                            if (motionA.EndVelocity > Toolheads[0].X.ConvertToCounts(motionGnodeA.EndVelocity))
                                            {
                                                motionA.GcodeSource +=
                                                    $" ;A old velocity: {motionA.EndVelocity} new velocity: {Toolheads[0].X.ConvertToCounts(motionGnodeA.EndVelocity)}";

                                                motionA.Parameters[motionA.Parameters.Count - 1] = Toolheads[0].X.ConvertToCounts(motionGnodeA.EndVelocity);
                                                motionA.EndVelocity = Toolheads[0].X.ConvertToCounts(motionGnodeA.EndVelocity);
                                                _gnodeBuffer[motionA.GcodeLine].EndVelocity = motionGnodeA.EndVelocity;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (motionA.EndVelocity > Toolheads[0].X.ConvertToCounts(motionGnodeA.EndVelocity))
                                        {
                                            motionA.GcodeSource +=
                                                $" ;A old velocity: {motionA.EndVelocity} new velocity: {Toolheads[0].X.ConvertToCounts(motionGnodeA.EndVelocity)}";

                                            motionA.Parameters[motionA.Parameters.Count - 1] = Toolheads[0].X.ConvertToCounts(motionGnodeA.EndVelocity);
                                            motionA.EndVelocity = Toolheads[0].X.ConvertToCounts(motionGnodeA.EndVelocity);
                                            _gnodeBuffer[motionA.GcodeLine].EndVelocity = motionGnodeA.EndVelocity;
                                        }
                                    }
                                }
                            }
                            if (motionB == null)
                            {
                                break;
                            }
                        }
                    }
                }

                if (_segmentBuffer.Count > 0)
                {
                    CNCSegment seg = _segmentBuffer.First();
                    _segmentBuffer.RemoveAt(0);
                    _currentSegment += 1;
                    seg.SegmentID = _currentSegment;
                    if (_debugStream.BaseStream != null)
                    {
                        _debugStream.WriteLine(
                            SegmentsUserProgram.ConvertToUserProgram(new List<CNCSegment>() { seg }, _currentSegment), 0);
                    }

                    if (_segmentBuffer.Count <= 0 || seg.GcodeLine != _segmentBuffer[0].GcodeLine)
                    {
                        _gnodeBuffer.Remove(seg.GcodeLine);
                    }

                    if (fileEnd)
                    {
                        // if it's the last segment in the buffer and the source gcode file has ended close debug file
                        if (_segmentBuffer.Count == 0)
                        {
                            Close();
                        }
                    }

                    return seg;
                }
            }

            return null;
        }

        public CNCSegment PeekBuffer()
        {
            return _segmentBuffer.Count > 0 ? _segmentBuffer.First() : null;
        }

        public bool SegmentAvailable()
        {
            return _segmentBuffer.Count > 0;
        }

        public int SegmentToGcodeLine(int segmentId)
        {
            if (segmentId < 0 || segmentId >= _segmentToGcodeLine.Count)
                return 0;
            return _segmentToGcodeLine[segmentId];
        }

        public void Close()
        {
            try
            {
                _debugStream?.Close();
                _debugStream?.Dispose();
            }
            catch { }
            closeStream(_innerfileStream);
            _closed = true;
        }

        private void closeStream(Stream stream)
        {
            try
            {
                stream?.Close();
                stream?.Dispose();
            }
            catch { }
        }


        private List<CNCSegment> ConvertFileLine(string line, int lineNo, bool lastline)
        {
            try
            {
                if (line.Length == 0 || line[0] == ';')
                    return new List<CNCSegment>();
                Gnode.Gnode gnode = _gnodeFactory.CreateGnode(line);
                gnode.Line = (uint)lineNo;

                _gnodeBuffer.Add(lineNo, gnode);

                if (gnode.Code != -1)
                {
                    RecordSamplePoints(gnode);                      // Check if we are on a new line and, if so, measure part Z height and adjust Z offset      

                    List<CNCSegment> list = _converter.ParseGnodeToSegment(gnode);

                    if (list != null)
                    {
                        list.ForEach(s =>
                        {
                            s.GcodeSource = $"line {lineNo}: {gnode}";
                            s.GcodeLine = lineNo;
                        }); //Tag segment with current gcode line

                        // Set end velocity to 0 of last motion (Using Last to cover G12 case where it returns a list of multiple motions using the same involved axes)
                        CNCSegment currentMotion = list.FirstOrDefault(s => s.isMotion); // Get current motion segment (if exists)
                        CNCSegment lastMotion = _segmentBuffer.LastOrDefault(s => s.isMotion); // Pull last movement off buffer
                        // bdc does not appear to be used // CNCSegment penultimateMotion = _segmentBuffer.Where(s => s.isMotion).Reverse().Skip(1).Take(1).SingleOrDefault(); // Pull last movement off buffer

                        // Involved Axis conditions
                        bool notSameInvolvedAxes = false;
                        if (currentMotion != null && lastMotion != null)
                        {
                            notSameInvolvedAxes = !currentMotion.InvolvedAxes.All(lastMotion.InvolvedAxes.Contains) || currentMotion.InvolvedAxes.Count != lastMotion.InvolvedAxes.Count;
                        }

                        // Check if end velocity = 0 is needed
                        if (lastMotion != null && (notSameInvolvedAxes || list.Any(s => s.isMotionBlocking)))
                        {
                            lastMotion.EndVelocity = 0;
                        }

                        bool condition1 = currentMotion?.GcodeSource.Contains('E') ?? false;
                        bool condition2 = lastMotion?.GcodeSource.Contains('E') ?? false;
                        // Check if transition from travel to print move
                        if (currentMotion != null && lastMotion != null && currentMotion.isMotion && lastMotion.isMotion && condition1 && !condition2)
                        {
                            lastMotion.EndVelocity = 0;
                        }

                        // Check if transition from travel to print move
                        if (currentMotion != null && lastMotion != null && currentMotion.isMotion && lastMotion.isMotion && !condition1 && condition2)
                        {
                            lastMotion.EndVelocity = 0;
                        }

                        // Check if is last gcode line
                        if (currentMotion != null && lastline)
                        {
                            currentMotion.EndVelocity = 0;
                        }



                        return list;
                    }
                }

                return new List<CNCSegment>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in Segment Conversion on line:{line} \n Base Error{ex}");
            }
        }

        /// <summary>
        /// Stub to record sample points for a later operation measuring height of the actual layer
        /// Override in machines that have this capability
        /// </summary>
        /// <param name="gnode">Gnode motion element</param>
        protected virtual void RecordSamplePoints(Gnode.Gnode gnode) { }

        /// <summary>
        /// Stub to return coordinates of sampling point to measure height at for machines that have this capability
        /// </summary>
        /// <param name="PickRandomly"></param>
        /// <returns>0-x 1-y coordinates of sampling point. 2-Z represents the expected ideal part height</returns>
        public virtual List<double[]> SamplingPoint() { return null; }
    }
}