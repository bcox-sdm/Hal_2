using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using CommonNet6.Settings;
using Device_Controller_Agito.Events;
using Essentium3D.Agito.Core;
using Essentium3D.DeD.Models.GCode;
using Essentium3D.Hse.Models.Gcode;
using Essentium3D.Internal.Domain.Enums;
using System.Diagnostics;

namespace DeD.Model_BuildControl
{
    public enum ErrorCodes 
    {
        PlaceHolder = 2000,
        IncompatibleToolhead = 2001,
        MustBeIdleToPrint = 2002,
        MustBeIdleToSelectFile = 2003,
        CouldNotEnterPrintingState = 2004,
        MustBeSafe = 2005,
        EStopMustBeReleased = 2006,
        WireLostContact = 2007,
    }

    public class BuildControl : ModelBase
    {
        private BuildControlSettings Settings;

        #region ControllerProperties


        #endregion ControllerProperties

        public BuildControl(string Name, string ConfigFile) : base(Name)
        {
            Settings = BuildControlSettings.Load(ConfigFile);
            Settings.Save(); // bdc temp to save file

            GatedEventBase.Subscribe(AgitoEvents.MessengerInfo, MessengerInfoHandler);
            GatedEventBase.Subscribe(CommonEvents.SoftInitComplete, SoftInitCompleteHandler);
            GatedEventBase.Subscribe(AppEvents.SelectFile, SelectFileHandler);

            AppEvents.Print.RegisterEventGate(this, PrintGateHandler);
            GatedEventBase.Subscribe(AppEvents.Print, PrintHandler);

            AppEvents.DryRun.RegisterEventGate(this, PrintGateHandler);
            GatedEventBase.Subscribe(AppEvents.DryRun, DryRunHandler);

            GatedEventBase.Subscribe(CommonEvents.PrinterState, PrinterStateHandler);
            GatedEventBase.Subscribe(CommonEvents.FileBeingPrinted, FileBeingPrintedHandler);
            GatedEventBase.Subscribe(CommonEvents.EnableDataLogging, EnableDataLoggingHandler);
            GatedEventBase.Subscribe(CommonEvents.InMotion, InMotionHandler);
            GatedEventBase.Subscribe(CommonEvents.Position, PositionHandler);
            GatedEventBase.Subscribe(AppEvents.ArgonValveOpen, ArgonValveOpenHandler);
            GatedEventBase.Subscribe(AppEvents.LaserStatus, LaserStatusHandler);
            GatedEventBase.Subscribe(AppEvents.LaserAimingOn, LaserAimingOnHandler);
            GatedEventBase.Subscribe(CommonEvents.IsPaused, IsPausedHandler);
            GatedEventBase.Subscribe(CommonEvents.IsAborted, IsAbortedHandler);
            GatedEventBase.Subscribe(AppEvents.SystemUnsafe, SystemUnsafeHandler);
            GatedEventBase.Subscribe(AppEvents.EStopPressed, EStopPressedHandler);
            GatedEventBase.Subscribe(AppEvents.WireInContact, WireInContactHandler);

            CommonEvents.Processor.AddTask(new TaskEvent<PrinterStateArgs>(this, CommonEvents.PrinterState, new PrinterStateArgs(MainState.INITIALIZING)));

            var WireInContactItem = new MonitorMethod(Settings.ControllerName, Settings.MonitorName, "WireInContact", CheckWireInContact);
            CommonEvents.Processor.AddTask(new TaskEvent<MonitorArgs>(this, CommonEvents.MonitorMethod, new MonitorArgs(WireInContactItem)));
            // Add routine to tell us when we are done

        }

        private Messenger Messenger101;
        private CncSettingsCommon CncSettings;
        private void MessengerInfoHandler(IDescribe Sender, GatedEventBase ThisEvent, MessengerInfoArgs Args)
        {
            CncSettings = Args.Settings;
            Messenger101 = Args.Messengers[0];
        }

