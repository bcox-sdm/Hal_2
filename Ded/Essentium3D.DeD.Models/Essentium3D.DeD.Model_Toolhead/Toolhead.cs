using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.DeD.Model_Toolhead.Settings;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Agito;

namespace DeD.Model_Toolhead
{
    public enum ErrorCodes
    {
        PlaceHolder = 1000,
        IncompatibleController = 1001,
    }

    public class Toolhead : ModelBase
    {
        private ToolheadSettings ToolheadSettings;

        private bool GantrySetupDone = false;

        private ToolheadBase Toolhead0;
        protected AgitoMainAxis X0 { get; set; }

        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        protected AgitoMainAxis Y0 { get; set; }

        /// <summary>
        /// Main T0 Gantry Axes
        /// </summary>
        protected AgitoMainAxis Z0 { get; set; }

        /// <summary>
        /// T0 Extruder
        /// </summary>
        protected AgitoExtruder E0 { get; set; }

        #region FOR PRODUCTS WITH SYNC BED 

        //public SyncBedSettings SyncBedParameters { get; set; }

        /// <summary>
        /// Bed Axes
        /// </summary>
        protected Axis Z2 { get; set; }

        /// <summary>
        /// Bed Axes
        /// </summary>
        protected Axis Z3 { get; set; }

        /// <summary>
        /// Synchronized Z axes: Z2, Z3
        /// </summary>
        internal List<Axis> SynchronizedAxes { get; set; }

        #endregion FOR PRODUCTS WITH SYNC BED 


        public Toolhead(string Name, string ConfigFile) : base(Name)
        {
            ToolheadSettings = ToolheadSettings.Load(ConfigFile) as ToolheadSettings;

            GatedEventBase.Subscribe(CommonEvents.ControllerInfo, ControllerInfoHandler);
            GatedEventBase.Subscribe(AppEvents.AdjustZOffset, AdjustZOffsetHandler);
            GatedEventBase.Subscribe(AppEvents.PartHeight, PartHeightHandler);
            GatedEventBase.Subscribe(AppEvents.PartHeightSensorXOffset, PartHeightSensorXOffsetHandler);
            GatedEventBase.Subscribe(AppEvents.PartHeightSensorYOffset, PartHeightSensorYOffsetHandler);

            CommonEvents.SoftInit.RegisterEventGate(this, SoftInitGateHandler);
        }

