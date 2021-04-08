using Essentium3D.Agito.Core.Segments;
using Essentium3D.Gnode;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Essentium3D.AMC;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.Domain.Enums;
using Newtonsoft.Json;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter
{
    public class GcodeSegmentStreamer
    {
        public int TotalGcodeLines { get; }
        public string FileName { get; }
        public int LastProcessedGcodeLine { get; private set; }
        [JsonProperty]
        private AgitoConverter _converter { get; }
        private StreamReader _fileStream { get; }
        private StreamWriter _debugStream { get; }
        [JsonProperty]
        private List<CNCSegment> _segmentBuffer { get; }
        [JsonProperty]
        private Dictionary<int, Gnode.Gnode> _gnodeBuffer { get; }
        [JsonProperty]
        private readonly GnodeFactory _gnodeFactory;
        [JsonProperty]
        private readonly CNCParametersType _cncParameters;
        [JsonProperty]
        private readonly List<IToolHeadConvertable> _toolheads;
        [JsonProperty]
        private int _bufSize { get; }
        [JsonProperty]
        private int _currentSegment { get; set; }
        [JsonProperty]
        private readonly List<int> _segmentToGcodeLine = new List<int>();

        private bool _closed;

        ~GcodeSegmentStreamer()
        {
            Console.WriteLine("GcodeSegmentStreamer finalizer");
            if (_closed) return;
            lock (_segmentBuffer)
            {
                File.WriteAllText("gcode_streamer_state.json", JsonConvert.SerializeObject(
                    this, new JsonSerializerSettings()
                    {
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    }));
            }
        }

        public GcodeSegmentStreamer(string gcodeFileName, List<IToolHeadConvertable> toolheads, CNCParametersType cncParameters, MachineParametersType machineParameters, int bufferSize = 40, bool attachToPrint = false)
        {
            FileName = gcodeFileName;
            _converter = new AgitoConverter(toolheads, cncParameters, machineParameters);
            _cncParameters = cncParameters;
            _toolheads = toolheads;
            _bufSize = bufferSize;
            LastProcessedGcodeLine = 0;

            _segmentToGcodeLine.Clear();
            _segmentToGcodeLine.Add(0);

            _gnodeFactory = new GnodeFactory(); //Similar to a GnodeFactory 
            _gnodeFactory.InitializeMachineState();
            //TODO: Need to find a way to initialize specific parameters of the machine state
            foreach(IToolHeadConvertable th in toolheads)
            {
                _gnodeFactory.CreateGnode($"T{th.getId()}");
                _gnodeFactory.CreateGnode($"M205 X{th.getX().JumpVelocity} Y{th.getY().JumpVelocity} Z{th.getZ().JumpVelocity}");
            }

            _gnodeBuffer = new Dictionary<int, Gnode.Gnode>();

            _fileStream = new StreamReader(FileName);

            string fullFileName = gcodeFileName + "_DEBUG.txt";

            // count lines since we won't be able to estimate progress via segments
            int tempLines = 0;
            using (StreamReader reader = new StreamReader(File.Open(FileName, FileMode.Open, FileAccess.Read, FileShare.Read)))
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
            
            _segmentBuffer = _converter.CreateInitialConfigurations();
            _segmentBuffer.AddRange(_converter.GetInitialESync());

            foreach (CNCSegment cs in _segmentBuffer)
            {
                _segmentToGcodeLine.Add(0);
            }

            File.Delete(fullFileName);
            
            _debugStream = File.AppendText(fullFileName);
        }

        public CNCSegment GetSegment()
        {
            bool fileEnd = false;
            lock(_segmentBuffer)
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

                    if (_cncParameters.UseDecelSmoothing)
                    {
                        for (int i = 0; i < _cncParameters.DecelSmoothingLookBack; i++)
                        {
                            //
                            // motionA ---> motionB
                            // we want to smooth the discontinuity between motionA end velocity and motionB end velocity
                            // which is typically the same as motionB velocity or lower or 0
                            CNCSegment motionC = null;
                            CNCSegment motionB = _segmentBuffer.Where(s => s.isMotion).Reverse().Skip(i).Take(1)
                                .SingleOrDefault();
                            CNCSegment motionA = _segmentBuffer.Where(s => s.isMotion).Reverse().Skip(i + 1).Take(1)
                                .SingleOrDefault();

                            // assign a C segment if available
                            if (i > 0)
                            {
                                motionC = _segmentBuffer.Where(s => s.isMotion).Reverse().Skip(i - 1).Take(1)
                                    .SingleOrDefault();
                            }

                            // make sure everything is valid and we have a continuous motion with same axes group
                            if (motionB != null && motionA != null &&
                                motionB.InvolvedAxes.All(motionA.InvolvedAxes.Contains) &&
                                motionB.InvolvedAxes.Count == motionA.InvolvedAxes.Count)
                            {
                                Gnode.Gnode motionGnodeB = _gnodeBuffer[motionB.GcodeLine];
                                Gnode.Gnode motionGnodeA = _gnodeBuffer[motionA.GcodeLine];

                                Utilities.SetCornerVelocity(motionGnodeA, motionGnodeB, VendorType.AGITO);

                                // will be null if we only have A and B, which means B is the last segment
                                // (and will have a zero end velocity)
                                if (motionC != null &&
                                    motionC.InvolvedAxes.All(motionB.InvolvedAxes.Contains) &&
                                    motionC.InvolvedAxes.Count == motionB.InvolvedAxes.Count)
                                {
                                    Gnode.Gnode motionGnodeC = _gnodeBuffer[motionC.GcodeLine];
                                    Utilities.SetCornerVelocity(motionGnodeB, motionGnodeC, VendorType.AGITO);
                                }

                                double decel = -_toolheads[0].getX().ConvertToCounts(_cncParameters.PathDeceleration);

                                int speedA = motionA.Parameters[motionA.Parameters.Count - 2];
                                int speedB = motionB.Parameters[motionB.Parameters.Count - 2];

                                // use corner velocities for end velocities
                                int endSpeedA = _toolheads[0].getX().ConvertToCounts(motionGnodeA.EndVelocity);
                                int endSpeedB = _toolheads[0].getX().ConvertToCounts(motionGnodeB.EndVelocity);

                                List<int> endPosA = motionA.Parameters.GetRange(0, motionA.InvolvedAxes.Count);
                                List<int> endPosB = motionB.Parameters.GetRange(0, motionB.InvolvedAxes.Count);

                                // cartesian distance from end positions from end of A to end of B
                                double distB = Math.Sqrt(endPosB.Zip(endPosA, (a, b) => Math.Pow(b - a, 2)).Sum());

                                // vf^2 = sqrt( penultimate )
                                double speedASq = Math.Pow(endSpeedA, 2);
                                double decelDist = 2.0 * decel * distB;
                                double ldSum = speedASq + decelDist;
                                double vfB = Math.Sqrt(ldSum); // solve for best possible end velocity

                                // check if it's impossible to reach the end velocity
                                if (vfB > endSpeedB)
                                {
                                    // solve for new start velocity
                                    double vo = Math.Sqrt(Math.Pow(endSpeedB, 2) - 2 * decel * distB);

                                    // don't speed up the end of the first segment
                                    if (motionA.EndVelocity > (int) vo)
                                    {
                                        // leave a note
                                        motionA.GcodeSource +=
                                            $" ;A old velocity: {motionA.EndVelocity} new velocity: {(int) vo}";

                                        motionA.EndVelocity = (int) vo;
                                        _gnodeBuffer[motionA.GcodeLine].EndVelocity =
                                            (float) _toolheads[0].getX().ConvertToUserUnits((int) vo);
                                    }

                                    // leave a note
                                    motionB.GcodeSource += $" ;B old velocity: {speedB} new velocity: {(int) vo}";

                                    // we can increase this velocity to reduce the decel jump
                                    // check for zero to avoid an infinite time segment if we
                                    // get a weird velocity
                                    if (vo != 0)
                                    {
                                        motionB.Parameters[motionB.Parameters.Count - 2] = (int) vo;
                                        _gnodeBuffer[motionB.GcodeLine].StartVelocity =
                                            (float) _toolheads[0].getX().ConvertToUserUnits((int) vo);
                                    }
                                }
                                else
                                {
                                    break;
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
                    _debugStream.WriteLine(
                        SegmentsUserProgram.ConvertToUserProgram(new List<CNCSegment>() {seg}, _currentSegment), 0);

                    if (_segmentBuffer.Count <= 0 || seg.GcodeLine != _segmentBuffer[0].GcodeLine)
                    {
                        _gnodeBuffer.Remove(seg.GcodeLine);
                    }

                    if (fileEnd)
                    {
                        // if it's the last segment in the buffer and the source gcode file has ended close debug file
                        if (_segmentBuffer.Count == 0)
                        {
                            _debugStream.Close();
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
            _fileStream?.Close();
            _debugStream?.Close();
            _closed = true;
        }

        private List<CNCSegment> ConvertFileLine(string line, int lineNo, bool lastline)
        {
            try
            {
                if ((line.Length == 0 || line[0] == ';'))
                    return new List<CNCSegment>(); 
                Gnode.Gnode gnode = _gnodeFactory.CreateGnode(line);
                gnode.Line = (uint)lineNo;

                _gnodeBuffer.Add(lineNo, gnode);

                if (gnode.Code != -1)
                {
                    List<CNCSegment> list = _converter.ParseGnodeToSegment(gnode);

                    if (list != null)
                    {
                        // Set end velocity to 0 of last motion (Using Last to cover G12 case where it returns a list of multiple motions using the same involved axes)
                        CNCSegment currentMotion = list.FirstOrDefault(s => s.isMotion); // Get current motion segment (if exists)
                        CNCSegment lastMotion = _segmentBuffer.LastOrDefault(s => s.isMotion); // Pull last movement off buffer
                        CNCSegment penultimateMotion = _segmentBuffer.Where(s => s.isMotion).Reverse().Skip(1).Take(1).SingleOrDefault(); // Pull last movement off buffer

                        // Involved Axis conditions
                        bool notSameInvolvedAxes = false;
                        if (currentMotion != null && lastMotion != null)
                        {
                            notSameInvolvedAxes = !(currentMotion.InvolvedAxes.All(lastMotion.InvolvedAxes.Contains)) || (currentMotion.InvolvedAxes.Count != lastMotion.InvolvedAxes.Count);
                        }

                        // Check if end velocity = 0 is needed
                        if (lastMotion != null && (notSameInvolvedAxes || list.Any(s => s.isMotionBlocking)))
                        {
                            lastMotion.EndVelocity = 0;
                        }

                        if (currentMotion != null && lastline)
                        {
                            currentMotion.EndVelocity = 0;
                        }

                        list.ForEach(s =>
                        {
                            s.GcodeSource = $"line {lineNo}: {gnode}";
                            s.GcodeLine = lineNo;
                        }); //Tag segment with current gcode line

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

        public void Serialize(string filename)
        {
            lock(_segmentBuffer)
            {
                File.WriteAllText(filename, JsonConvert.SerializeObject(_gnodeBuffer[LastProcessedGcodeLine], new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                }));
            }
        }
    }
}