        public void SoftInitCompleteHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<PrinterStateArgs>(this, CommonEvents.PrinterState, new PrinterStateArgs(MainState.STANDBY)));
        }

        public void PrintGateHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            if (PrinterState != MainState.STANDBY)
            {
                var msg = "The printer must be idle before you can print or do a dry run";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.MustBeIdleToPrint, ModelNames.BuildControl, msg));
                thisEvent.CancelEvent(this, args);
            }
            else if (EStopPressed)
            {
                var msg = "Please release the Emergency Stop button to operate";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.EStopMustBeReleased, ModelNames.BuildControl, msg));
                thisEvent.CancelEvent(this, args);
            }
            else if (SystemUnsafe)
            {
                var msg = "The printer must be safe to operate, please close doors";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.MustBeSafe, ModelNames.BuildControl, msg));
                thisEvent.CancelEvent(this, args);
            }
            else
                thisEvent.ReleaseEvent(this);
        }

        private string FileName;
        private int CurrentLayer;
        private double DesignZHeight;
        private void PrintHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            var ArgonValveAlreadyOpen = ArgonValveOpen;
            CommonEvents.Processor.DoTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserEnabled, new DigitalStateArgs(true),
                                          new TaskEvent<PrinterStateArgs>(this, CommonEvents.PrinterState, new PrinterStateArgs(MainState.PRINTING),
                                          new TaskEvent<DigitalStateArgs>(this, AppEvents.ArgonValveOpen, new DigitalStateArgs(true)))));
            if (!LaserStatus)
            {
                // Error previously reported, just exit
            }
            else if (PrinterState != MainState.PRINTING)            // Check that the state transition was allowed
            {
                var msg = "Could not enter Printing state";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.CouldNotEnterPrintingState, ModelNames.BuildControl, msg));
                thisEvent.CancelEvent(this, args);
                CommonEvents.Processor.DoTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserEnabled, new DigitalStateArgs(false)));
                // Disable laser again
            }
            else
            {
                if (!ArgonValveAlreadyOpen)
                    Thread.Sleep(Settings.GasValveOpenDelay);       // Allow flow to start before starting a print

                GcodeBase.DryRunMode = false;

                CurrentLayer = 1;

                while (CurrentLayer <= LayerCount)
                {
                    FileName = LayerFileName(CurrentLayer);
                    string FileToProcess = Path.Combine(FileDirectory, FileName);

                    if (IsAborted)
                        break;

                    AutoResetEvent StillPrinting = new AutoResetEvent(false);
                    GcodeSegmentStreamer PrintInfo = null;

                    TaskEventBase Task = new TaskEvent<StringArgs>(this, CommonEvents.FileBeingPrinted, new StringArgs() { S = FileToProcess },
                                         new TaskEvent<BoolArgs>(this, AgitoEvents.AgitoStepMode, new BoolArgs() { B = false },
                                         new TaskEvent<BoolArgs>(this, CommonEvents.EnableDataLogging, new BoolArgs() { B = true },
                                         new TaskEvent<IntArgs>(this, CommonEvents.ActiveToolhead, new IntArgs() { I = 0 },
                                         new TaskEvent<IntArgs>(this, AppEvents.CurrentLayer, new IntArgs() { I = CurrentLayer })))));

                    if (IsPaused)
                    {
                        Task.AddAsLastTask(new TaskEvent<BaseArgs>(this, AgitoEvents.RestartCNC, null,
                                               new TaskEvent<WaitForEventArgs>(this, AgitoEvents.WaitForCNC, new WaitForEventArgs(StillPrinting), null, true)));
                    }
                    else
                    {
                        PrintInfo = new GcodeSegmentStreamer(FileToProcess, CncSettings);
                        Task.AddAsLastTask(new TaskEvent<CNCStartArgs>(this, AgitoEvents.StartCNC, new CNCStartArgs(PrintInfo),
                                               new TaskEvent<WaitForEventArgs>(this, AgitoEvents.WaitForCNC, new WaitForEventArgs(StillPrinting), null, true)));
                    }

                    CommonEvents.Processor.AddTask(Task);

                    StreamReader In = new StreamReader(FileToProcess, new FileStreamOptions() { Mode = FileMode.Open, Access = FileAccess.Read, Share = FileShare.Read });

                    DesignZHeight = 0;                               // Assume that it isn't there.
                    while (!In.EndOfStream)
                    {
                        string s = In.ReadLine();
                        string sLower = s.ToLower();
                        if (sLower.StartsWith("; layer"))           // Target line looks like this (but lower case):   ; Layer 1, Z = 0.300
                        {
                            string[] tokens = sLower.Split(' ');
                            if (double.TryParse(tokens[tokens.Length - 1], out DesignZHeight))
                                break;                              // Last number is layer height, stop looking
                        }
                    }

                    In.Close();

                    StillPrinting.WaitOne();                        // Wait for layer to print

                    if (CurrentLayer != LayerCount && !IsAborted)
                    {
                        if (PrintInfo != null)
                        {
                            var SamplePoints = PrintInfo.SamplingPoint();
                            if (SamplePoints.Count != 0)            // No printing on this layer, so no need to adjust offset
                            {
                                CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.EnableDataLogging, new BoolArgs() { B = false },
                                                               new TaskEvent<AdjustZOffsetArgs>(this, AppEvents.AdjustZOffset, new AdjustZOffsetArgs(SamplePoints),
                                                               new TaskEvent<WaitForEventArgs>(this, CommonEvents.WaitForThisTaskToFinish, new WaitForEventArgs(StillPrinting), null, true))));
                                StillPrinting.WaitOne();            // Wait for adustment process
                                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.DesignPartHeight, new DoubleArgs(DesignZHeight)));
                            }
                        }
                    }

                    CurrentLayer++;
                }

                CommonEvents.Processor.DoTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserEnabled, new DigitalStateArgs(false),
                                              new TaskEvent<BoolArgs>(this, CommonEvents.EnableDataLogging, new BoolArgs() { B = false },
                                              new TaskEvent<BaseArgs>(this, AgitoEvents.StopCNC, null,
                                              new TaskEvent<PrinterStateArgs>(this, CommonEvents.PrinterState, new PrinterStateArgs(MainState.STANDBY))))));

                if (ArgonValveOpen)
                {
                    Thread.Sleep(2000);                         // Arbitrary wait time for cooling before turning off argon flow
                    CommonEvents.Processor.DoTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.ArgonValveOpen, new DigitalStateArgs(false)));

                }
            }
        }

        private void DryRunHandler(IDescribe sender, GatedEventBase thisEvent, IntArgs args)
        {
            CommonEvents.Processor.DoTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserEnabled, new DigitalStateArgs(false),
                                          new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserAimingOn, new DigitalStateArgs(true),
                                          new TaskEvent<PrinterStateArgs>(this, CommonEvents.PrinterState, new PrinterStateArgs(MainState.PRINTING)))));
            if (LaserStatus || !LaserAimingOn)
            {
                // Error already reported, just exit
            }
            else if (PrinterState != MainState.PRINTING)        // Check that the state transition was allowed
            {
                var msg = "Could not enter Printing state";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.CouldNotEnterPrintingState, ModelNames.BuildControl, msg));
                thisEvent.CancelEvent(this, args);
            }
            else
            {
                GcodeBase.DryRunMode = true;                    // Do not advance wire or turn on laser

                FileName = LayerFileName(args.I);
                string FileToProcess = Path.Combine(FileDirectory, FileName);

                AutoResetEvent StillPrinting = new AutoResetEvent(false);
                GcodeSegmentStreamer PrintInfo = null;
                PrintInfo = new GcodeSegmentStreamer(FileToProcess, CncSettings);

                TaskEventBase Task = new TaskEvent<StringArgs>(this, CommonEvents.FileBeingPrinted, new StringArgs() { S = FileToProcess },
                                     new TaskEvent<BoolArgs>(this, AgitoEvents.AgitoStepMode, new BoolArgs() { B = false },
                                     new TaskEvent<BoolArgs>(this, CommonEvents.EnableDataLogging, new BoolArgs() { B = true },
                                     new TaskEvent<IntArgs>(this, CommonEvents.ActiveToolhead, new IntArgs() { I = 0 },
                                     new TaskEvent<CNCStartArgs>(this, AgitoEvents.StartCNC, new CNCStartArgs(PrintInfo),
                                     new TaskEvent<WaitForEventArgs>(this, AgitoEvents.WaitForCNC, new WaitForEventArgs(StillPrinting), null, true))))));

                CommonEvents.Processor.AddTask(Task);

                StillPrinting.WaitOne();                        // Wait for layer to print

                // Put things in here that need to happen on exiting a print.
                CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, AgitoEvents.StopCNC, null,
                                               new TaskEvent<BoolArgs>(this, CommonEvents.EnableDataLogging, new BoolArgs() { B = false })));

                GcodeBase.DryRunMode = false;                   // turn off special mode
            }
            CommonEvents.Processor.DoTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserAimingOn, new DigitalStateArgs(false),
                                          new TaskEvent<PrinterStateArgs>(this, CommonEvents.PrinterState, new PrinterStateArgs(MainState.STANDBY))));
        }

        public string LayerFileName(int layer) { return $"{FileSourceNoExtension}, Layer {layer}.gcode"; }

        private bool BeforeCommandsDone = false;
        private bool AfterCommandsDone = false;
        private List<string> FirstTrace;
        private List<string> BeforeTrace;
        private List<string> AfterTrace;
        private string ConfigFolder;
        private void ReadSpecialCommands(int layer)
        {
            if (!BeforeCommandsDone)
            {
                string filename;
                ConfigFolder = Path.GetDirectoryName(Settings.File);
                if (layer == 1)
                {
                    filename = Path.Combine(ConfigFolder, $"Commands before first trace.gcode");
                    FirstTrace = new List<string>();
                    if (File.Exists(filename))
                    {
                        StreamReader In = new StreamReader(filename);
                        while (!In.EndOfStream)
                        {
                            FirstTrace.Add(In.ReadLine());
                        }
                        In.Close();
                    }
                }

                filename = Path.Combine(ConfigFolder, $"Layer {layer} commands before each trace.gcode");
                if (File.Exists(filename))
                {
                    BeforeTrace = new List<string>();
                    StreamReader In = new StreamReader(filename);
                    while (!In.EndOfStream)
                    {
                        BeforeTrace.Add(In.ReadLine());
                    }
                    In.Close();
                }
                else
                {
                    BeforeCommandsDone = true;
                }

            }

            if (!AfterCommandsDone)
            {
                string filename = Path.Combine(ConfigFolder, $"Layer {layer} commands after each trace.gcode");
                if (File.Exists(filename))
                {
                    AfterTrace = new List<string>();
                    StreamReader In = new StreamReader(filename);
                    while (!In.EndOfStream)
                    {
                        AfterTrace.Add(In.ReadLine());
                    }
                    In.Close();
                }
                else
                {
                    AfterCommandsDone = true;
                }
            }
        }

        private int LayerCount;
        private string FileSourceNoExtension;
        private string FileDirectory;
        public void SelectFileHandler(IDescribe Sender, GatedEventBase ThisEvent, StringArgs Args)
        {
            var filePath = Args.S;
            var delimiters = new char[] { ' ', ',' };
            var file = Path.GetFileName(filePath);
            FileSourceNoExtension = Path.GetFileNameWithoutExtension(filePath);
            StreamReader In = new StreamReader(filePath);

            // Create destination folder for layer files
            FileDirectory = Path.Combine(Path.GetDirectoryName(filePath), $"{FileSourceNoExtension}_{DateTime.Now.ToString("yyyy-MM-dd_HH-mm")}");
            if (Directory.Exists(FileDirectory))
                Directory.Delete(FileDirectory, true);              // Delete old files to avoid confusion
            Thread.Sleep(200);
            Directory.CreateDirectory(FileDirectory);

            // Create separate layer files
            bool FoundFirstLayer = false;
            bool ReadyToStartTrace = false;                         // Not ready for first trace until move to origin
            bool DidFirstTrace = false;
            bool ProcessingEndOfWeld = false;
            BeforeCommandsDone = false;
            AfterCommandsDone = false;
            LayerCount = 1;
            ReadSpecialCommands(LayerCount);
            var OutfileName = Path.Combine(FileDirectory, LayerFileName(LayerCount));
            StreamWriter Out = new StreamWriter(OutfileName, false);
            Queue<string> InputLines = new Queue<string>();
            Queue<double> segmentLengths = new Queue<double>();
            double x = 0, y = 0, lastX = 0, lastY = 0;
            while (!In.EndOfStream || InputLines.Count > 0)
            {
                string s;
                if (!ProcessingEndOfWeld && InputLines.Count > 0)
                    s = InputLines.Dequeue();
                else
                    s = In.ReadLine();
                var sNoInLineComments = (s.IndexOf(';') <= 0 ? s : s.Substring(0, s.IndexOf(";")));
                                                                    // Note that this line will remove same line comments (inline comments), but not lines where the whole line is a comment
                string sLower = sNoInLineComments.ToLower();
                string[] tokens = sLower.Split(' ');
                if (sLower.StartsWith("verbatim"))                  // Copy file over as is, no translation
                {
                    Out.WriteLine($"; {s}");
                    while (!In.EndOfStream)
                    {
                        s = In.ReadLine();
                        Out.WriteLine(s);
                    }
                    continue;
                }
                else if (sLower.StartsWith("g1 e"))                 // Delete extuder-only motion
                {
                    s = $";Removed {s}";
                }
                else if (sLower.StartsWith("g1 z"))                 // Delete z only movements
                {
                    s = $";Removed {s}";
                }
                else if (sLower.StartsWith("g1 z"))                 // Delete z only motion
                {
                    s = $";Removed {s}";
                }
                else
                {
                    if (tokens.Length >= 3)
                    {
                        if (tokens[1].Length >= 1 && tokens[1][0] == 'x')
                        {
                            if (double.TryParse(tokens[1].Substring(1), out double d))
                            {
                                lastX = x;
                                x = d;
                            }
                        }
                        if (tokens[2].Length >= 1 && tokens[2][0] == 'y')
                        {
                            if (double.TryParse(tokens[2].Substring(1), out double d))
                            {
                                lastY = y;
                                y = d;
                            }
                        }
                    }
                    if (ProcessingEndOfWeld)
                    {
                        if (!sLower.StartsWith("g1") ||
                            (tokens.Length >= 4 &&
                             (tokens[3].StartsWith('e') ||          // New Weld (feeding wire) or
                              tokens[3].StartsWith('f') ||          // New move at a different speed signifying a new (likely fast) move or
                              (tokens[0] == ";" &&
                               tokens[1] == "layer"))))             // new layer
                        {
                            ProcessingEndOfWeld = false;
                            var TotalLength = segmentLengths.Sum();
                            while (InputLines.Count > 0)
                            {
                                var segmentStr = InputLines.Dequeue();
                                int i = segmentStr.IndexOf('F');
                                var segmentLength = segmentLengths.Dequeue();
                                Out.WriteLine("M409");              // Add mcode to disable wire contact checking
                                if (i < 0)
                                    Out.WriteLine($"{segmentStr} E-{Settings.TraceEndWireRetraction * segmentLength / TotalLength:F3}");
                                else
                                    Out.WriteLine($"{segmentStr.Substring(0, i)}E-{Settings.TraceEndWireRetraction * segmentLength / TotalLength:F3} {segmentStr.Substring(i, segmentStr.Length - i)}");
                            }
                            foreach (var item in AfterTrace)
                            {
                                Out.WriteLine(item);
                            }
                        }
                        else
                        {
                            segmentLengths.Enqueue(Math.Sqrt(Sqr(x - lastX) + Sqr(y - lastY)));
                        }
                        InputLines.Enqueue(s);
                        continue;
                    }
                    else if (tokens[0] == "g1")
                    {                                               // Movement command
                        if (tokens[3].Length > 0)
                        {
                            if (tokens[3].StartsWith('e') && ReadyToStartTrace)
                            {
                                Out.WriteLine("M408");              // Add mcode to enable wire contact checking
                                if (!DidFirstTrace)
                                {
                                    DidFirstTrace = true;
                                    foreach (var item in FirstTrace)
                                    {
                                        Out.WriteLine(item);        // First line in trace (s) will be added below
                                    }
                                }
                                else
                                {
                                    foreach (var item in BeforeTrace)
                                    {
                                        Out.WriteLine(item);        // First line in trace (s) will be added below
                                    }
                                }
                                ReadyToStartTrace = false;
                            }
                            else if (tokens[3].StartsWith('f') && !ReadyToStartTrace)
                            {                                       // Either a move or the last segment of a weld
                                string FeedrateStr = tokens[3].Substring(1, tokens[3].Length - 1);
                                if (int.TryParse(FeedrateStr, out int Feedrate))
                                {
                                    if (Feedrate < 2000)            // Finishing a weld (coast section)
                                    {                               // Weld Finish could be one or more lines.  Need to read in all lines and proportion wire retraction
                                                                    // over the total length of these lines and THEN do the end of trace logic
                                        ProcessingEndOfWeld = true;
                                        InputLines.Enqueue(s);
                                        segmentLengths.Enqueue(Math.Sqrt(Sqr(x - lastX) + Sqr(y - lastY)));
                                        continue;                   // Already added line read
                                    }
                                    else                            // Starting a move
                                    {
                                        ReadyToStartTrace = true;
                                    }
                                }
                            }
                        }
                    }
                    else if (tokens.Length == 6)                    // Target line looks like this:   ; Layer 1, Z = 0.300
                    {
                        if (tokens[0] == ";" && tokens[1] == "layer" && tokens[3] == "z")
                        {
                            ReadyToStartTrace = true;               // Signal ready for a weld on a new layer in case it is already at the location and doesn't have a fast move first.
                            if (FoundFirstLayer)                    // Ignore first layer label to put header in first layer file
                            {
                                Out.Close();
                                Out = new StreamWriter(Path.Combine(FileDirectory, LayerFileName(++LayerCount)), false);
                                ReadSpecialCommands(LayerCount);
                            }
                            else
                                FoundFirstLayer = true;
                        }
                    }
                }
                Out.WriteLine(s);
            }
            In.Close();
            Out.Close();
            CommonEvents.Processor.AddTask(new TaskEvent<Int2String2Args>(this, AppEvents.SelectFileResponse, new Int2String2Args() { I = LayerCount, S = filePath }));
        }

        private double Sqr(double x)
        {
            return x * x;
        }

        private MainState PrinterState;

        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            PrinterState = Args.PrinterState;
            Logger.WriteDebug($"BuildControl, PrinterState: {PrinterState}");
        }

        private string FileBeingPrinted;
        private void FileBeingPrintedHandler(IDescribe Sender, GatedEventBase ThisEvent, StringArgs Args)
        {
            FileBeingPrinted = Args.S;
        }

        private void EnableDataLoggingHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (Args.B)
            {
                string VideoInformationFile = Path.Combine(FilePaths.CONFIG_BASE_PATH, FilePaths.CONFIG_FOLDER, "VideoRecordingInfo.json");
                var Settings = LayerVideoSettings.Load(VideoInformationFile);
                var extension = Path.GetExtension(FileBeingPrinted);
                Settings.FileName = FileBeingPrinted.Substring(0, FileBeingPrinted.Length - extension.Length) + ".avi";
                Settings.Save();                                        // Save file name for video recording

                Messenger101.SetRegister<bool>(Registers.Controller101.VIDEO_RECORDING_ON, true);
                Thread.Sleep(2000);                                      // Allow time for video recording to start
            }
            else
            {
                Messenger101.SetRegister<bool>(Registers.Controller101.VIDEO_RECORDING_ON, false);
            }
            Logger.WriteDebug($"BuildControl, EnableDataLogging: {Args.B}");
        }

        private bool InMotion = false;
        private void InMotionHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            InMotion = Args.B;
        }

        private double[] Position = new double[9];
        private void PositionHandler(IDescribe Sender, GatedEventBase ThisEvent, IntDoubleArgs Args)
        {
            Position[Args.I] = Args.D;
        }

        private bool ArgonValveOpen = false;
        private void ArgonValveOpenHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (Args.Completed)
                ArgonValveOpen = Args.State == eDigitalState.True;
        }

        private bool LaserStatus = false;
        private void LaserStatusHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            LaserStatus = Args.B;
        }

        private bool LaserAimingOn = false;
        private void LaserAimingOnHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            LaserAimingOn = Args.State == eDigitalState.True;
        }

        private bool IsPaused = false;
        private void IsPausedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            IsPaused = Args.B;
        }

        private bool IsAborted = false;
        private void IsAbortedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            IsAborted = Args.B;
            if (IsAborted)
                CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.EnableDataLogging, new BoolArgs(false)));
        }

        private bool SystemUnsafe = false;
        private void SystemUnsafeHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            SystemUnsafe = Args.B;
        }

        private bool EStopPressed = false;
        private void EStopPressedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (EStopPressed != Args.B)                            // Got a change
            {
                EStopPressed = Args.B;
            }
        }

        private enum eWireState { NotWelding, Welding, NoContact, BalledUp };
        private eWireState WireState = eWireState.NotWelding;
        private object WireLock = new object();
        private Stopwatch NoContactTime = new Stopwatch();
        private bool WireInContact;
        private void WireInContactHandler(IDescribe sender, GatedEventBase thisEvent, BoolArgs args)
        {
            Logger.WriteDebug($"BuildControl, WireInContact: {args.B}, State: {WireState}");
            if (args.B != WireInContact)
            {
                lock (WireLock)
                {
                    WireInContact = args.B;
                    if (PrinterState == MainState.PRINTING)
                    {
                        switch (WireState)
                        {
                            case eWireState.NotWelding:
                                if (!Settings.CheckWireInContact)
                                    Logger.WriteDebug("CheckWireInContact setting false");
                                else if (!Messenger101.GetRegister<bool>(Registers.Controller101.CHECK_WIRE_CONTACT))
                                    Logger.WriteDebug("CheckWireInContact register false");
                                else if (WireInContact && !GcodeBase.DryRunMode)
                                    WireState = eWireState.Welding;
                                break;
                            case eWireState.Welding:
                                if (!WireInContact)
                                {
                                    WireState = eWireState.NoContact;
                                    NoContactTime.Reset();
                                    NoContactTime.Start();
                                }
                                break;
                            case eWireState.NoContact:
                                if (WireInContact)
                                {
                                    NoContactTime.Reset();
                                    WireState = eWireState.Welding;
                                }
                                break;
                            case eWireState.BalledUp:
                                if (PrinterState != MainState.PRINTING)
                                    WireState = eWireState.NotWelding;
                                break;
                        }
                    }
                }
                Logger.WriteDebug($"Ending state: {WireState}");
            }
        }

        private void CheckWireInContact()
        {
            lock (WireLock)
            {
                Logger.WriteDebug($"CheckWireInContact, State: {WireState}, elapsed: {NoContactTime.ElapsedMilliseconds}");
                if (!Messenger101.GetRegister<bool>(Registers.Controller101.CHECK_WIRE_CONTACT))
                    WireState = eWireState.NotWelding;
                else
                {
                    if (WireState == eWireState.NoContact)
                    {
                        if (NoContactTime.ElapsedMilliseconds >= Settings.MaxWireNoContactTime)
                        {
                            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.IsAborted, new BoolArgs(true)));
                            WireState = eWireState.BalledUp;
                            var msg = $"Wire lost contact with part, build terminated";
                            RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.WireLostContact, ModelNames.BuildControl, msg));
                        }
                    }
                }
            }
        }

        protected override void Dispose(bool IsDisposing)
        { }
    }
}
