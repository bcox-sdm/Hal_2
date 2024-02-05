using AAComm.Services;
using Common;
using Common.Events;
using Common.GatedEvents;
using CommonNet6;
using Device_Controller_Agito.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.ErrorHandler;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Gcode;
using Model_Controller_Agito.Settings;
using System.Text;

namespace Model_Controller_Agito
{
    public class ControllerComplete : Controller, IDescribe
    {
        public static Version MinFirmwareVersion = new Version("1.5.0.915");
        public static Version MinUserProgramVersion = new Version("1.6.9.0");
        public static Version MinEssentiumFirmwareVersion = new Version("1.4.0");

        public string Name { get; set; }
        public ControllerSettings Settings { get; set; }
        public List<Monitor> Monitors = new List<Monitor>();
        public string DataLoggingHeaderText = "";

        public ControllerComplete(ControllerSettings controllerSettings, Messenger messenger) : base(messenger)
        {
            Name = controllerSettings.Name;
            Settings = controllerSettings;
            InitialConfiguration = controllerSettings.controllerSettings;
            Messenger.MessageErrorEvent -= Messenger101_MessageErrorEvent;
            Messenger.MessageErrorEvent += Messenger101_MessageErrorEvent;

            foreach (var ThisMonitorSettings in controllerSettings.MonitorsSettings)
            {
                Monitors.Add(new Monitor(Messenger, ThisMonitorSettings));
            }

            if (Settings.StatusMonitorName != "None")
            {
                CreateStatusItems();
                CreateDigitalInputs();
                CreateDigitalOutputs();
            }

            GatedEventBase.Subscribe(CommonEvents.MonitorItem, MonitorItemHandler);
            GatedEventBase.Subscribe(CommonEvents.MonitorMethod, MonitorMethodHandler);
            GatedEventBase.Subscribe(CommonEvents.IsAborted, IsAbortedHandler);
            GatedEventBase.Subscribe(AgitoEvents.StartCNC, StartCNCHandler);
            GatedEventBase.Subscribe(AgitoEvents.AgitoStepMode, AgitoStepModeHandler);
            GatedEventBase.Subscribe(AgitoEvents.AgitoFeedrateOverride, AgitoFeedRateOverrideHandler);

            AgitoEvents.WaitForCNC.RegisterEventGate(this, WaitForCNCGateHandler);
        }

        public static ControllerComplete Create(ControllerSettings controllerSettings)
        {
            var ThisMessenger = new Messenger(controllerSettings.messengerSettings);

            return new ControllerComplete(controllerSettings, ThisMessenger);
        }

        // Most of these MonitorItem's are used only locally for debug file.  Some are sent as events to other models.
        private MonitorItemBase IsPrinting;
        private MonitorItemBase FeedRate;
        private MonitorItemBase FeedRateOverrideItem;
        private MonitorItemBase InMotionId;
        private MonitorItemBase LastInBufferId;
        private MonitorItemBase FIFOInvolvedAxes;

