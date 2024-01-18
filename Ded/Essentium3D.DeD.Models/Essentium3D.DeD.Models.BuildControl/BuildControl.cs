using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.DeD.Models;
using Essentium3D.DeD.Models.GCode;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;

namespace Essentium3D.DeD.Models.BuildControl
{
    public class BuildControl : ModelBase
    {
        private BuildControlSettings Settings;

        #region ControllerProperties


        #endregion ControllerProperties

        public BuildControl(string Name, string ConfigFile) : base(Name)
        {
            Settings = BuildControlSettings.Load(ConfigFile);

            GatedEventBase.Subscribe(AppEvents.SelectFile, SelectFileHandler);
            GatedEventBase.Subscribe(AppEvents.Print, PrintHandler);
            GatedEventBase.Subscribe(AppEvents.ArgonValveOpen, ArgonValveOpenHandler);
            GatedEventBase.Subscribe(CommonEvents.IsPaused, IsPausedHandler);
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

            CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.AgitoStepMode, new BoolArgs() { B = false },
                                           new TaskEvent<IntArgs>(this, CommonEvents.AgitoFeedrateOverride, new IntArgs() { I = 100 },
                                           new TaskEvent<IntArgs>(this, CommonEvents.ActiveToolhead, new IntArgs() { I = 0 }))));

            CurrentLayer = 1;
            var ToolHeads = new List<IToolhead>() { Toolhead0 };

            Task.Run(() =>
            {
                while (CurrentLayer <= LayerCount)
                {
                    string FileToProcess = Path.Combine(FileDirectory, LayerFileName(CurrentLayer));

                    if (IsAborted)
                        break;

                    TaskEventBase Task = new TaskEvent<BoolArgs>(this, CommonEvents.AgitoStepMode, new BoolArgs() { B = false },
                                         new TaskEvent<BoolArgs>(this, CommonEvents.EnableDataLogging, new BoolArgs() { B = true }));

                    AutoResetEvent StillPrinting = new AutoResetEvent(false);
                    if (IsPaused)
                    {
                        Task.AddAsLastTask(new TaskEvent<BaseArgs>(this, CommonEvents.RestartCNC, null,
                                           new TaskEvent<WaitForEventArgs>(this, CommonEvents.WaitForCNC, new WaitForEventArgs(StillPrinting))));
                    }
                    else
                    { 
                        GcodeSegmentStreamer PrintInfo = new GcodeSegmentStreamer(FileToProcess, ToolHeads, Settings.CncSettings);
                        Task.AddAsLastTask(new TaskEvent<CNCStartArgs>(this, CommonEvents.StartCNC, new CNCStartArgs(PrintInfo),
                                           new TaskEvent<WaitForEventArgs>(this, CommonEvents.WaitForCNC, new WaitForEventArgs(StillPrinting))));
                    }

                    if (CurrentLayer != LayerCount && !IsAborted)
                    {
                        Task.AddAsLastTask(new TaskEvent<BoolArgs>(this, AppEvents.AdjustZOffset, new BoolArgs() { B = false }));
                    }

                    CommonEvents.Processor.AddTask(Task);


                    CurrentLayer++;

                    // Put things in here that need to happen on exiting a print.
                    CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, CommonEvents.EnableDataLogging, new BoolArgs() { B = false }));
                }

                _wireCounter += Toolhead0.Extruder.Position;


