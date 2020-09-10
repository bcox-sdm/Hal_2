using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.GnodeToCNCSegments.Factory;
using Essentium3D.Agito.GnodeToCNCSegments.Interfaces;
using Essentium3D.Agito.Segments;
using Essentium3D.Agito.Segments.GnodeToSegments.Segment;
using Essentium3D.Gnode;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace Essentium3D.Agito.GnodeToCNCSegments
{
    public class AgitoConverter
    {


        List<IToolHeadConvertable> ToolHeads { get; }
        public int ComputerBufferSize { get; set; } = 10000;

        public AgitoConverter(List<IToolHeadConvertable> toolHeads)
        {
            ToolHeads = toolHeads;
        }

        /// <summary>
        /// Creates the Agito CNC Segment list of initial parameters loaded from Configuration file.
        /// </summary>
        /// <returns></returns>
        public List<CNCSegment> CreateInitialConfigurations(InitialCncValuesConfiguration InitialCncConfiguration)
        {


            List<CNCSegment> configuration = new List<CNCSegment>();
            IAxisConvertable axis = ToolHeads[0].getX();
            T5SetVectorParams vectorConfiguration = new T5SetVectorParams((int)InitialCncConfiguration.SpeedPercent,
                                                                        axis.ConvertToCounts(InitialCncConfiguration.MaxAcceleration),
                                                                        axis.ConvertToCounts((int)InitialCncConfiguration.MaxDeceleration),
                                                                        (int)InitialCncConfiguration.Jerk);
            configuration.Add(vectorConfiguration.GetSegment());
            /*
            T6SetCornerParams cornerConfiguration = new T6SetCornerParams(InitialCncConfiguration.Corner.Type, (int)InitialCncConfiguration.Corner.RadiusMethod, (int)InitialCncConfiguration.Corner.RadiusOnError, InitialCncConfiguration.Corner.AxisAcceleration, InitialCncConfiguration.Corner.MinimalAngle, (int)InitialCncConfiguration.Corner.LimitType);
            configuration.Add(cornerConfiguration.GetSegment());

            */
            List<AxisMove> auxMoves = new List<AxisMove>();
            
            foreach (IToolHeadConvertable toolHead in ToolHeads)
            {
                axis = toolHead.getX();
                auxMoves.Add(new AxisMove() { Port = axis.PortId, MaxAcceleration = axis.ConvertToCounts(axis.JumpVelocity) });
                axis = toolHead.getY();
                auxMoves.Add(new AxisMove() { Port = axis.PortId, MaxAcceleration = axis.ConvertToCounts(axis.JumpVelocity) });
                if(toolHead.getId() == 0)
                {
                    axis = toolHead.getZ();
                    auxMoves.Add(new AxisMove() { Port = axis.PortId, MaxAcceleration = axis.ConvertToCounts(axis.JumpVelocity) });
                }
            }

            

            T15SetMaximalVelocityJumpParams maximalVelocityConfiguration = new T15SetMaximalVelocityJumpParams(auxMoves, VelocityJumpMode.ApplyJumpMode);
            configuration.Add(maximalVelocityConfiguration.GetSegment());
            
            auxMoves.Clear();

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

        /// <summary>
        /// Convert a sequence of <paramref name="nodes"/> to a list of Agito CNC segments
        /// </summary>
        /// <param name="nodes"> Gnode list</param>
        /// <returns></returns>
        private List<CNCSegment> ParseGnodeToSegment(List<Gnode.Gnode> nodes, List<IToolHeadConvertable> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            foreach (Gnode.Gnode node in nodes)
            {
                IGnodeConverter converter = GNodeCommandConverterFactory.Instance.Create(node, toolHeads);
                List<CNCSegment> segment = converter != null ? converter.Parse() : null;
                if (segment != null)
                {
                    result.AddRange(segment);
                }
            }
            return result;
        }


        /// <summary>
        /// Convert a sequence of <paramref name="nodes"/> to a list of Agito CNC segments
        /// </summary>
        /// <param name="node"> Gnode, Essentium structure that represents a line of gcode </param>
        /// <returns></returns>
        private List<CNCSegment> ParseGnodeToSegment(Gnode.Gnode node)
        {
            IGnodeConverter converter = GNodeCommandConverterFactory.Instance.Create(node, this.ToolHeads);
            return converter != null ? converter.Parse() : null;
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
                            if (list == null)
                            {
                            }
                            else
                            {
                                list.ForEach(s => s.GcodeSource = $"line {lineNo}: {gnode}");
                                window.AddRange(list);
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Error in Segment Conversion on line:{line} \n Base Error{ex}");
                    }
                }
            }
            return window;
        }
    }
}
