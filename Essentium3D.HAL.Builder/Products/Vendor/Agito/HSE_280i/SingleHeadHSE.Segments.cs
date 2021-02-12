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
        private GcodeSegmentStreamer _gcodeSegmentStreamer;

        public virtual void StartCNC()
        {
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

        public void StopCNC()
        {
            Controller0.CNCA.StopCNC();
        }

        public void PauseCNC()
        {
            Controller0.CNCA.Pause();
        }

        public void ResumeCNC()
        {
            Controller0.CNCA.Resume();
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
