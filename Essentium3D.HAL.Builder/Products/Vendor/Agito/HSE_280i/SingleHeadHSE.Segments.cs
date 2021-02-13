using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class SingleHeadHSE
    {
        // used to save print state
        private Queue<double> AxesPrintPositions = new Queue<double>();
        private GcodeSegmentStreamer _gcodeSegmentStreamer;

        public virtual void StartCNC()
        {
            IsPrintPaused = false;
            // File Conversion
            Logger.WriteLine("Converting Gcode...");
            string FileToProcess = Path.Combine(FileDirectory, FileName);
            _gcodeSegmentStreamer = new GcodeSegmentStreamer(FileToProcess, _toolHeads.ToList<IToolHeadConvertable>(), CNCParameters, ProductParameters.StreamBufferSize ?? 50);

            // Buffer Preparation
            Controller0.CNCA.Clear();
            Controller0.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            Logger.WriteLine($"Initial Buffer size: {Controller0.CNCA.FreeSpace}, number of GCodeLines = {_gcodeSegmentStreamer.TotalGcodeLines}");
            _gcodeTotal = _gcodeSegmentStreamer.TotalGcodeLines;
            
            Logger.WriteLine($"Downloading Segments...");
            InitialFillBuffer(ProductParameters.ComputerBufferSize);
            Logger.WriteLine($"After Preload Buffer size: {Controller0.CNCA.FreeSpace}, number of Remaining Lines = {_gcodeSegmentStreamer.TotalGcodeLines - _gcodeSegmentStreamer.LastProcessedGcodeLine}");
            Controller0.CNCA.Start();
        }

        public void RestartCNC(int segment= -1)
        {
            PopPrintState();
            PauseCNC();

            IsPrintPaused = false;
            // File Conversion
            AgitoConverter converter = new AgitoConverter(_toolHeads.ToList<IToolHeadConvertable>(), CNCParameters);
            string FileToProcess = string.Empty;
            FileToProcess = Path.Combine(FileDirectory, FileName);
            _segmentList = converter.CreateInitialConfigurations();
            _segmentList.AddRange(converter.GetInitialESync());
            _segmentList.AddRange(converter.ConvertFileSync(FileToProcess));

            CNCSegment lastMovingSegment = _segmentList[Controller0.CNCA.InMotionId];

            // Buffer Preparation (without clear)
            Controller0.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            Logger.WriteLine($"Initial Buffer size: {Controller0.CNCA.FreeSpace}, number of Segments = {_segmentList.Count}");
            _segmentTotal = _segmentList.Count;

            // Remove already buffered segments, or manually specified ones
            int lastBufferedSegment = segment >= 0 ? segment : Controller0.CNCA.LastUsedId;
            Logger.WriteLine($"Last buffered segment: {lastBufferedSegment}");
            _segmentList.RemoveRange(0, lastBufferedSegment);

            string fullFileName = FileToProcess + "_DEBUG.txt";
            File.Delete(fullFileName);
            using (StreamWriter w = File.AppendText(fullFileName))
            {
                w.WriteLine(SegmentsUserProgram.ConvertToUserProgram(_segmentList), 0);
            }
            FillBuffer();
            Logger.WriteLine($"After Preload Buffer size: {Controller0.CNCA.FreeSpace}, number of Remaining Segments = {_segmentList.Count}");
            Controller0.CNCA.Start();

            foreach (AgitoToolhead t in _toolHeads)
            {
                if ((lastMovingSegment.InvolvedAxes.Contains(t._x.PortId) ||
                    lastMovingSegment.InvolvedAxes.Contains(t._y.PortId) ||
                    lastMovingSegment.InvolvedAxes.Contains(t._extruder.PortId))
                    &&
                    (lastMovingSegment.Type == SegmentType.T1_LinearMotion ||
                    lastMovingSegment.Type == SegmentType.T2_ArcMotion ||
                    lastMovingSegment.Type == SegmentType.T3_HelixMotion ||
                    lastMovingSegment.Type == SegmentType.T9_WriteToArray))
                {
                    t._extruder.PopRegisters();
                }
                else
                {
                    t._extruder.PopRegisters(false);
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
        public bool InitialFillBuffer(int initial_load = 20000)
        {
            if (_gcodeSegmentStreamer.SegmentAvailable())
            {
                //StopRefreshData();
                try
                {
                    int counter = 0;
                    //TODO: Move Constants to AgitoParameters
                    List<CNCSegment> subSegments = new List<CNCSegment>();
                    int freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                    int nextMemory = _gcodeSegmentStreamer.PeekBuffer().Parameters.Count + +AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                    int initialFreeMemory = freeMemory;
                    while (freeMemory > (initialFreeMemory - initial_load + nextMemory) && _gcodeSegmentStreamer.SegmentAvailable())
                    {
                        if (IsAborted)
                            break;
                        int usedMemory = 0;
                        while (usedMemory < (freeMemory - nextMemory) &&
                               ((usedMemory + nextMemory) < AuxiliaryConstants.BULK_MESSAGE_LIMIT) &&
                               _gcodeSegmentStreamer.SegmentAvailable())
                        {
                            CNCSegment seg = _gcodeSegmentStreamer.GetSegment();
                            subSegments.Add(seg);
                            usedMemory += seg.Parameters.Count + AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                            if (_gcodeSegmentStreamer.SegmentAvailable())
                                nextMemory = _gcodeSegmentStreamer.PeekBuffer().Parameters.Count +
                                             AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                        }

                        if (subSegments.Count > 0)
                        {
                            Controller0.CNCA.PushMultipleSegments(subSegments, AgitoParameters.DisableBulkSegments);
                            subSegments.Clear();
                        }

                        if (_gcodeSegmentStreamer.SegmentAvailable())
                            nextMemory = _gcodeSegmentStreamer.PeekBuffer().Parameters.Count +
                                         AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE; //Segment_ID + Type + Parameters + Segment_ID
                        freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                        if (counter++ > 100)
                        {
                            counter = 0;
                            Logger.WriteLine(
                                $"Buffer Free Memory: {freeMemory}, Remaining GCode Lines:{_gcodeSegmentStreamer.TotalGcodeLines - _gcodeSegmentStreamer.LastProcessedGcodeLine}");
                        }
                        Thread.Sleep(5);
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteLine($"Error downloading segments: \n{ex.Message}");
                }
                finally
                {
                    //StartRefreshData();
                }
            }

            return _gcodeSegmentStreamer.SegmentAvailable();
        }

        public void PushPrintState()
        {
            // Save toolhead position
            foreach (AgitoToolhead t in _toolHeads)
            {
                AxesPrintPositions.Enqueue(t.X.Position);
                AxesPrintPositions.Enqueue(t.Y.Position);
                AxesPrintPositions.Enqueue(GetHeaterSetPoint(t.getId()));
                t._extruder.PushRegisters();
            }

            // Save bed position
            AxesPrintPositions.Enqueue(Z1.Position);
        }

        public void PopPrintState()
        {
            // Do XY motions first
            foreach (AgitoToolhead t in _toolHeads)
            {
                double xPos = AxesPrintPositions.Dequeue();
                double yPos = AxesPrintPositions.Dequeue();
                double hSet = AxesPrintPositions.Dequeue();

                // Heat up
                t._heater.SetTemp(hSet);

                // Move
                t.X.MoveAbsolute(xPos, XYSpeed);
                t.Y.MoveAbsolute(yPos, XYSpeed);
            }

            // Wait for everything
            foreach (AgitoToolhead t in _toolHeads)
            {
                SpinWait.SpinUntil(() => !t.IsInMotion, 60 * 1000);
                SpinWait.SpinUntil(() => IsHeaterAtTemp(5, t.getId()), 60 * 1000);
            }

            // Do Z motion last
            Z1.MoveAbsolute(AxesPrintPositions.Dequeue(), ZSpeed);
            SpinWait.SpinUntil(() => !Z1.IsInMotion, 60 * 1000);
        }

        public void ResetProgress()
        {
            _segmentTotal = 0;
        }

        /// <summary>
        /// Fills buffer at maximum. Returns true if there are missing Gcodes to send.
        /// </summary>
        public bool FillBuffer()
        {
            if (_gcodeSegmentStreamer.SegmentAvailable())
            {
                //StopRefreshData();
                try
                {
                    int counter = 0;
                    //TODO: Move Constants to AgitoParameters
                    List<CNCSegment> subSegments = new List<CNCSegment>();
                    int freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                    int nextMemory = _gcodeSegmentStreamer.PeekBuffer().Parameters.Count + +AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                    while (freeMemory > nextMemory && _gcodeSegmentStreamer.SegmentAvailable())
                    {
                        if (IsAborted)
                            break;
                        int usedMemory = 0;
                        while (usedMemory < (freeMemory - nextMemory) &&
                               ((usedMemory + nextMemory) < AuxiliaryConstants.BULK_MESSAGE_LIMIT) &&
                               _gcodeSegmentStreamer.SegmentAvailable())
                        {
                            CNCSegment seg = _gcodeSegmentStreamer.GetSegment();
                            subSegments.Add(seg);
                            usedMemory += seg.Parameters.Count + AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                            if (_gcodeSegmentStreamer.SegmentAvailable())
                                nextMemory = _gcodeSegmentStreamer.PeekBuffer().Parameters.Count +
                                             AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                        }

                        if (subSegments.Count > 0)
                        {
                            Controller0.CNCA.PushMultipleSegments(subSegments, AgitoParameters.DisableBulkSegments);
                            subSegments.Clear();
                        }

                        if (_gcodeSegmentStreamer.SegmentAvailable())
                            nextMemory = _gcodeSegmentStreamer.PeekBuffer().Parameters.Count +
                                         AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE; //Segment_ID + Type + Parameters + Segment_ID
                        freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                        if (counter++ > 100)
                        {
                            counter = 0;
                            Logger.WriteLine(
                                $"Buffer Free Memory: {freeMemory}, Remaining GCode Lines:{_gcodeSegmentStreamer.TotalGcodeLines - _gcodeSegmentStreamer.LastProcessedGcodeLine}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteLine($"Error downloading segments: \n{ex.Message}");
                }
                finally
                {
                    //StartRefreshData();
                }
            }

            return _gcodeSegmentStreamer.SegmentAvailable();
        }

        public void CloseGCodeStream()
        {
            _gcodeSegmentStreamer.Close();
        }
    }
}
