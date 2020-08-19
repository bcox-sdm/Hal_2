using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.Segments;
using Essentium3D.Agito.Segments.GnodeToSegments.Segment;
using Essentium3D.Gnode;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class SingleHeadHSE
    {

        private bool _start = false;
        private bool _endFile = false;

        #region Agito Segment Conversion Methods  
        /// <summary>
        /// Convert a sequence of <paramref name="nodes"/> to a list of Agito CNC segments
        /// </summary>
        /// <param name="nodes"> Gnode list</param>
        /// <returns></returns>
        public List<CNCSegment> ParseGnodeToSegment(List<Gnode.Gnode> nodes)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            foreach (Gnode.Gnode node in nodes)
            {
                IGnodeConverter converter = GNodeCommandConverterFactory.Instance.Create(node, this);
                List<CNCSegment> segment = converter != null ? converter.Parse() : null;
                if (segment != null)
                {
                    result.AddRange(segment);
                }
            }
            return result;
        }

        /// <summary>
        /// Creates the Agito CNC Segment list of initial parameters loaded from Configuration file.
        /// </summary>
        /// <returns></returns>
        public List<CNCSegment> InitialConfigurationSegments()
        {
            List<CNCSegment> configuration = new List<CNCSegment>();
            T5SetVectorParams velConfiguration = new T5SetVectorParams((int)InitialCncConfiguration.SpeedPercent,
                                                                        ToolHeads[0].X.ConvertToCounts(InitialCncConfiguration.MaxAcceleration),
                                                                        ToolHeads[0].X.ConvertToCounts((int)InitialCncConfiguration.MaxDeceleration), 
                                                                        (int)InitialCncConfiguration.Jerk);
            configuration.Add(velConfiguration.GetSegment());

            T6SetCornerParams cornerConfiguration = new T6SetCornerParams(InitialCncConfiguration.Corner.Type, (int)InitialCncConfiguration.Corner.RadiusMethod, (int)InitialCncConfiguration.Corner.RadiusOnError, InitialCncConfiguration.Corner.AxisAcceleration, InitialCncConfiguration.Corner.MinimalAngle, (int)InitialCncConfiguration.Corner.LimitType);
            configuration.Add(cornerConfiguration.GetSegment());


            List<AxisMove> auxMoves = new List<AxisMove>();
            foreach (InitialConfigurationAxisValue value in InitialCncConfiguration.ToolHeads[0].JumpVelocities)
            {
                auxMoves.Add(new AxisMove() { Port = (ToolHeads[0] as ToolHead).GetAxisByKey(value.Axis[0]).PortId, TargetPosition = (int)value.Value });
            }

            //T15SetMaximalVelocityJumpParams maximalVelocityConfiguration = new T15SetMaximalVelocityJumpParams(auxMoves, VelocityJumpMode.ApplyJumpMode);
            //configuration.Add(maximalVelocityConfiguration.GetSegment());

            auxMoves.Clear();
            foreach (InitialConfigurationAxisValue value in InitialCncConfiguration.ToolHeads[(int)HSE_ToolHeadID.T0].MaxAxisAcceleration)
            {
                auxMoves.Add(new AxisMove() { Port = (ToolHeads[0] as ToolHead).GetAxisByKey(value.Axis[0]).PortId, MaxAcceleration = (int)value.Value });
            }

            T16SetAxesMaximalAccelerations maximalAccelerationsConfiguration = new T16SetAxesMaximalAccelerations(auxMoves);
            configuration.Add(maximalAccelerationsConfiguration.GetSegment());

            return configuration;
        }

        /// <summary>
        /// Convert a sequence of <paramref name="nodes"/> to a list of Agito CNC segments
        /// </summary>
        /// <param name="node"> Gnode, Essentium structure that represents a line of gcode </param>
        /// <returns></returns>
        public List<CNCSegment> ParseGnodeToSegment(Gnode.Gnode node)
        {
            IGnodeConverter converter = GNodeCommandConverterFactory.Instance.Create(node, this);
            return converter != null ? converter.Parse() : null;
        }

        #endregion


        private async Task QueueSegments(ISourceBlock<IEnumerable<CNCSegment>> source)
        {
            int freeMemory = Controller0.CNCA.FreeSpace;
            //#if DEBUG
            //            freeMemory = 4;
            //#endif

            while (await source.OutputAvailableAsync())
            {
                freeMemory = Controller0.CNCA.FreeSpace;
                var data = await source.ReceiveAsync();
                List<CNCSegment> auxProcess = data.ToList();
                try
                {
                    while (auxProcess.Any())
                    {

                        if (freeMemory > 256)
                        {
                            freeMemory = 128;
                        }
                        else
                        {
                            if (!_start)
                            {
                                StartCNC();
                                _start = true;
                            }
                            freeMemory = 0;
                        }

                        int speceNeeded = 0;
                        var segmentsNew = auxProcess.TakeWhile(x => (speceNeeded = speceNeeded + x.Parameters.Count + 3) < (freeMemory - 64)).ToList();
                        //var segmentsNew = auxProcess.TakeWhile(x => (speceNeeded = speceNeeded + 1) < freeMemory).ToList();

                        if (segmentsNew.Count == 0)
                        {
                            await Task.Delay(10000);
                        }


                        auxProcess.RemoveRange(0, segmentsNew.Count);
                        if (segmentsNew.Any())
                        {
                            //Logger.WriteLine("send package");
                            Controller0.CNCA.PushMultipleSegments(segmentsNew);


                            //#if DEBUG
                            //                            freeMemory = 4;
                            //#endif
                        }

                        await Task.Delay(100);
                        freeMemory = Controller0.CNCA.FreeSpace;
                    }
                }
                catch (Exception ex)
                { }
            }
            if (_endFile && !_start)
            {
                StartCNC();
                _start = true;
            }
        }

        private async Task ReadFile(ITargetBlock<IEnumerable<CNCSegment>> target, string file)
        {
            List<CNCSegment> window = new List<CNCSegment>();

            window.AddRange(InitialConfigurationSegments());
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
                                if (window.Count > InitialCncConfiguration.ComputerBufferSize)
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
            _endFile = true;
            if (window.Any())
            {
                await target.SendAsync(window);
            }
            target.Complete();

        }

        public void StartCNC()
        {
            string FileToProcess = string.Empty;
            FileToProcess = FileDirectory.ToString() + FileName.ToString();
            var segmentList = ConvertFileSync(FileToProcess);
            Controller0.CNCA.Clear();
            Controller0.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            Logger.WriteLine($"Initial Buffer size: {Controller0.CNCA.FreeSpace}, number of Segments = {segmentList.Count}");
            int[] initialPositions = Controller0.CNCA.PushInitialPosition();
            string fullFileName = FileToProcess + ".txt";
            File.Delete(fullFileName);
            using (StreamWriter w = File.AppendText(fullFileName))
            {
                w.WriteLine("ID: 1");
                w.WriteLine(CNCSegmentTypes.Get_T7_SetInitialPositions(Controller0.CNCA.GetPortIds(),
                                                                       initialPositions).ToUserProgram());
                w.WriteLine(UserProgram.ConvertToUserProgram(segmentList),2);
            }
            Process.Start("notepad.exe", fullFileName);
            PreloadBuffer(segmentList);
            Logger.WriteLine($"Final Buffer size after loading: {Controller0.CNCA.FreeSpace}, number of Segments = {segmentList.Count}");
            int i = 0;
            Controller0.CNCA.InvolvedAxes.ForEach(a => a.SetPosition(initialPositions[i++], true));
            Controller0.CNCA.Start();

            while (segmentList.Any())
            {
                var subSegments = new List<CNCSegment>();
                int freeMemory = Controller0.CNCA.FreeSpace - 100;
                int usedMemory = 0;
                int nextMemory = 1 + 1 + segmentList.First().Parameters.Count + 1; //Segment_ID + Type + Parameters + Segment_ID
                if (usedMemory > (freeMemory - nextMemory))
                    break;
                while (usedMemory < (freeMemory - nextMemory) && (subSegments.Count() <= 59) && segmentList.Any())
                {
                    subSegments.Add(segmentList.First());
                    usedMemory = 1 + 1 + segmentList.First().Parameters.Count + 1; //Segment_ID + Type + Parameters + Segment_ID
                    segmentList.RemoveAt(0); // Remove first element
                    if (segmentList.Any())
                        nextMemory = 1 + 1 + segmentList.First().Parameters.Count + 1; //Segment_ID + Type + Parameters + Segment_ID
                }
                Controller0.CNCA.PushMultipleSegments(subSegments,true);
            }

        }

        private void PreloadBuffer(List<CNCSegment> segmentList)
        {
            List<CNCSegment> subSegments = new List<CNCSegment>();
            int freeMemory = Controller0.CNCA.FreeSpace;
            while(freeMemory > 100 & segmentList.Any())
            {
                int usedMemory = 0;
                int nextMemory = 0;
                while (usedMemory < (freeMemory - nextMemory) && (subSegments.Count() <= 59) && segmentList.Any())
                {
                    subSegments.Add(segmentList.First());
                    usedMemory = 1 + 1 + segmentList.First().Parameters.Count + 1; //Segment_ID + Type + Parameters + Segment_ID
                    segmentList.RemoveAt(0); // Remove first element
                    if (segmentList.Any())
                        nextMemory = 1 + 1 + segmentList.First().Parameters.Count + 1; //Segment_ID + Type + Parameters + Segment_ID
                }
                //master.Timer_AllStat.Stop();
                Controller0.CNCA.PushMultipleSegments(subSegments, true);
                subSegments.Clear();
                freeMemory = Controller0.CNCA.FreeSpace;
            }
           
        }

        private List<CNCSegment> ConvertFileSync(string file)
        {

            List<CNCSegment> window = new List<CNCSegment>();

            window.AddRange(InitialConfigurationSegments());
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