        private string ControllerName;
        private Controller Controller101;
        private Messenger Messenger101;
        private void ControllerInfoHandler(IDescribe Sender, GatedEventBase ThisEvent, ControllerInfoArgs Args)
        {
            ControllerName = Args.Controllers[0].Name;
            Controller101 = Args.Controllers[0] as Controller;
            if (Controller101 == null) 
            {
                var msg = $"Controller specified, {ControllerName}, is not compatible with this model";
                RaiseErrorEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.IncompatibleController, ModelNames.ToolHead0, msg));
            }
            else
            {
                Messenger101 = Controller101.Messenger;
                Build();
            }
        }

        // These const's are temporary, const strings below will be in a setup file
        private const string Port_X = "A";      // bdc temp
        private const string Port_Y = "B";      // bdc temp
        private const string Port_Z = "C";      // bdc temp
        private const string Port_E = "D";      // bdc temp

        private const string StatusMon = "Status";

        private void Build()
        {
            CreateAxes();

            var T0 = new ToolheadBase(new List<Axis> { X0, Y0, Z0, E0 }, E0, ToolheadSettings);
            List<MonitorItemBase> list = new List<MonitorItemBase>()
            {
                new MonitorItem<ConFlt>(ControllerName, StatusMon, Port_X, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.X, I2 = (int)x })),
                new MonitorItem<ConFlt>(ControllerName, StatusMon, Port_Y, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<ConFlt>(ControllerName, StatusMon, Port_Z, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<ConFlt>(ControllerName, StatusMon, Port_E, "ConFlt", x => (ConFlt)x, x => new TaskEvent<Int2String2Args>(this, CommonEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.Z, I2 = (int)x })),

                new MonitorItem<HWProtectBits>(ControllerName, StatusMon, Port_X, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x })),
                new MonitorItem<HWProtectBits>(ControllerName, StatusMon, Port_Y, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<HWProtectBits>(ControllerName, StatusMon, Port_Z, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.Z, I2 = (int)x })),
                new MonitorItem<HWProtectBits>(ControllerName, StatusMon, Port_E, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.E, I2 = (int)x })),

                new MonitorItem<StatReg>(ControllerName, StatusMon, Port_X, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x })),
                new MonitorItem<StatReg>(ControllerName, StatusMon, Port_Y, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<StatReg>(ControllerName, StatusMon, Port_Z, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.Z, I2 = (int)x })),
                new MonitorItem<StatReg>(ControllerName, StatusMon, Port_E, "StatReg", x => (StatReg)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.E, I2 = (int)x })),

                new MonitorItem<CiStatus_1>(ControllerName, StatusMon, Port_X, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x })),
                new MonitorItem<CiStatus_1>(ControllerName, StatusMon, Port_Y, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.Y, I2 = (int)x })),
                new MonitorItem<CiStatus_1>(ControllerName, StatusMon, Port_Z, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.Z, I2 = (int)x })),
                new MonitorItem<CiStatus_1>(ControllerName, StatusMon, Port_E, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent<IntIntArgs>(this, CommonEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.E, I2 = (int)x })),

               // new MonitorItem<int>(ControllerName, StatusMon, (this.Extruder as AgitoExtruder).JamDetectionCounter.Mnemonic, x => x, x => new TaskEvent<IntArgs>(this, CommonEvents.JammingCounter, new IntArgs() { I = x })),
            };

            TaskEventBase Task = new TaskEvent<CallBackArgs>(this, CommonEvents.CallBack, new CallBackArgs(SetupCompleteHandler));
                                                                    // Add routine to tell us when we are done
            foreach (var item in list)
            {
                Task = new TaskEvent<MonitorItemArgs>(this, CommonEvents.MonitorItem, new MonitorItemArgs(item), Task);
            }

            CommonEvents.Processor.AddTask(Task);
        }

        public void CreateAxes()
        {
            string _axisFilePath = $"{FilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}{FilePathCommon.AGITO_FOLDER}";

            X0 = new AgitoMainAxis(Settings.X0.Load($"{_axisFilePath}{FileNames.X}").Backup().Save().Cast(), Messenger101);
            Y0 = new AgitoMainAxis(Settings.Y0.Load($"{_axisFilePath}{FileNames.Y}").Backup().Save().Cast(), Messenger101);
            Z0 = new AgitoMainAxis(Settings.Z1.Load($"{_axisFilePath}{FileNames.Z}").Backup().Save().Cast(), Messenger101);
            Z2 = AxisFactory.Instance.Create($"{_axisFilePath}{FileNames.Z2}", Messenger101); //Z2 xml configuration file
            Z3 = AxisFactory.Instance.Create($"{_axisFilePath}{FileNames.Z3}", Messenger101); //Z3 xml configuration file
            E0 = new AgitoExtruder(Settings.E0.Load($"{_axisFilePath}{FileNames.E}").Backup().Save().Cast(), Messenger101);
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

        private bool SetupComplete = false;
        private void SetupCompleteHandler(object obj)
        {
            lock (this)
            {
                if (SoftInitGateRequested)
                    CommonEvents.SoftInit.ReleaseEvent(this);
                else
                    SetupComplete = true;
            }
        }

        private bool SoftInitGateRequested = false;
        private void SoftInitGateHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            lock (this)
            {
                if (SetupComplete)
                    CommonEvents.SoftInit.ReleaseEvent(this);
                else
                    SoftInitGateRequested = true;
            }
        }

        protected override void Dispose(bool Disposing)
        {
        }
    }
}