        private void CreateStatusItems()
        {
            Logger.WriteDebug($"Adding status items to {Settings.StatusMonitorName} monitor");
            var ThisMonitor = Monitors.Find(x => x.Name == Settings.StatusMonitorName);
            if (ThisMonitor == null)
            {
                RaiseErrorEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MonitorNameNotFound,
                                               ModelNames.Controller0, $"Status monitor {Settings.StatusMonitorName} not found"));
            }
            else                                                    // Add New Monitor Item to list
            {
                IsPrinting = new MonitorItem<bool>(Settings.Name, Settings.StatusMonitorName, $"ACNC{CNCA.Id}Status[10]", x => (CNCFIFOMotionStatus)x == CNCFIFOMotionStatus.IN_MOTION ? true : false, 
                                                   x => new TaskEvent<BoolArgs>(this, CommonEvents.IsPrinting, new BoolArgs() { B = x }));
                FeedRate = new MonitorItem<double>(Settings.Name, Settings.StatusMonitorName, $"ACNC{CNCA.Id}DPosRef", x => ConversionUtilities.PathCountsToUnits(x));
                FeedRateOverrideItem = new MonitorItem<int>(Settings.Name, Settings.StatusMonitorName, $"ACNC{CNCA.Id}Percents", x => x);
                InMotionId = new MonitorItem<int>(Settings.Name, Settings.StatusMonitorName, $"ACNC{CNCA.Id}Status[9]", x => x);
                LastInBufferId = new MonitorItem<int>(Settings.Name, Settings.StatusMonitorName, $"ACNC{CNCA.Id}Status[8]", x => x);
                FIFOInvolvedAxes = new MonitorItem<int>(Settings.Name, Settings.StatusMonitorName, $"ACNC{CNCA.Id}Status[12]", x => x);
                ThisMonitor.Add(IsPrinting);
                ThisMonitor.Add(FeedRate);
                ThisMonitor.Add(FeedRateOverrideItem);
                ThisMonitor.Add(InMotionId);
                ThisMonitor.Add(LastInBufferId);
                ThisMonitor.Add(FIFOInvolvedAxes);
            }
        }

        private void CreateDigitalInputs()
        {
            foreach (var ThisInput in Settings.DigitalInputSettings)
            {
                var item = new MonitorItemDIO(Settings.Name, ThisInput);
                Logger.WriteDebug($"Adding input {ThisInput.Name} to {ThisInput.MonitorName} monitor");
                var ThisMonitor = Monitors.Find(x => x.Name == ThisInput.MonitorName);
                if (ThisMonitor == null)
                {
                    RaiseErrorEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MonitorNameNotFound,
                                                     ModelNames.Controller0, $"Status monitor {ThisInput.MonitorName} not found"));
                }
                else                                                // Add New Monitor Item to list
                {
                    ThisMonitor.Add(item);
                }
            }
        }

        private void CreateDigitalOutputs()
        {
            foreach (var ThisOutput in Settings.DigitalOutputSettings)
            {
                // Subscribe to event to set a register to change the output when requested.  Note that a change in the actual output will trigger an event sent from the monitor when it changes.
                var item = new MonitorItemDIO(Settings.Name, ThisOutput, (x) =>
                    {
                        if (ThisOutput.Register != null && ThisOutput.Register != "")
                        {                                           // Only handle ones that have an associated register to write
                            Logger.WriteDebug($"Subscribing to output {ThisOutput.Name}");
                            GatedEventBase.Subscribe<DigitalStateArgs>(x, (Sender, @event, args) =>
                                {
                                    if (!args.Completed)
                                    {
                                        Messenger.SetRegister<bool>(ThisOutput.Register, args.State == eDigitalState.True);
                                    }
                                });
                        }
                    });
                Logger.WriteDebug($"Adding output {ThisOutput.Name} to {ThisOutput.MonitorName} monitor");
                var ThisMonitor = Monitors.Find(x => x.Name == ThisOutput.MonitorName);
                if (ThisMonitor == null)
                {
                    RaiseErrorEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MonitorNameNotFound,
                                                     ModelNames.Controller0, $"Status monitor {ThisOutput.MonitorName} not found"));
                }
                else                                                // Add New Monitor Item to list
                {
                    ThisMonitor.Add(item);
                }
            }
        }

        #region Logging

        public void StartDataLogging(string filePath)
        {
            DataLogger.LogFileName = filePath;
            // NOTE: ANY CHANGE ON LOG FILE FORMAT PLEASE CHANGE VERSION BELOW
            DataLogger.Gap = InitialConfiguration.DataLoggerGap;
            DataLogger.LogMode = InitialConfiguration.DataLoggerMode;
            DataLogger.UploadRefreshPeriod = InitialConfiguration.UploadRefreshPeriod;
            DataLogger.ConfigureLoggerDefault(AxesList);

            //// First 4 groups are filled in by the Agito.Core Base, the rest is contained in the settings file
            //// Port     A B C D Misc
            //// Group    1 2 3 4 5
            //// Axis     X Y Z E Misc

            List<string> columnNames = new List<string>(Settings.DataLoggerEntries.Count)
                { "TimeStamp[sec]", "Samples",
                "X_PosRef",         "X_Pos",        "X_VelRef",     "X_Vel",        "X_Current",
                "Y_PosRef",         "Y_Pos",        "Y_VelRef",     "Y_Vel",        "Y_Current",
                "Z_PosRef",         "Z_Pos",        "Z_VelRef",     "Z_Vel",        "Z_Current" };

            int GroupIdx = 5;
            int EntryIdx = 1;
            foreach (var entry in Settings.DataLoggerEntries)
            {
                columnNames.Add(entry.ColumnName);
                ConfigureLogDataEntry(entry.Port, entry.Mneumonic, entry.IsArray, entry.Index, GroupIdx, EntryIdx++);
                if (EntryIdx > 5)
                {
                    GroupIdx++;
                    EntryIdx = 1;
                }
            }

            LoggerHeader loggerHeader = new LoggerHeader
            {
                Version = new Version("1.0.3"),  // <---- CHANGE HERE 
                ProductModel = "DeD",
                ColumnNames = columnNames,
                Description = $"This file contains Axis and selected data\n" + DataLoggingHeaderText,
                FileName = filePath,
                MachineID = "000",
            };
            DataLogger.StartUploadTimer(loggerHeader);
        }

        public void ConfigureLogDataEntry(string port, string mnemonic, bool isArray, int index, int group, int entryNum)
        {
            int value = new CanDescriptionBuilder().GetCanDescription(CANCode: Messenger.CommAPI.MessagesContainer.GetDataFromMnemonic(mnemonic).CANCode, axisLeter: $"{port}", isArray: isArray, index: index);
            if (group > 8 || group < 1)
            {
                throw new AgitoException(AgitoWrapperErrorCodes.GROUP_NOT_VALID, $"Access invalid to group: {group}");
            }

            if (entryNum > 5 || entryNum < 1)
            {
                throw new AgitoException(AgitoWrapperErrorCodes.GROUP_ENTRY_NOT_VALID, $"Access invalid to group entry: {entryNum}");
            }

            int value2 = (group - 1) * 5 + entryNum;
            Messenger.SetParameter($"LoggerParams[{value2}]", value);
        }

        public void StopDataLogging()
        {
            DataLogger.StopUploadTimer();
        }

        #endregion Logging


        #region ControllerProperties

        public bool IsCnCRunning => CNCA.CNC_FIFO_MotionStatus == CNCFIFOMotionStatus.IN_MOTION;
        public bool IsPaused 
        {
            get { return Messenger.GetRegister<bool>(RegistersCommon.PRINT_PAUSED); }
            set { Messenger.SetRegister(RegistersCommon.PRINT_PAUSED, value); }
        }

        public int CNCFreeSpace => CNCA.FreeSpace;

        private bool StepMode { get { return CNCA.StepMode == ON_OFF.ON; } set { CNCA.StepMode = value? ON_OFF.ON: ON_OFF.OFF; } }
        private void AgitoStepModeHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            StepMode = Args.B;
        }

        private int FeedRateOverride { get { return CNCA.Percents; } set { CNCA.Percents = value; } }
        private void AgitoFeedRateOverrideHandler(IDescribe Sender, GatedEventBase ThisEvent, IntArgs Args)
        {
            FeedRateOverride = Args.I;
        }

        #endregion ControllerProperties

        #region MonitorItem

        private void MonitorItemHandler(IDescribe Sender, GatedEventBase ThisEvent, MonitorArgs Args)
        {
            if (Name == Args.Item.ControllerName)
            {
                Logger.WriteDebug($"Adding item {Args.Item.Message} to monitor {Args.Item.MonitorName}");
                var ThisMonitor = Monitors.Find(x => x.Name == Args.Item.MonitorName);
                if (ThisMonitor == null)
                {
                    RaiseErrorEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MonitorNameNotFound,
                                                     ModelNames.Controller0, $"{Args.Item.MonitorName} monitor specified by item {Args.Item.Message} not found"));
                }
                else                                                    // Add New Monitor Item to list
                {
                    ThisMonitor.Add((MonitorItemBase)Args.Item);
                }
            }
        }

        private void MonitorMethodHandler(IDescribe Sender, GatedEventBase ThisEvent, MonitorArgs Args)
        {
            if (Name == Args.Item.ControllerName)
            {
                Logger.WriteDebug($"Adding item {Args.Item.Message} to monitor {Args.Item.MonitorName}");
                var ThisMonitor = Monitors.Find(x => x.Name == Args.Item.MonitorName);
                if (ThisMonitor == null)
                {
                    RaiseErrorEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MonitorNameNotFound,
                                                     ModelNames.Controller0, $"{Args.Item.MonitorName} monitor specified by item {Args.Item.Message} not found"));
                }
                else                                                    // Add New Monitor Item to list
                {
                    ThisMonitor.Add((MonitorMethod)Args.Item);
                }
            }
        }

        public void StartMonitors()
        {
            foreach(var ThisMonitor in Monitors)
            {
                ThisMonitor.Start();
            }
        }

        public void StopMonitors()
        {
            foreach(var ThisMonitor in Monitors)
            {
                ThisMonitor.Stop();
            }
        }

        #endregion MonitorItem

        public void Messenger101_MessageErrorEvent(object? sender, string error)
        {
            Logger.WriteError($"MessageErrorEvent_101: {error}");
            Logger.WriteError("-----------------------------");
        }

        #region CNC

        public void WaitForCNCGateHandler(IDescribe Sender, GatedEventBase ThisEvent, WaitForEventArgs Args)
        {
            if (!IsCnCRunning)
                ThisEvent.ReleaseEvent(this);
        }

        protected int TotalLines = 0;
        string fileToProcess;
        protected GcodeSegmentStreamerBase gcodeSegmentStreamer;
        public void StartCNCHandler(IDescribe Sender, GatedEventBase ThisEvent, CNCStartArgs Args)
        {
            CommonEvents.Processor.DoTask(new TaskEvent<BoolArgs>(this, CommonEvents.IsPaused, new BoolArgs() { B = false }));

            Logger.WriteDebug("Converting Gcode...");

            gcodeSegmentStreamer = Args.PrintInfo as GcodeSegmentStreamerBase;
            if (gcodeSegmentStreamer == null)
            {
                RaiseErrorEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.ImproperPrintInfo, ModelNames.Controller0, 
                                                 "Print information sent not compatible with this controller"));
            }
            else
            {
                fileToProcess = gcodeSegmentStreamer.FileName;

                // Buffer Preparation
                CNCA.Clear();
                CNCA.InvolvedAxes.ForEach(a => a.Enable());
                Logger.WriteDebug($"Initial Buffer size: {CNCFreeSpace}, number of GCodeLines = {gcodeSegmentStreamer.TotalGcodeLines}");
                TotalLines = gcodeSegmentStreamer.TotalGcodeLines;

                Logger.WriteDebug($"Downloading Segments...");
                FillBuffer(Settings.CncSettings.ComputerBufferSize);
                Logger.WriteDebug($"After Preload Buffer size: {CNCFreeSpace}, number of Remaining Lines = {gcodeSegmentStreamer.TotalGcodeLines - gcodeSegmentStreamer.LastProcessedGcodeLine}");

                CNCA.Start();
            }
        }

        private void WaitForCNCHandler(IDescribe Sender, GatedEventBase ThisEvent, WaitForEventArgs Args)
        {
            bool segmentsRemain = true;
            int i = 0;
            while (IsCnCRunning)
            {
                try
                {
                    if (segmentsRemain)
                    {
                        segmentsRemain = FillBuffer(1000);
                    }

                    if (IsAborted)
                        break;

                    if ((i & 1) == 1)
                    {
                        //Logger.WriteDebug($"{ReportExtruderRegisters()}");
                        Logger.WriteInfo(ReportPrintProgress());
                    }
                    i = (i + 1) % 60; //Log every minute
                    //if (i == 0)
                    //{
                    //    Logger.WriteInfo($"{ReportPrintProgress()}");
                    //}


                    Thread.Sleep(Settings.CncSettings.PrintLoopPeriod ?? 1000);
                }
                catch (Exception ex)
                {
                    string msg = $"Caught Exception in Print Loop: {ex} {ex.StackTrace} {ex.InnerException}";
                    RaiseErrorEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.PrintLoopException, ModelNames.Controller0, msg));
                }
            }
            StopCNC();

            Args.AutoResetEvent.Set();                              // Signal calling program to continue
        }

        public virtual string ReportPrintProgress()
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                sb.Append($"Printing Segment: {InMotionId.RawValue} / ");
                sb.Append($"Last Loaded Segment {LastInBufferId.RawValue} :: ");
                sb.Append($"Printing Gcode {gcodeSegmentStreamer.SegmentToGcodeLine(InMotionId.RawValue)} / ");
                sb.Append($"Last Load Gcode {gcodeSegmentStreamer.SegmentToGcodeLine(LastInBufferId.RawValue)} / ");
                sb.Append($"Total Gcode {TotalLines}");

                return sb.ToString();
            }
            catch (Exception ex)
            {
                Logger.WriteError("Exception on Report Print Progress: " + ex.Message);
                return "Error on Print Progress";
            }
        }

        //public virtual string ReportExtruderRegisters(AgitoExtruder extruder)
        //{
        //    StringBuilder sb = new StringBuilder();

        //    sb.Append($"UserMode: {extruder.UserMode} | ");
        //    sb.Append($"IsInMotion: {extruder.IsInMotion} | ");
        //    sb.Append($"MotionMode: {extruder.MotionMode} | ");
        //    sb.Append($"Sync_Enabled: {Messenger.GetRegister<int>(extruder.CncSynchronizationEnabled.ToString())} | ");
        //    sb.Append($"Ratio: {Messenger.GetRegister<int>(extruder.CncRatio.ToString())} | ");
        //    sb.Append($"kValue: {Messenger.GetRegister<int>(extruder.CncKValue.ToString())} | ");
        //    sb.Append($"Speed: {extruder.Velocity} |");
        //    return sb.ToString();
        //}


        /* This isused by Pause().  At present this is not defined in DeD
        // Eventually, this will be done by individual models, saving and restoring their own criteria.
        //
        public void RestartCNC()
        {
            PopPrintState();
            PauseCNC();

            IsPaused = false;

            // Buffer Preparation (without clear)
            CNCA.InvolvedAxes.ForEach(a => a.Enable());
            _toolHeads.ForEach(t => t.Extruder.Enable());
            CNCA.Start();

            foreach (AgitoToolheadBase t in _toolHeads)
            {
                t.Extruder.PopRegisters(usePTP: false);
            }

            Thread.Sleep(200);

            ResumeCNC();
        }

        protected readonly Queue<double> _axesPrintPositions = new Queue<double>();
        public void PushPrintState()
        {
            //Clear queue so we're the only print state saved
            _axesPrintPositions.Clear();

            // Save toolhead position
            foreach (var t in ToolHeads)
            {
                _axesPrintPositions.Enqueue(t.X.Position);
                _axesPrintPositions.Enqueue(t.Y.Position);
                t.Extruder.PushRegisters();
                Logger.WriteInfo($"Saved {t.ID}: X{t.X.Position} Y{t.Y.Position} Z{t.Z.Position}");
            }

            // Save bed position
            _axesPrintPositions.Enqueue(Z0.Position);
        }

        public void PopPrintState()
        {
            // Do XY motions first
            foreach (AgitoToolheadBase t in _toolHeads)
            {
                double xPos = _axesPrintPositions.Dequeue();
                double yPos = _axesPrintPositions.Dequeue();
                double hSet = _axesPrintPositions.Dequeue();

                // Move
                t.X.MoveAbsolute(xPos, XYSpeed);
                t.Y.MoveAbsolute(yPos, XYSpeed);
            }

            // Wait for everything
            foreach (AgitoToolheadBase t in _toolHeads)
            {
                SpinWait.SpinUntil(() => !t.IsInMotion, 60 * 1000);
            }

            // Do Z motion last
            Z0.MoveAbsolute(_axesPrintPositions.Dequeue(), ZSpeed);
            SpinWait.SpinUntil(() => !Z0.IsInMotion, 60 * 1000);
        }

        */

        public void StopCNC()
        {
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.IsPaused, new BoolArgs() { B = false }));
            Logger.WriteDebug("Stopping CNC...");
            gcodeSegmentStreamer.Close();

            CNCA.StopCNC();
        }

        public virtual void PauseCNC()
        {
            CNCA.Pause();
        }

        public virtual void ResumeCNC()
        {
            CNCA.Unpause();
        }

        public virtual void DoStepCNC()
        {
            CNCA.DoStep();
        }

        public virtual bool FillBuffer(int initialLoadCount = 0)
        {
            if (gcodeSegmentStreamer.SegmentAvailable())
            {
                var logger = NLog.LogManager.GetCurrentClassLogger();
                try
                {
                    int counter = 0;
                    //TODO: Move Constants to AgitoParameters
                    List<CNCSegment> subSegments = new List<CNCSegment>();
                    int freeMemory = CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                    int nextMemory = gcodeSegmentStreamer.PeekBuffer().Parameters.Count + +AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                    int initialFreeMemory = initialLoadCount > 0 ? freeMemory : 0;

                    initialLoadCount = Math.Min(initialLoadCount, initialFreeMemory);

                    while (freeMemory > (initialFreeMemory - initialLoadCount + nextMemory) && gcodeSegmentStreamer.SegmentAvailable())
                    {
                        if (IsAborted || IsPaused)
                            break;
                        int usedMemory = 0;
                        while (usedMemory < (freeMemory - nextMemory) &&
                               ((usedMemory + nextMemory) < AuxiliaryConstants.BULK_MESSAGE_LIMIT) &&
                               gcodeSegmentStreamer.SegmentAvailable())
                        {
                            CNCSegment seg = gcodeSegmentStreamer.GetSegment();
                            subSegments.Add(seg);
                            usedMemory += seg.Parameters.Count + AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                            if (gcodeSegmentStreamer.SegmentAvailable())
                                nextMemory = gcodeSegmentStreamer.PeekBuffer().Parameters.Count +
                                             AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                        }

                        if (subSegments.Count > 0)
                        {
                            foreach (CNCSegment subSegment in subSegments)
                            {

                                logger.WithProperties(new[] { new KeyValuePair<string, object>("Segmentid", subSegment.SegmentID), new KeyValuePair<string, object>("CodeLine", subSegment.GcodeLine), new KeyValuePair<string, object>("File", fileToProcess) }).Trace(string.Format(subSegment.Description));
                            }
                            CNCA.PushMultipleSegments(subSegments, Settings.DisableBulkSegments);
                            subSegments.Clear();
                        }

                        if (gcodeSegmentStreamer.SegmentAvailable())
                            nextMemory = gcodeSegmentStreamer.PeekBuffer().Parameters.Count +
                                         AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE; //Segment_ID + Type + Parameters + Segment_ID
                        freeMemory = CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                        if (counter++ > 100)
                        {
                            counter = 0;
                            Logger.WriteInfo(
                                $"Buffer Free Memory: {freeMemory}, Remaining GCode Lines:{gcodeSegmentStreamer.TotalGcodeLines - gcodeSegmentStreamer.LastProcessedGcodeLine}");
                        }
                        Thread.Sleep(5);
                    }
                }
                catch (Exception ex)
                {
                    RaiseErrorEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.SOFTWARE_ERROR,
                                                     ModelNames.Controller0, "Error processing the file please review it"));
                    Logger.WriteError($"Error downloading segments: \n{ex.Message}");
                }
            }

            return gcodeSegmentStreamer.SegmentAvailable();
        }

        #endregion CNC

        #region Version Checking

        /// <summary>
        /// Routine to validate FW and User Programs versions
        /// </summary>
        public void ValidateVersions()
        {
            Logger.WriteInfo($"Checking Controller with IP: {Settings.messengerSettings.IpAddress} ");
            if (!Settings.EnableVersionCheck)
                return;

            var FirmwareVersionComparison = CheckFirmwareVersion();
            if (FirmwareVersionComparison < 0)
            {
                RaiseErrorEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.SOFTWARE_ERROR,
                                                 ModelNames.Controller0,
                                                 $"{Name} controller firmware needs to be upgraded to {MinFirmwareVersion}"));
                Logger.WriteError("Firmware Version: Older than expected or error parsing version");
            }
            else if (FirmwareVersionComparison == 0)
            {
                Logger.WriteInfo("Firmware Version: OK");
            }
            else if (FirmwareVersionComparison > 0)
            {
                Logger.WriteInfo("Firmware Version: Newer than expected");
            }

            var UPVersionComparison = CheckUserProgramVersion();
            if (UPVersionComparison < 0)
            {
                RaiseErrorEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.SOFTWARE_ERROR,
                                                 ModelNames.Controller0,
                                                 $"{Name} user program version needs to be upgraded to {MinUserProgramVersion}"));
                Logger.WriteError("User Program Version: Older than expected or error parsing version");
            }
            else if (UPVersionComparison == 0)
            {
                Logger.WriteInfo("User Program Version: OK");
            }
            else if (UPVersionComparison > 0)
            {
                Logger.WriteInfo("User Program Version: Newer than expected");
            }

            var EssentiumFirmwareComparison = CheckEssentiumFirmwareVersion();
            if (EssentiumFirmwareComparison < 0)
            {
                RaiseErrorEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.SOFTWARE_ERROR,
                                                 ModelNames.Controller0,
                                                 $"{Name} Essentium firmware version needs to be upgraded to {MinEssentiumFirmwareVersion}"));
                Logger.WriteError("Essentium Firmware Version: Older than expected or error parsing version");
            }
            else if (EssentiumFirmwareComparison == 0)
            {
                Logger.WriteInfo("Essentium Firmware Version: OK");
            }
            else if (EssentiumFirmwareComparison > 0)
            {
                Logger.WriteInfo("Essentium Firmware Version: Newer than expected");
            }
        }

        public int CheckFirmwareVersion()
        {
            var version = GetMaskedAgitoVersion();
            Logger.WriteDebug($"Firmware version: {version}");
            return version.CompareTo(MinFirmwareVersion);
        }

        public int CheckUserProgramVersion()
        {
            var version = UPManager.GetVersion();
            Logger.WriteDebug($"User Program version: {version}");
            return version.CompareTo(MinUserProgramVersion);
        }

        protected int CheckEssentiumFirmwareVersion()
        {
            var major = Messenger.GetRegister<int>(RegistersCommon.MAJOR);
            var minor = Messenger.GetRegister<int>(RegistersCommon.MINOR);
            var patch = Messenger.GetRegister<int>(RegistersCommon.PATCH);
            var version = new Version(major, minor, patch);
            return version.CompareTo(MinEssentiumFirmwareVersion);
        }


        #endregion Version Checking

        private bool IsAborted = false;
        private void IsAbortedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            IsAborted = Args.B;                                     // Note that this will both record an abort (which we could set below), but also record when set externally or reset
        }

        public void Abort()
        {
            CNCA.Abort();
        }

        private void RaiseErrorEvent(HseEventArgs Args)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.HseEvent, Args));
        }

        public string Describe(string Preface = "")
        {
            return Preface + Name;
        }
    }
}