                if (ArgonValveOpen)
                {
                    Thread.Sleep(2000);                             // Arbitrary wait time for cooling before turning off argon flow

                    CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.ArgonValveOpen, new BoolArgs() { B = false }));
                }

            });
        }

        private double LastPartHeight = 0;
        private AutoResetEvent WaitForMeasurement = new AutoResetEvent(false);
        /// <summary>
        /// AdjustZOffset - Measure part height and set offset from ideal height specified
        /// </summary>
        public void AdjustZOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            // from prior call (double ToolOffset = double.MaxValue, bool ManualMeasurement = false)

            bool ManualMeasurement = Args.B;

            if (!IsSynchronized)
            {
                var message = $"AdjustZOffset: Z axis not synchronized.";
                RaiseErrorEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.SYNC_AXES_ERROR, ModelNames.BlTouch, message));
                return;
            }

            if (Toolhead0.IsInMotion)
                throw new Exception("Still in motion at beginning");


            var SaveX = Toolhead0.X.Position;
            var SaveY = Toolhead0.Y.Position;
            var SaveZ = Toolhead0.Z.Position;

            try
            {
                if (ManualMeasurement)
                {
                    double[] SamplePoint;
                    SamplePoint = new double[3];
                    SamplePoint[0] = SaveX - Toolhead0.Offsets[0];// Make sample point current position relative to origin
                    SamplePoint[1] = SaveY - Toolhead0.Offsets[1];

                    CalibrationMinZ = SaveZ - 20;                       // Permit larger movement when requested by hand
                    MeasureOneHeight(SamplePoint);
                }
                else
                {
                    CalibrationMinZ = SaveZ - 2;                        // Only permit small movement past where it was last printing to avoid collisions.
                    var SamplePoints = GcodeSegmentStreamer.SamplingPoint();
                    if (SamplePoints.Count == 0)                        // No printing on that layer, so no need to adjust offset
                        return;

                    var SampleHeights = new List<double>();
                    foreach (var samplePoint in SamplePoints)
                    {
                        MeasureOneHeight(samplePoint);
                        SampleHeights.Add(PartHeight);
                    }
                    var average = SampleHeights.Average();
                    double Outlier = SampleHeights[0];
                    if (SampleHeights.Count > 2)
                    {
                        string s = "";
                        foreach (double value in SampleHeights)
                        {
                            s += $"{value:F4}, ";
                            if (value - average > Outlier - average)
                                Outlier = value;
                        }
                        SampleHeights.Remove(Outlier);
                        average = SampleHeights.Average();
                        Logger.WriteDebug($"Final PartHeight: {average}, Outlier: {Outlier}, Sequence: {s.Substring(0, s.Length - 2)}");
                    }
                    PartHeight = average;
                }

                if (IsAborted)
                    return;

                Logger.WriteDebug($"Moving x,y {SaveX:F3}, {SaveY:F3}");
                _product.CurrentToolHead.X.MoveAbsolute(SaveX, CalibrationSettings.RoutineXYSpeed);
                Toolhead0.Y.MoveAbsolute(SaveY, CalibrationSettings.RoutineXYSpeed);

                if (MotionResult(eMotionAxis.X | eMotionAxis.Y))
                    throw new Exception("Error moving back to original position");

                if (GetAxisFault() || PartHeight > 500 || PartHeight <= 0 || Double.IsNaN(PartHeight) || IsAborted)
                    throw new Exception("Error measuring part surface");

                if (!ManualMeasurement && (Math.Abs(LastPartHeight - PartHeight) > 2))
                {                                                   // If measurement fails, we might hit the head.  Don't proceed if we get something too off from last time
                    throw new Exception($"Current height, {PartHeight}, is too different from last height, {LastPartHeight}");
                }

                LastPartHeight = PartHeight;

                // Set new z offset
                Toolhead0.Offsets[2] = PartHeight + Toolhead0.Settings.ToolOffset;
                Logger.WriteInfo($"Setting initial offset: {Toolhead0.Offsets[2]:F3}, ToolOffset:{Toolhead0.Settings.ToolOffset}, PartHeight: {PartHeight}");
                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.ZOffset, new DoubleArgs() { D = Toolhead0.Offsets[2] }));

                if (IsAborted)
                    return;

                Toolhead0.Z.MoveAbsolute(Toolhead0.Offsets[2], CalibrationSettings.RoutineZSpeed);
                if (MotionResult(eMotionAxis.Z))
                    throw new Exception("Error moving Z back to start");
            }
            catch (Exception ex)
            {
                string s = $"Error measuring Z Offset: {ex.Message}";
                Logger.WriteError(s);
                var message = $"Touch Routine T{ActiveToolHeadId} {s}";
                IsAborted = true;
                RaiseErrorEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BlTouch, message));
            }
            finally
            {
                CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartDone));
            }
        }

        private bool MeasureOneHeight(double[] SamplePoint)
        {
            if (IsAborted)
                return false;

            Logger.WriteDebug($"Moving x,y {SamplePoint[0] + Toolhead0.Offsets[0] - PartHeightSensorXOffset:F3}, {SamplePoint[1] + Toolhead0.Offsets[1] - PartHeightSensorYOffset:F3}");

            if (IsAborted)
                return false;

            Toolhead0.X.MoveAbsolute(SamplePoint[0] + Toolhead0.Offsets[0] - PartHeightSensorXOffset, Toolhead0.RoutineXYSpeed);
            Toolhead0.Y.MoveAbsolute(SamplePoint[1] + Toolhead0.Offsets[1] - PartHeightSensorYOffset, CalibrationSettings.RoutineXYSpeed);
            if (MotionResult(eMotionAxis.X | eMotionAxis.Y))
                throw new Exception("Error moving to touch Sensor");

            if (IsAborted)
                return false;

            WaitForMeasurement.Reset();
            CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartPrepare, new BaseArgs(),
                                          new TaskEvent<DoubleArgs>(this, AppEvents.MeasurePartHeight, new DoubleArgs() { D = CurrentToolHead.Z.Position })));
            if (!WaitForMeasurement.WaitOne(10000))             // Use Timeout, critical error will toggle IsAborted, which will trigger this AutoResetEvent 
            {
                var Args = new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BlTouch, "Measure part height did not complete on time");
                CommonEvents.Processor.AddTask(HseEventArgs.Task(this, Args));
                return false;
            }

            Logger.WriteDebug("Done");

            if (GetAxisFault() || IsAborted)
                throw new Exception("Error measuring part surface");

            Logger.WriteInfo($"Sample @ ({SamplePoint[0]:F3}, {SamplePoint[1]:F3}): {PartHeight:F3}");

            return true;
        }

        */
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
                string filename = Path.Combine(ConfigFilePath, $"Commands before first trace.gcode");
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
                string filename = Path.Combine(ConfigFilePath, $"Layer {layer} commands before each trace.gcode");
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
                string filename = Path.Combine(ConfigFilePath, $"Layer {layer} commands after each trace.gcode");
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
                Directory.Delete(FileDirectory, true); // Delete old files to avoid confusion
            Thread.Sleep(200);
            Directory.CreateDirectory(FileDirectory);

            // Create separate layer files
            bool FoundFirstLayer = false;
            bool ReadyToStartTrace = false;                     // Not ready for first trace until move to origin
            bool DidFirstTrace = false;
            BeforeCommandsDone = false;
            AfterCommandsDone = false;
            LayerCount = 1;
            ReadSpecialCommands(LayerCount);
            var OutfileName = Path.Combine(FileDirectory, LayerFileName(LayerCount));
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
                            Out = new StreamWriter(Path.Combine(FileDirectory, LayerFileName(++LayerCount)), false);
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

        private double PartHeight;
        private void PartHeightHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            PartHeight = Args.D;
            //bdc WaitForMeasurement.Set();
        }

        private double PartHeightSensorXOffset;
        private void PartHeightSensorXOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            PartHeightSensorXOffset = Args.D;
        }

        private double PartHeightSensorYOffset;
        private void PartHeightSensorYOffsetHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            PartHeightSensorYOffset = Args.D;
        }

        private bool ArgonValveOpen = false;
        private void ArgonValveOpenHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            ArgonValveOpen = Args.B;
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
        }

        protected override void Dispose(bool IsDisposing)
        { }
    }
}
