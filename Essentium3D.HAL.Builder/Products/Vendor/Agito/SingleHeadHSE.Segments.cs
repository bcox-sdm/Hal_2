using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler.Connection;
using Essentium3D.Agito.GnodeToCNCSegments;
using Essentium3D.Agito.Segments;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class SingleHeadHSE
    {
        // used to save print state
        private Queue<double> AxesPrintPositions = new Queue<double>();

        public virtual void StartCNC()
        {
            IsPrintPaused = false;
            // File Conversion
            AgitoConverter converter = new AgitoConverter(ToolHeads.ToList<IToolHeadConvertable>(),CNCParameters);
            string FileToProcess = string.Empty;
            FileToProcess =Path.Combine(FileDirectory, FileName);
            _segmentList = converter.CreateInitialConfigurations();
            _segmentList.AddRange(converter.GetInitialESync());
            _segmentList.AddRange(converter.ConvertFileSync(FileToProcess));

            // Buffer Preparation
            Controller0.CNCA.Clear();
            Controller0.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            Logger.WriteLine($"Initial Buffer size: {Controller0.CNCA.FreeSpace}, number of Segments = {_segmentList.Count}");
            SegmentTotal = _segmentList.Count;

            string fullFileName = FileToProcess + "_DEBUG.txt";
            File.Delete(fullFileName);
            using (StreamWriter w = File.AppendText(fullFileName))
            {
                w.WriteLine(UserProgram.ConvertToUserProgram(_segmentList),0);
            }
            Logger.WriteLine($"Downloading {_segmentList.Count} Segments...");
            FillBuffer();
            Logger.WriteLine($"After Preload Buffer size: {Controller0.CNCA.FreeSpace}, number of Remaining Segments = {_segmentList.Count}");
            Controller0.CNCA.Start();
        }

        public void RestartCNC(int segment= -1)
        {
            PopPrintState();
            PauseCNC();

            IsPrintPaused = false;
            // File Conversion
            AgitoConverter converter = new AgitoConverter(ToolHeads.ToList<IToolHeadConvertable>(), CNCParameters);
            string FileToProcess = string.Empty;
            FileToProcess = Path.Combine(FileDirectory, FileName);
            _segmentList = converter.CreateInitialConfigurations();
            _segmentList.AddRange(converter.GetInitialESync());
            _segmentList.AddRange(converter.ConvertFileSync(FileToProcess));

            var lastMovingSegment = _segmentList[Controller0.CNCA.InMotionId];

            // Buffer Preparation (without clear)
            Controller0.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            Logger.WriteLine($"Initial Buffer size: {Controller0.CNCA.FreeSpace}, number of Segments = {_segmentList.Count}");
            SegmentTotal = _segmentList.Count;

            // Remove already buffered segments, or manually specified ones
            int lastBufferedSegment = segment >= 0 ? segment : Controller0.CNCA.LastUsedId;
            Logger.WriteLine($"Last buffered segment: {lastBufferedSegment}");
            _segmentList.RemoveRange(0, lastBufferedSegment);

            string fullFileName = FileToProcess + "_DEBUG.txt";
            File.Delete(fullFileName);
            using (StreamWriter w = File.AppendText(fullFileName))
            {
                w.WriteLine(UserProgram.ConvertToUserProgram(_segmentList), 0);
            }
            FillBuffer();
            Logger.WriteLine($"After Preload Buffer size: {Controller0.CNCA.FreeSpace}, number of Remaining Segments = {_segmentList.Count}");
            Controller0.CNCA.Start();

            foreach (ToolHead t in ToolHeads)
            {
                if (lastMovingSegment.Type == SegmentType.T1_LinearMotion ||
                    lastMovingSegment.Type == SegmentType.T2_ArcMotion ||
                    lastMovingSegment.Type == SegmentType.T3_HelixMotion ||
                    lastMovingSegment.Type == SegmentType.T9_WriteToArray)
                {
                    t.Extruder.PopRegisters(true);
                }
                else
                {
                    t.Extruder.PopRegisters(false);
                }
            }

            Thread.Sleep(200);

            UnpauseCNC();
        }

        public void StopCNC()
        {
            Controller0.CNCA.StopCNC();
        }

        public void PauseCNC()
        {
            Controller0.CNCA.Pause();
        }

        public void UnpauseCNC()
        {
            Controller0.CNCA.Unpause();
        }

        public void DoStepCNC()
        {
            Controller0.CNCA.DoStep();
        }

        /// <summary>
        /// Fills buffer at maximum. Returns true if there are missing Gcodes to send.
        /// </summary>
        public bool FillBuffer()
        {
            if (_segmentList.Any())
            {
                StopRefreshData();
                try
                {
                    int counter = 0;
                    //TODO: Move Constants to AgitoParameters
                    List<CNCSegment> subSegments = new List<CNCSegment>();
                    int freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                    int nextMemory = _segmentList.First().Parameters.Count + +AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                    while (freeMemory > nextMemory && _segmentList.Any())
                    {
                        if (IsAborted)
                            break;
                        int usedMemory = 0;
                        while (usedMemory < (freeMemory - nextMemory) &&
                                ((usedMemory + nextMemory) < AuxiliaryConstants.BULK_MESSAGE_LIMIT) &&
                                _segmentList.Any())
                        {
                            subSegments.Add(_segmentList.First());
                            usedMemory += _segmentList.First().Parameters.Count + AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                            _segmentList.RemoveAt(0); // Remove first element
                            if (_segmentList.Any())
                                nextMemory = _segmentList.First().Parameters.Count + AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                        }
                        if (subSegments.Count > 0)
                        {
                            Controller0.CNCA.PushMultipleSegments(subSegments, AgitoParameters.DisableBulkSegments);
                            subSegments.Clear();
                        }
                        if (_segmentList.Any())
                            nextMemory = _segmentList.First().Parameters.Count + AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE; //Segment_ID + Type + Parameters + Segment_ID
                        freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                        if(counter++ > 100)
                        {
                            counter = 0;
                            Logger.WriteLine($"Buffer Free Memory: {freeMemory}, Remaining Segments:{_segmentList.Count()}");
                        }

                    }

                   
                }
                catch(Exception ex)
                {
                    Logger.WriteLine($"Error downloading segments: \n{ex.Message}");
                }
                finally
                {
                    StartRefreshData();
                }
                
            }
            return _segmentList.Any();
        }

        public void PushPrintState()
        {
            // Save toolhead position
            foreach (ToolHead t in ToolHeads)
            {
                AxesPrintPositions.Enqueue(t.X.Position);
                AxesPrintPositions.Enqueue(t.Y.Position);
                AxesPrintPositions.Enqueue(GetHeaterSetPoint(t.getId()));
                t.Extruder.PushRegisters();
            }

            // Save bed position
            AxesPrintPositions.Enqueue(Z1.Position);
        }

        public void PopPrintState()
        {
            // Do XY motions first
            foreach (ToolHead t in ToolHeads)
            {
                var xPos = AxesPrintPositions.Dequeue();
                var yPos = AxesPrintPositions.Dequeue();
                var hSet = AxesPrintPositions.Dequeue();

                // Heat up
                Controller0.SetRegister<int>(t.Heater.Reg_TemperatureReference.ToString(), (int)(hSet * AuxiliaryConstants.C_TO_milliC_MULTIPLIER));

                // Move
                t.X.MoveAbsolute(xPos, XYSpeed);
                t.Y.MoveAbsolute(yPos, XYSpeed);
            }

            // Wait for everything
            foreach (ToolHead t in ToolHeads)
            {
                SpinWait.SpinUntil(() => !(t.X.IsInMotion || t.Y.IsInMotion), 60 * 1000);
                SpinWait.SpinUntil(() => IsHeaterAtTemp(5, t.getId()), 60 * 1000);
            }

             // Do Z motion last
            Z1.MoveAbsolute(AxesPrintPositions.Dequeue(), ZSpeed);
            SpinWait.SpinUntil(() => !Z1.IsInMotion, 60 * 1000);
        }
    }
}
