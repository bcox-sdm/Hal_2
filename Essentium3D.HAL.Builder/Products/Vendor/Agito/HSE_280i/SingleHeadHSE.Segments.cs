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
//using Essentium3D.Gnode;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class SingleHeadHSE
    {
        // used to save print state
        private readonly Queue<double> _axesPrintPositions = new Queue<double>();
        private GcodeSegmentStreamer _gcodeSegmentStreamer;

        public virtual void StartCNC()
        {
            IsPrintPaused = false;
            // File Conversion
            Logger.WriteLine("Converting Gcode...");
            string fileToProcess = Path.Combine(FileDirectory, FileName);
            _gcodeSegmentStreamer = new GcodeSegmentStreamer(fileToProcess, _toolHeads.ToList<IToolHeadConvertable>(), CNCParameters, MachineParameters, ProductParameters.StreamBufferSize ?? 50);

            // Buffer Preparation
            Controller0.CNCA.Clear();
            Controller0.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            _toolHeads.ForEach(t => t._extruder.Enable());
            Logger.WriteLine($"Initial Buffer size: {Controller0.CNCA.FreeSpace}, number of GCodeLines = {_gcodeSegmentStreamer.TotalGcodeLines}");
            _gcodeTotal = _gcodeSegmentStreamer.TotalGcodeLines;

            Logger.WriteLine($"Downloading Segments...");
            FillBuffer(ProductParameters.ComputerBufferSize);
            Logger.WriteLine($"After Preload Buffer size: {Controller0.CNCA.FreeSpace}, number of Remaining Lines = {_gcodeSegmentStreamer.TotalGcodeLines - _gcodeSegmentStreamer.LastProcessedGcodeLine}");
            _toolHeads.ForEach(t => t._extruder.ResetJamCounter());
            Controller0.CNCA.Start();
            Controller0.CNCA.Unpause();
        }

        public virtual void RestartCNC()
        {
            PopPrintState();
            PauseCNC();

            IsPrintPaused = false;

            //string fileToProcess = Path.Combine(FileDirectory, FileName);
            //CNCSegment lastMovingSegment = null;

            //ConversionState savedState = ConversionState.Instance;

            //AgitoConverter converter = new AgitoConverter(_toolHeads.ToList<IToolHeadConvertable>(), CNCParameters, MachineParameters);

            //int lastMotionSegmentId = Controller0.CNCA.InMotionId;
            //// count lines since we won't be able to estimate progress via segments
            //using (StreamReader reader = new StreamReader(File.Open(fileToProcess, FileMode.Open, FileAccess.Read, FileShare.Read)))
            //{
            //    int tempLine = 0;
            //    int segmentCounter = 6;
            //    string line;
            //    GnodeFactory gnodeFactory = new GnodeFactory();
            //    while ((line = reader.ReadLine()) != null)
            //    {
            //        tempLine += 1;
            //        if (tempLine >= _gcodeSegmentStreamer.SegmentToGcodeLine(lastMotionSegmentId) - 10)
            //        {
            //            Gnode.Gnode gnode = gnodeFactory.CreateGnode(line);
            //            if (gnode.Code != -1)
            //            {
            //                List<CNCSegment> list = converter.ParseGnodeToSegment(gnode);
            //                if (list != null)
            //                {
            //                    segmentCounter += list.Count;
            //                    if (segmentCounter >= lastMotionSegmentId)
            //                    {
            //                        lastMovingSegment = list.LastOrDefault(s => s.isMotion);
            //                        break;
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}

            //ConversionState.Instance = savedState;

            // Buffer Preparation (without clear)
            Controller0.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            _toolHeads.ForEach(t => t._extruder.Enable());
            _toolHeads.ForEach(t => t._extruder.ResetJamCounter());
            Controller0.CNCA.Start();

            //if (lastMovingSegment != null)
            //{
            //    foreach (AgitoToolhead t in _toolHeads)
            //    {
            //        if ((lastMovingSegment.InvolvedAxes.Contains(t._x.PortId) ||
            //             lastMovingSegment.InvolvedAxes.Contains(t._y.PortId) ||
            //             lastMovingSegment.InvolvedAxes.Contains(t._extruder.PortId))
            //            &&
            //            (lastMovingSegment.Type == SegmentType.T1_LinearMotion ||
            //             lastMovingSegment.Type == SegmentType.T2_ArcMotion ||
            //             lastMovingSegment.Type == SegmentType.T3_HelixMotion ||
            //             lastMovingSegment.Type == SegmentType.T9_WriteToArray))
            //        {
            //            t._extruder.PopRegisters();
            //        }
            //        else
            //        {
            //            t._extruder.PopRegisters(false);
            //        }
            //    }
            //}

            foreach (AgitoToolhead t in _toolHeads)
            {
                t._extruder.PopRegisters(usePTP: false);
            }

            Thread.Sleep(200);

            UnPauseCNC();
        }

        public void StopCNC()
        {
            EnableDynamicJogLimits = true;
            Controller0.CNCA.StopCNC();
        }

        public void AbortCNC()
        {
            EnableDynamicJogLimits = true;
            Controller0.CNCA.Abort();
        }

        public void PauseCNC()
        {
            EnableDynamicJogLimits = true;
            Controller0.CNCA.Pause();
        }

        public void UnPauseCNC()
        {
            EnableDynamicJogLimits = false;
            Controller0.CNCA.Unpause();
        }

        public void DoStepCNC()
        {
            Controller0.CNCA.DoStep();
        }

        /// <summary>
        /// Fills buffer at maximum. Returns true if there are missing Gcodes to send.
        /// </summary>
        public bool FillBuffer(int initialLoadCount = 0)
        {
            if (_gcodeSegmentStreamer.SegmentAvailable())
            {
                try
                {
                    int counter = 0;
                    //TODO: Move Constants to AgitoParameters
                    List<CNCSegment> subSegments = new List<CNCSegment>();
                    int freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                    int nextMemory = _gcodeSegmentStreamer.PeekBuffer().Parameters.Count + +AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                    int initialFreeMemory = initialLoadCount > 0 ? freeMemory : 0;

                    initialLoadCount = Math.Min(initialLoadCount, initialFreeMemory);

                    while (freeMemory > (initialFreeMemory - initialLoadCount + nextMemory) && _gcodeSegmentStreamer.SegmentAvailable())
                    {
                        if (IsAborted || IsPrintPaused)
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
            }

            return _gcodeSegmentStreamer.SegmentAvailable();
        }

        public void PushPrintState()
        {
            //Clear queue so we're the only print state saved
            _axesPrintPositions.Clear();

            // Save toolhead position
            foreach (AgitoToolhead t in _toolHeads)
            {
                _axesPrintPositions.Enqueue(t.X.Position);
                _axesPrintPositions.Enqueue(t.Y.Position);
                _axesPrintPositions.Enqueue(GetHeaterSetPoint(t.getId()));
                t._extruder.PushRegisters();
                Logger.WriteLine($"Saved {t.ID}: X{t.X.Position} Y{t.Y.Position} Z{Z1.Position} H{GetHeaterSetPoint(t.getId())}");
            }

            // Save bed position
            _axesPrintPositions.Enqueue(Z1.Position);
        }

        public void PopPrintState()
        {
            // Do XY motions first
            foreach (AgitoToolhead t in _toolHeads)
            {
                double xPos = _axesPrintPositions.Dequeue();
                double yPos = _axesPrintPositions.Dequeue();
                double hSet = _axesPrintPositions.Dequeue();

                // Heat up
                t._heater.Enable();
                t._heater.SetTemp(hSet);

                // Move
                t.X.MoveAbsolute(xPos, XYSpeed);
                t.Y.MoveAbsolute(yPos, XYSpeed);

                Logger.WriteLine($"Restored {t.ID}: X{xPos} Y{yPos} H{hSet}");
            }

            // Wait for everything
            foreach (AgitoToolhead t in _toolHeads)
            {
                SpinWait.SpinUntil(() => !t.IsInMotion, 60 * 1000);
                SpinWait.SpinUntil(() => IsHeaterAtTemp(5, t.getId(), ProductParameters.WaitForCooldownOnResume), 60 * 1000);
            }

            // Do Z motion last
            Z1.MoveAbsolute(_axesPrintPositions.Dequeue(), ZSpeed);
            SpinWait.SpinUntil(() => !Z1.IsInMotion, 60 * 1000);
        }

        public void ResetProgress()
        {
            _gcodeTotal = 0;
        }

        public void CloseGCodeStream()
        {
            _gcodeSegmentStreamer?.Close();
        }
    }
}
