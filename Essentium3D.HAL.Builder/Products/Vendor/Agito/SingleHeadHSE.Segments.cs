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
            FillBuffer();
            Logger.WriteLine($"After Preload Buffer size: {Controller0.CNCA.FreeSpace}, number of Remaining Segments = {_segmentList.Count}");
            Controller0.CNCA.Start();
        }

        public void RestartCNC(int segment= -1)
        {
            IsPrintPaused = false;
            // File Conversion
            AgitoConverter converter = new AgitoConverter(ToolHeads.ToList<IToolHeadConvertable>(), CNCParameters);
            string FileToProcess = string.Empty;
            FileToProcess = Path.Combine(FileDirectory, FileName);
            _segmentList = converter.CreateInitialConfigurations();
            _segmentList.AddRange(converter.GetInitialESync());
            _segmentList.AddRange(converter.ConvertFileSync(FileToProcess));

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
                //TODO: Move Constants to AgitoParameters
                List<CNCSegment> subSegments = new List<CNCSegment>();
                int freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                int nextMemory = _segmentList.First().Parameters.Count + +AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                while (freeMemory > nextMemory && _segmentList.Any())
                {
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
                        Controller0.CNCA.PushMultipleSegments(subSegments,AgitoParameters.DisableBulkSegments);
                        subSegments.Clear();
                    }
                    if (_segmentList.Any())
                        nextMemory = _segmentList.First().Parameters.Count + AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE; //Segment_ID + Type + Parameters + Segment_ID
                    freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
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
                //AxesPrintPositions.Enqueue(t.Extruder.Position);
                //Logger.WriteLine($"PUSH: {t.ID} XPos: {t.X.Position}");
                //Logger.WriteLine($"PUSH: {t.ID} YPos: {t.Y.Position}");
                //Logger.WriteLine($"PUSH: {t.ID} EPos: {t.Extruder.Position}");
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
                //Logger.WriteLine($"POP: {t.ID} XPos: {t.X.Position}");
                //Logger.WriteLine($"POP: {t.ID} YPos: {t.Y.Position}");
                //Logger.WriteLine($"POP: {t.ID} EPos: {t.Extruder.Position}");
                var xPos = AxesPrintPositions.Dequeue();
                var yPos = AxesPrintPositions.Dequeue();
                var hSet = AxesPrintPositions.Dequeue();
                Controller0.SetRegister<int>(t.Heater.Reg_TemperatureReference.ToString(), (int)(hSet * AuxiliaryConstants.C_TO_milliC_MULTIPLIER));
                //var starttime = DateTime.Now.Ticks;
                SpinWait.SpinUntil(() => IsHeaterAtTemp(5, t.getId()), 60 * 1000);
                //while (IsHeaterAtTemp(5, t.getId())! && (new TimeSpan(DateTime.Now.Ticks - starttime) < timeoutTimeSpan))
                //    Thread.Sleep(10);

                t.X.MoveAbsolute(xPos, XYSpeed);
                t.Y.MoveAbsolute(yPos, XYSpeed);
                //starttime = DateTime.Now.Ticks;
                //timeoutTimeSpan = new TimeSpan(0, 0, 0, 60, 0);
                //while ((t.X.IsInMotion || t.Y.IsInMotion) && (new TimeSpan(DateTime.Now.Ticks - starttime) < timeoutTimeSpan))
                    //Thread.Sleep(10);
                SpinWait.SpinUntil(() => !(t.X.IsInMotion || t.Y.IsInMotion), 60 * 1000);
            }

            // Do Z motion last
            Z1.MoveAbsolute(AxesPrintPositions.Dequeue(), ZSpeed);
            SpinWait.SpinUntil(() => !Z1.IsInMotion, 60 * 1000);
        }
    }
}
