using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.DeD.Models;

namespace Essentium3D.DeD.Models.BuildControl
{
    public class BuildControl : ModelBase
    {
        private BuildControlSettings Settings;

        #region ControllerProperties

        private DeDProduct _product;

        #endregion ControllerProperties

        public BuildControl(string Name, string ConfigFile) : base(Name)
        {
            Settings = BuildControlSettings.Load(ConfigFile);

            GatedEventBase.Subscribe(AppEvents.SelectFile, SelectFileHandler);
            GatedEventBase.Subscribe(AppEvents.Print, PrintHandler);
            GatedEventBase.Subscribe(AppEvents.ArgonValveOpen, ArgonValveOpenHandler);
            GatedEventBase.Subscribe(CommonEvents.Abort, AbortHandler);
            GatedEventBase.Subscribe(CommonEvents.IsAborted, IsAbortedHandler);
        }

        private int CurrentLayer;
        private void PrintHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            var ArgonValveAlreadyOpen = ArgonValveOpen;
            CommonEvents.Processor.DoTask(new TaskEvent<PrinterStateArgs>(this, CommonEvents.PrinterState, new PrinterStateArgs(Internal.Domain.Enums.MainState.PRINTING),
                                          new TaskEvent<BoolArgs>(this, AppEvents.ArgonValveOpen, new BoolArgs() { B = true })));
            if (!ArgonValveAlreadyOpen)
                Thread.Sleep(Settings.GasValveOpenDelay);           // Allow flow to start before starting a print

            _product.StepMode = false;
            _product.FeedrateOverride = 100;

            _product.ActiveToolHeadId = 0;
            CurrentLayer = 1;

