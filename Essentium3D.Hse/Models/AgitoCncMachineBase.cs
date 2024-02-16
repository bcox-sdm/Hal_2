using Common.ErrorCodes;
using Common.Events;
using Common.GatedEvents;
using CommonNet6;
using CommonNet6.Settings;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Features;
using Essentium3D.Hse.Models.Gcode;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Support.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Logger = Essentium3D.Agito.Domain.Utilities.Logger;
using LogManager = NLog.LogManager;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// This is an CNC machine based on Agito Control System
    /// The machine is assumed to have toolheads
    /// </summary>
    public abstract class AgitoCncMachineBase : AgitoMachineBase, ICnc
    {
        #region Protected
        protected readonly Queue<double> _axesPrintPositions = new Queue<double>();
        protected GcodeSegmentStreamerBase _gcodeSegmentStreamer;
        protected int _gcodeTotal = 0;
        protected virtual double GetFeedRate()
        {
            return ConversionUtilities.PathCountsToUnits(Controller101.CNCA.DPosRef);
        }

        #endregion

        #region Toolheads
        /// <summary>
        /// Used to maintain state of the current toolhead to be used on routines
        /// </summary>
        public int ActiveToolHeadId { get; set; }
        /// <summary>
        /// Basic current toolhead intended only for base clases
        /// </summary>
        private IToolhead _activeToolHead => BasicToolHeads[ActiveToolHeadId];
        protected abstract List<IToolhead> BasicToolHeads { get; }

        #endregion

        #region ICnc

        public Dictionary<string, ICode> Codes { get; set; }
        public Dictionary<int, McodeBase> PeripheralMCode { get; set; } = new Dictionary<int, McodeBase>();
        public double Feedrate => GetFeedRate();
        /// <summary>
        /// Pause flag stored on controller registers. Used to control the end of pause and resume routines
        /// To check if CNC module is paused use isCNCPause, 
        /// </summary>
        public abstract bool IsPaused { get; set; }
        /// <summary>
        /// CNCStatus
        /// </summary>
        public ICncStatus CNCStatus { get; protected set; }
        /// <summary>
        /// Contains the initial CNC configuration that will be used to convert Gcode to Agito CNCSegments
        /// </summary>
        public CncSettingsCommon CncSettings { get; set; }
        public virtual string ConfigFilePath { get; }
        public string FileDirectory { get; set; }
        public string FileName { get; set; }
        public abstract double PrintProgress { get; }
        public abstract long PrintTotalLines { get; }
        public abstract long PrintCurrentLine { get; }
        public bool IsCnCRunning => Controller101.CNCA.CNC_FIFO_MotionStatus == CNCFIFOMotionStatus.IN_MOTION;
        public bool IsCNCPaused => Controller101.CNCA.IsPaused;
        public abstract bool StepMode { get; set; }
        public abstract int FeedrateOverride { get; set; }

        public void CloseGCodeStream()
        {
            _gcodeSegmentStreamer?.Close();
        }

        public virtual void AbortCNC()
        {
            Controller101.CNCA.Abort();
        }

        public virtual void StopCNC()
        {
            Controller101.CNCA.StopCNC();
        }

        public virtual void PauseCNC()
        {
            Controller101.CNCA.Pause();
        }

        public virtual void ResumeCNC()
        {
            Controller101.CNCA.Unpause();
        }

        public virtual void DoStepCNC()
        {
            Controller101.CNCA.DoStep();
        }

        public abstract void StartCNC();

        public abstract void RestartCNC();
        /// <summary>
        /// Fills buffer at maximum. Returns true if there are missing Gcodes to send.
        /// </summary>
        public virtual bool FillBuffer(int initialLoadCount = 0)
        {
            if (_gcodeSegmentStreamer.SegmentAvailable())
            {
                var logger = LogManager.GetCurrentClassLogger();
                try
                {
                    int counter = 0;
                    //TODO: Move Constants to AgitoParameters
                    List<CNCSegment> subSegments = new List<CNCSegment>();
                    int freeMemory = Controller101.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                    int nextMemory = _gcodeSegmentStreamer.PeekBuffer().Parameters.Count + +AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                    int initialFreeMemory = initialLoadCount > 0 ? freeMemory : 0;

                    initialLoadCount = Math.Min(initialLoadCount, initialFreeMemory);

                    while (freeMemory > (initialFreeMemory - initialLoadCount + nextMemory) && _gcodeSegmentStreamer.SegmentAvailable())
                    {
                        if (IsAborted || IsPaused)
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
                            foreach (CNCSegment subSegment in subSegments)
                            {

                                logger.WithProperties(new[] { new KeyValuePair<string, object>("Segmentid", subSegment.SegmentID), new KeyValuePair<string, object>("CodeLine", subSegment.GcodeLine), new KeyValuePair<string, object>("File", FileName) }).Trace(string.Format(subSegment.Description));
                            }
                            Controller101.CNCA.PushMultipleSegments(subSegments, AgitoSettings.DisableBulkSegments);
                            subSegments.Clear();
                        }

                        if (_gcodeSegmentStreamer.SegmentAvailable())
                            nextMemory = _gcodeSegmentStreamer.PeekBuffer().Parameters.Count +
                                         AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE; //Segment_ID + Type + Parameters + Segment_ID
                        freeMemory = Controller101.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                        if (counter++ > 100)
                        {
                            counter = 0;
                            Logger.WriteInfo(
                                $"Buffer Free Memory: {freeMemory}, Remaining GCode Lines:{_gcodeSegmentStreamer.TotalGcodeLines - _gcodeSegmentStreamer.LastProcessedGcodeLine}");
                        }
                        Thread.Sleep(5);
                    }
                }
                catch (AgitoCNCBulkException ex)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ex.ErrorCode,
                                              ModelNames.AgitoCncbulkException,
                                              $"CNC Bulk download error: \n{ex.ErrorDescription}"));
                    Logger.WriteError($"Error downloading segments: \n{ex.Message}");
                }
                catch (AgitoSegmentException ex)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ex.ErrorCode,
                                              ModelNames.AgitoException,
                                              $"Agito segment id {ex.SegmentID} download error: \n{ex.Message}"));
                    Logger.WriteError($"Error downloading segment id {ex.SegmentID}: \n{ex.Message}");
                }
                catch (AgitoException ex)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ex.ErrorCode,
                                              ModelNames.AgitoException,
                                              $"Agito controller error: \n{ex.Message}"));
                    Logger.WriteError($"Error downloading segments: \n{ex.Message}");
                }
                catch (Exception ex)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.SOFTWARE_ERROR,
                                              ModelNames.Controller0,
                                              "Error procesing the file please review it"));
                    Logger.WriteError($"Error downloading segments: \n{ex.Message}");
                }
            }

            return _gcodeSegmentStreamer.SegmentAvailable();
        }

        public virtual string ReportPrintProgress()
        {
            try
            {
                return $"Printing Segment: {CNCStatus.InMotionId.RawValue} / " +
                       $"Last Loaded Segment {CNCStatus.LastInBufferId.RawValue} :: " +
                       $"Printing Gcode {_gcodeSegmentStreamer.SegmentToGcodeLine(CNCStatus.InMotionId.RawValue)} / " +
                       $"Last Load Gcode {_gcodeSegmentStreamer.SegmentToGcodeLine(CNCStatus.LastInBufferId.RawValue)} / " +
                       $"Total Gcode {_gcodeTotal}";
            }
            catch (Exception ex)
            {
                Logger.WriteError("Exception on Report Print Progress: " + ex.Message);
                return "Error on Print Progress";
            }
        }

        public abstract void PushPrintState();
        #endregion

        #region IMachine

        /// <summary>
        /// Returns true if all toolheads in the machine is homed succesfully
        /// </summary>
        public override bool IsHomeSuccessful => BasicToolHeads.All(t => t.IsHomeSuccessful);

        /// <summary>
        /// Returns true if any of the toolhedas are moving
        /// </summary>
        public override bool IsMoving
        {
            get
            {
                var flag = false;
                BasicToolHeads.ForEach(t => flag |= t.IsInMotion);
                return flag;
            }

        }

        /// <summary>
        /// Returns true if any of the toolheads is moving
        /// </summary>
        public override bool IsHoming
        {
            get
            {
                var isHoming = false;
                BasicToolHeads.ForEach(t => isHoming |= t.IsHoming);

                return isHoming;
            }
        }


        AgitoStatusItem<LoggerState> _loggerState;
        public override bool DataLoggerState
        {
            get
            {
                if (_loggerState == null)
                    return false;
                switch (_loggerState.Value)
                {
                    case LoggerState.LOGGING:
                        return true;
                    case LoggerState.NOT_LOGGING:
                    case LoggerState.TEMPORARY_PAUSED:
                    default:
                        return false;
                }
            }
        }
        public override void GroupMoveRelative(MoveRelativeCommand distances)
        {
            _activeToolHead.X.MoveRelative(distances.X < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.X, distances.XYSpeed == 0 ? XYSpeed : distances.XYSpeed);
            _activeToolHead.Y.MoveRelative(distances.Y < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Y, distances.XYSpeed == 0 ? XYSpeed : distances.XYSpeed);
            _activeToolHead.Z.MoveRelative(distances.Z < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Z, distances.ZSpeed == 0 ? ZSpeed : distances.ZSpeed);
        }

        public override void MoveToPoint(double x, double y, double z, bool safeZFirst = false)
        {
            _activeToolHead.Z.MoveAbsolute(z, ZSpeed);
            while (safeZFirst & _activeToolHead.Z.IsInMotion)
            {
                Thread.Sleep(50);
                if (IsAborted)
                {
                    return;
                }
            }
            if (IsAborted)
            {
                return;
            }
            _activeToolHead.X.MoveAbsolute(x, XYSpeed);
            _activeToolHead.Y.MoveAbsolute(y, XYSpeed);
        }



        #endregion

    }
}