            Task.Run(() =>
            {
                while (CurrentLayer <= LayerCount)
                {
                    _product.FileName = _product.LayerFileName(CurrentLayer);

                    if (IsAborted)
                        break;

                    if (cbAutoStartStop.Checked)
                        _product.StartDataLogging();

                    if (_product.IsPaused)
                    {
                        RestartCNC();
                    }
                    else
                    {
                        StartCNC();
                    }
                    bool segmentsRemain = true;
                    bool isprinting = _product.IsCnCRunning;
                    int i = 0;
                    while (isprinting)
                    {
                        try
                        {
                            if (segmentsRemain)
                            {
                                segmentsRemain = _product.FillBuffer(1000);
                            }

                            if (IsAborted)
                                break;

                            if ((i & 1) == 1)
                            {
                                Logger.WriteDebug($"{_product.ReportExtruderRegisters()}");
                                Logger.WriteInfo(_product.ReportPrintProgress());
                            }
                            i = (i + 1) % 60; //Log every minute
                                              //if (i == 0)
                                              //{
                                              //    Logger.WriteInfo($"{_product.ReportPrintProgress()}");
                                              //}
                            isprinting = _product.IsCnCRunning;


                            Thread.Sleep(_product.CncSettings.PrintLoopPeriod ?? 1000);
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError($"Caught Exception in Print Loop: {ex} {ex.StackTrace} {ex.InnerException}");
                            if (cbAutoStartStop.Checked)
                                _product.StopDataLogging();
                        }
                    }

                    this.Invoke((Action)(() =>
                    {
                        tbarLaserOverride.Value = (int)_product.Laser.PowerOverride;
                    }));

                    Logger.WriteDebug($"{_product.ReportExtruderRegisters()}");

                    StopCNC();

                    if (CurrentLayer != LayerCount && !IsAborted && !_product.CheckAxesErrors())
                    {
                        _product.AdjustZOffset();

                        this.Invoke((Action)(() =>
                        {
                            tbT0offsetZ.Text = $"{_product.ToolHeads[0].Offsets[2]:F3}";
                            tbT0offsetZ?.Update();
                        }));
                    }

                    CurrentLayer++;

                    // Put things in here that need to happen on exiting a print.
                    if (cbAutoStartStop.Checked)
                        _product.StopDataLogging();
                }

                Logger.WriteInfo($"Finished on:\n {_product.ReportPrintProgress()}");

                _wireCounter += _product.ToolHeads[0].Extruder.Position;


                if (ArgonValveOpen)
                {
                    Thread.Sleep(2000);                             // Arbitrary wait time for cooling before turning off argon flow

                    CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.ArgonValveOpen, new BoolArgs() { B = false }));
                }

            });
        }

        public string LayerFileName(int layer) { return $"{FileSourceNoExtension}, Layer {layer}.gcode"; }

        private bool BeforeCommandsDone = false;
        private bool AfterCommandsDone = false;
        private List<string> FirstTrace;
        private List<string> BeforeTrace;
        private List<string> AfterTrace;

        private void ReadSpecialCommands(int layer)
        {
            if (layer == 1)
            {
                string filename = Path.Combine(_product.ConfigFilePath, $"Commands before first trace.gcode");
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

            if (!BeforeCommandsDone)
            {
                string filename = Path.Combine(_product.ConfigFilePath, $"Layer {layer} commands before each trace.gcode");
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
                string filename = Path.Combine(_product.ConfigFilePath, $"Layer {layer} commands after each trace.gcode");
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
        public void SelectFileHandler(IDescribe Sender, GatedEventBase ThisEvent, StringArgs Args)
        {
            var filePath = Args.S;
            var delimiters = new char[] { ' ', ',' };
            var file = Path.GetFileName(filePath);
            FileSourceNoExtension = Path.GetFileNameWithoutExtension(filePath);
            StreamReader In = new StreamReader(filePath);

            // Create destination folder for layer files
            _product.FileDirectory = Path.Combine(Path.GetDirectoryName(filePath), $"{FileSourceNoExtension}_{DateTime.Now.ToString("yyyy-MM-dd_HH-mm")}");
            if (Directory.Exists(_product.FileDirectory))
                Directory.Delete(_product.FileDirectory, true); // Delete old files to avoid confusion
            Thread.Sleep(200);
            Directory.CreateDirectory(_product.FileDirectory);

            // Create separate layer files
            bool FoundFirstLayer = false;
            bool ReadyToStartTrace = false;                     // Not ready for first trace until move to origin
            bool DidFirstTrace = false;
            BeforeCommandsDone = false;
            AfterCommandsDone = false;
            LayerCount = 1;
            ReadSpecialCommands(LayerCount);
            var OutfileName = Path.Combine(_product.FileDirectory, LayerFileName(LayerCount));
            StreamWriter Out = new StreamWriter(OutfileName, false);
            while (!In.EndOfStream)
            {
                string s = In.ReadLine();
                string sLower = s.ToLower();
                string[] tokens = sLower.Split(' ');
                if (sLower.StartsWith("g1 e"))                  // Delete extuder-only motion
                {
                    continue;
                }
                else if (tokens[0] == "g1" && tokens.Length >= 4)
                {                                               // Movement command
                    if (tokens[3].Length > 0)
                    {
                        if (tokens[3].StartsWith('e') && ReadyToStartTrace)
                        {
                            if (!DidFirstTrace)
                            {
                                DidFirstTrace = true;
                                foreach (var item in FirstTrace)
                                {
                                    Out.WriteLine(item);            // First line in trace (s) will be added below
                                }
                            }
                            else
                            {
                                foreach (var item in BeforeTrace)
                                {
                                    Out.WriteLine(item);            // First line in trace (s) will be added below
                                }
                            }
                            ReadyToStartTrace = false;
                        }
                        else if (tokens[3].StartsWith('f'))         // Either a move or the last segment of a weld
                        {
                            string FeedrateStr = tokens[3].Substring(1, tokens[3].Length - 1);
                            if (int.TryParse(FeedrateStr, out int Feedrate))
                            {
                                if (Feedrate < 2000)                // Finishing a weld
                                {
                                    int i = s.IndexOf('F');
                                    Out.WriteLine($"{s.Substring(0, i)}E-{Settings.TraceEndWireRetraction:F2} {s.Substring(i, s.Length - i)}");
                                    foreach (var item in AfterTrace)
                                    {
                                        Out.WriteLine(item);
                                    }
                                    continue;                       // Already added line read
                                }
                                else                                // Starting a move
                                {
                                    ReadyToStartTrace = true;
                                }
                            }
                        }
                    }
                }
                else if (tokens.Length == 6)                        // Target line looks like this:   ; Layer 1, Z = 0.300
                {
                    if (tokens[0] == ";" && tokens[1] == "layer" && tokens[3] == "z")
                    {
                        if (FoundFirstLayer)                        // Ignore first layer label to put header in first layer file
                        {
                            Out.Close();
                            Out = new StreamWriter(Path.Combine(_product.FileDirectory, LayerFileName(++LayerCount)), false);
                            ReadSpecialCommands(LayerCount);
                        }
                        else
                            FoundFirstLayer = true;
                    }
                }
                Out.WriteLine(s);
            }
            In.Close();
            Out.Close();
            CommonEvents.Processor.AddTask(new TaskEvent<Int2String2Args>(this, AppEvents.SelectFileResponse, new Int2String2Args() { I = LayerCount, S = filePath }));
        }

        public void StartCNC()
        {
            IsPaused = false;
            // File Conversion
            Logger.WriteDebug("Converting Gcode...");
            string fileToProcess = Path.Combine(FileDirectory, FileName);
            _gcodeSegmentStreamer = new GcodeSegmentStreamer(fileToProcess, _toolHeads, CncSettings, BedSettings, LaserSettings, Codes);


            // Buffer Preparation
            Controller101.CNCA.Clear();
            Controller101.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            Logger.WriteDebug($"Initial Buffer size: {CNCFreeSpace}, number of GCodeLines = {_gcodeSegmentStreamer.TotalGcodeLines}");
            _gcodeTotal = _gcodeSegmentStreamer.TotalGcodeLines;

            Logger.WriteDebug($"Downloading Segments...");
            FillBuffer(CncSettings.ComputerBufferSize);
            Logger.WriteDebug($"After Preload Buffer size: {CNCFreeSpace}, number of Remaining Lines = {_gcodeSegmentStreamer.TotalGcodeLines - _gcodeSegmentStreamer.LastProcessedGcodeLine}");

            Controller101.CNCA.Start();
        }

        public void RestartCNC()
        {
            PopPrintState();
            PauseCNC();

            IsPaused = false;

            // Buffer Preparation (without clear)
            Controller101.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            _toolHeads.ForEach(t => t.Extruder.Enable());
            Controller101.CNCA.Start();

            foreach (AgitoToolheadBase t in _toolHeads)
            {
                t.Extruder.PopRegisters(usePTP: false);
            }

            Thread.Sleep(200);

            ResumeCNC();
        }

        public void PopPrintState()
        {
            // Do XY motions first
            foreach (AgitoToolheadBase t in _toolHeads)
            {
                double xPos = _axesPrintPositions.Dequeue();
                double yPos = _axesPrintPositions.Dequeue();
                double hSet = _axesPrintPositions.Dequeue();

                // Heat up
                t.Heater.SetTemp(hSet);

                // Move
                t.X.MoveAbsolute(xPos, XYSpeed);
                t.Y.MoveAbsolute(yPos, XYSpeed);
            }

            // Wait for everything
            foreach (AgitoToolheadBase t in _toolHeads)
            {
                SpinWait.SpinUntil(() => !t.IsInMotion, 60 * 1000);
                SpinWait.SpinUntil(() => IsHeaterAtTemp(5, t.GetId()), 60 * 1000);
            }

            // Do Z motion last
            Z0.MoveAbsolute(_axesPrintPositions.Dequeue(), ZSpeed);
            SpinWait.SpinUntil(() => !Z0.IsInMotion, 60 * 1000);
        }

        public override void StopCNC()
        {
            IsPaused = false;
            Logger.WriteDebug("Stopping CNC...");
            _gcodeSegmentStreamer.Close();

            Controller101.CNCA.StopCNC();
        }

        private bool ArgonValveOpen = false;
        private void ArgonValveOpenHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            ArgonValveOpen = Args.B;
        }

        private void AbortHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            _product.AbortAll();
            Logger.WriteInfo("Aborted");
            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.IsAborted, new BoolArgs() { B = true }));
        }

        private bool IsAborted = false;
        private void IsAbortedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            IsAborted = Args.B;
        }

        protected override void Dispose(bool IsDisposing)
        { }
    }
}
