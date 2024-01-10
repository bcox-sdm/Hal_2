using CommonApp;
using CommonApp.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Essentium3D.DeD.Settings;
using System.Threading;
using Essentium3D.Support.Interfaces;
using Essentium3D.Agito.Core;
using Essentium3D.ModelLibrary.Printer.Client;
using Essentium3D.ModelLibrary;
using Essentium3D.DeD.Interfaces;
using Common.Events;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using System.IO;

namespace Essentium3D.DeD.Models
{
    public abstract class DeDProductBase : AgitoCncMachineBase
    {
        #region Members
        protected double _totalProbeSamples = 1;
        protected double _currentProbeSample = 0;
        protected double _totalCalibrationStages = 1;
        protected double _currentCalibrationStage = 0;
        protected double _totalHeadsCalibrating = 1;
        protected double _currentHeadCalibrating = 0;
        protected string _resultsDir = "";


        protected IToolhead _currentToolhead => _toolHeads[ActiveToolHeadId];   //TODO: Remove Local
        protected ManualResetEvent _mre = new ManualResetEvent(true);
        protected List<IToolhead> _toolHeads = new List<IToolhead>(); 
        #endregion


        #region DED.Toolhead

        public int ActiveToolHeadId { get; set; }
        public List<IToolhead> ToolHeads { get; private set; }
        public IToolhead CurrentToolHead => _currentToolhead;
        /// <summary>
        /// Contains all parameters related to bed control
        /// </summary>
        public IBedSettings BedSettings { get; set; }
        public List<IToolAlarm> ToolHeadAlarmsList { get; } = new List<IToolAlarm>();

        /// <summary>
        /// Returns involved toolheads on a gcode file
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public List<int> GetInvolvedToolheadsOnGcode(string gcode)
        {
            var involvedToolheads = new List<int>();

            int currentToolhead = 0;

            if (!File.Exists(gcode))
                return involvedToolheads;

            using (FileStream fs = File.Open(gcode, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (BufferedStream bs = new BufferedStream(fs))
            using (StreamReader sr = new StreamReader(bs))
            {
                string s;
                while ((s = sr.ReadLine()) != null)
                {
                    s = s.Trim();
                    if (s.StartsWith(";"))
                        continue;

                    //TODO: Parse to support N number of toolheads

                    if (s.Contains(';'))
                    {
                        s = s.Split(";")[0];
                    }

                    if (s.StartsWith("T0"))
                    {
                        currentToolhead = 0;
                    }

                    if (s.StartsWith("T1"))
                    {
                        currentToolhead = 1;
                    }

                    if (s.StartsWith("G") && s.Contains('E') && !involvedToolheads.Contains(currentToolhead))
                    {
                        if (!involvedToolheads.Contains(currentToolhead))
                        {
                            involvedToolheads.Add(currentToolhead);
                        }
                    }


                }
            }
            return involvedToolheads;

        }
        public abstract bool UnloadToolhead(int toolheadId, double tempRef, double speed, double length);
        public abstract bool LoadToolhead(int toolheadId, double tempRef, double speed, double length);
        public abstract bool EnableHeaterAndWaitTemperature(int toolheadId, double tempRef);
        public abstract bool EnableHeaterWithoutWaitToReachTemperature(int toolheadId, double tempRef);

        /// <summary>
        /// UserParameters
        /// </summary>
        public void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false)
        {
            var X = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.X];
            var Y = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.Y];
            var Z = _currentToolhead.Z.Position + _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.Z];

            if (retractExtruder)
            {
                var eSpeed = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.ESpeed];

                CurrentToolHead.Extruder.MoveRelative(Directions.NEGATIVE, CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.E], eSpeed);
            }

            var prevXYSpeed = XYSpeed;
            var prevZSpeed = ZSpeed;

            XYSpeed = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.XYSpeed];
            ZSpeed = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.ZSpeed];

            MoveToPoint(X, Y, Z, true);

            XYSpeed = prevXYSpeed;
            ZSpeed = prevZSpeed;
        }

        /// <summary>
        /// ToolHeadStatusList
        /// </summary>
        public List<IToolStatus> ToolHeadStatusList { get; protected set; } = new List<IToolStatus>();

        public override void PushPrintState()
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
            _axesPrintPositions.Enqueue(Z.Position);
        }

        public override void MoveToPoint(double x, double y, double z, bool safeZFirst = false) //TODO: 
        {
            CurrentToolHead.Z.MoveAbsolute(z, ZSpeed);
            while (safeZFirst & CurrentToolHead.Z.IsInMotion)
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
            CurrentToolHead.X.MoveAbsolute(x, XYSpeed);
            CurrentToolHead.Y.MoveAbsolute(y, XYSpeed);
        }
        #endregion

        #region Properties
        public override bool IsHoming
        {
            get
            {
                var isHoming = false;
                _toolHeads.ForEach(t => isHoming |= t.IsHoming);

                return isHoming;
            }
        }

        public override bool IsHomeSuccessful => base.IsHomeSuccessful;
        public override double PrintProgress => throw new NotImplementedException();
        public override bool IsPaused { get => Messenger101.GetRegister<bool>(Registers.Controller101.PRINT_PAUSED); set => Messenger101.SetRegister(Registers.Controller101.PRINT_PAUSED, value); }
        public override double DynamicZOffset { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public override double TopoDisipationDistance { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public override string ConfigFilePath => $"{FilePaths.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}";
        public bool IsSynchronized => Messenger101.GetRegister<bool>(Registers.Controller101.AXES_SYNCHRONIZE_Z);
        public int CNCFreeSpace => Controller101.CNCA.FreeSpace;
        public bool IsCalibrationTouchActive => Messenger101.GetRegister<bool>(Registers.Controller101.TOUCH_DONE_CAL);
        public override bool StepMode { get { return Controller101.CNCA.StepMode == ON_OFF.ON; } set { Controller101.CNCA.StepMode = value? ON_OFF.ON: ON_OFF.OFF; } }
        public override int FeedrateOverride { get { return Controller101.CNCA.Percents; } set { Controller101.CNCA.Percents = value; } }
        public bool IsTouchActive => Messenger101.GetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString());
        public CalibrationSettings CalibrationSettings { get; set; }
        public double CalibrationMinZ { get => Z0.ConvertToUserUnits(Controller101.GetRegister<int>(Registers.Controller101.MIN_Z_CAL)); set => Controller101.SetRegister(Registers.Controller101.MIN_Z_CAL, Z0.ConvertToCounts(value)); }
        public override TopoState TopoEnable { get => base.TopoEnable; set => base.TopoEnable = value; }
        public double CalibrationProgress => GetCalibrationStatus();
        public FileWatcherList<Point3D> BedMappingResults { get; set; } = new FileWatcherList<Point3D>();
        public FileWatcherList<GoToPoint> BedMappingPoints { get; set; } = new FileWatcherList<GoToPoint>();
        public bool zWasManuallyZeroed { get; set; }
        public IStatusItem<bool> CalibrationSensorStatus { get; protected set; }
        public IDigitalInput CalibrationSensor { get; protected set; }

        public IDedLaser Laser { get; protected set; }
        public IStatusItem<bool> LaserStatus { get; protected set; }
        public IStatusItem<bool> LaserWarningSignal { get; protected set; }
        public IStatusItem<bool> LaserErrorSignal { get; protected set; }

        #endregion

        #region Constructor

        public DeDProductBase()
        {
            CommonEvents.InitializeEvents(typeof(AppEvents));
        }

        #endregion Constructor

        #region Public Methods
        public override void AbortAll()
        {
            IsAborted = true;
            IsPaused = false;
            Laser.Abort();
            AbortCalibrationRoutine();
            //base.AbortAll();  Commented out the base call because we need to switch the definition of Heaters to a laser class. 
            MainAxes.ForEach(a => a.Abort());
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(e => e.Abort());
            Extruders.ForEach(e => e.Disable());
        }

        public override void AbortCalibrationRoutine()
        {
            _mre.Reset();

            if (IsCalibrationTouchActive)
            {

                // Reset position limits if aborted.
                SetDefaultLimits();

                CommonEvents.Processor.DoTask(new TaskEvent<BaseArgs>(this, AppEvents.MeasurePartDone));
            }
            Controller101.SetRegister(Registers.Controller101.START_TOUCH_ROUTINE_T0, false);
            Controller101.SetRegister(Registers.Controller101.START_TOUCH_ROUTINE_CAL, false);
        }

        public override void SetZLimits(bool inPrint = false)
        {
            double zLimitOffset = 0;
            double zBedMinPosition = 0;
            List<double> thZOffsets = new List<double>();

            // Get list of toolhead Z offsets. 
            ToolHeads.ForEach(th => thZOffsets.Add(th.Offsets[2]));

            if (inPrint)
            {

                zLimitOffset = thZOffsets.Min();
                zBedMinPosition = BedSettings.MinPositionOnPrint;
            }
            else
            {

                zLimitOffset = thZOffsets.Max();
                zBedMinPosition = BedSettings.MinPositionOnNonPrint;
            }

            //Z0.Disable();
            Z0.SetPositionLimits(zBedMinPosition, ToolHeads[0].Z.HomePosition);
            //Z0.Enable();
        }

        public double GetCalibrationTouchSample()
        {
            return Z0.ConvertToUserUnits(Controller101.GetRegister<int>(Registers.Controller101.SAMPLE_CAL));
        }
        public TriggerSourceType GetCalibrationTouchSource()
        {
            return (TriggerSourceType)(object)Controller101.GetRegister<int>(Registers.Controller101.PROBE_SOURCE_CAL);
        }

        public void StartCalibrationTouchRoutine()
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.SYNC_AXES_ERROR, ModelNames.BlTouch,
                                               "Start Cal Touch Routine: Z axis not syncronized."));
                return;
            }

            Logger.WriteDebug($"Starting Touch Routine");
            Z0.Enable();
            Controller101.SetRegister<int>(Registers.Controller101.Z_SEARCH_SPEED, Z0.ConvertToCounts(BedSettings.TouchFastSpeed));
            Controller101.SetRegister<int>(Registers.Controller101.LOW_SPEED, Z0.ConvertToCounts(BedSettings.TouchSlowSpeed));
            Controller101.SetRegister<bool>(Registers.Controller101.START_TOUCH_ROUTINE_CAL, true);
            Thread.Sleep(100); //Wait for subroutine to process
        }
        public override void BedMapping(int toolHead, double? CalibrationTemp, double? StandByTemp, CancellationToken canToken)
        {
            throw new NotImplementedException();
        }
        public override void BedHomeRoughTouch(double? CalibrationTemp, double? StandByTemp, CancellationToken canToken)
        {
            throw new NotImplementedException();
        }

        public override void CheckSystem()
        {
            base.CheckSystem();
        }

        public override void Connect()
        {
            if (!IsConnected)
                base.Connect();
        }

        public override void CreateAxes()
        {
            throw new NotImplementedException();
        }

        public override void CreateAxesList()
        {
            throw new NotImplementedException();
        }

        public override List<double> CreateBedMapDataTable(ErrorMapInputs ErrMapEncoder1, ErrorMapInputs ErrMapEncoder2, List<double> bedMapData, bool decayThirdDim = true)
        {
            throw new NotImplementedException();
        }

        public override void CreateCncAxes()
        {
            throw new NotImplementedException();
        }

        public override void CreateCommunicationPorts()
        {
            throw new NotImplementedException();
        }

        public override void CreateControllers()
        {
            throw new NotImplementedException();
        }

        public override void CreateGcodes()
        {

            base.CreateGcodes();
        }

        public override void CreateParameters()
        {
            throw new NotImplementedException();
        }

        public override void CreatePeripherals()
        {
            throw new NotImplementedException();
        }

        public override void CreateToolHead()
        {
            throw new NotImplementedException();
        }

        public override void DisableAll()
        {
            //base.DisableAll(); Commented out the base call because we need to switch the definition of Heaters to a laser class. 
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(a => a.Disable());
        }

        public override void Disconnect()
        {
            base.Disconnect();
        }

        public override void EnableAll()
        {
            //base.EnableAll(); Commented out the base call because we need to switch the definition of Heaters to a laser class. 
            MainAxes.ForEach(a => a.Enable());
            Extruders.ForEach(e => e.Enable());
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override void OpenLatestDataLog()
        {
            throw new NotImplementedException();
        }

        public override void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false)
        {
            var X = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.X];
            var Y = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.Y];
            var Z = _currentToolhead.Z.Position + _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.Z];

            if (retractExtruder)
            {
                var eSpeed = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.ESpeed];

                CurrentToolHead.Extruder.MoveRelative(Directions.NEGATIVE, CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.E], eSpeed);
            }

            var prevXYSpeed = XYSpeed;
            var prevZSpeed = ZSpeed;

            XYSpeed = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.XYSpeed];
            ZSpeed = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.ZSpeed];

            MoveToPoint(X, Y, Z, true);

            XYSpeed = prevXYSpeed;
            ZSpeed = prevZSpeed;
        }





        public override string ReportVendorSpecificError()
        {
            throw new NotImplementedException();
        }

        public override void ResetAxes()
        {
            // base.ResetAxes(); Calls to the heater are not compatable because its not a motor drive, its an io module.
            MainAxes.ForEach(a => a.Reset());
            Extruders.ForEach(a => a.Reset());
        }

        public override TopoState GetTopoState()
        {
            int isTopoEnabled = Controller101.GetRegister<int>(Registers.Controller101.ENABLE_TOPO);

            if (isTopoEnabled == 0) return TopoState.Disabled;
            if (isTopoEnabled == 1) return TopoState.Enabled;

            Logger.WriteError("The error map is reading something other than disabled or 3D map.");
            TopoEnable = TopoState.Disabled; // Disable it so that the user does not get stuck.
            return TopoState.Disabled;
        }
        public override void SetTopoState(TopoState state)
        {
            if (state == TopoState.Disabled)
            {
                Controller101.SetRegister(Registers.Controller101.ENABLE_TOPO, 0);
                Thread.Sleep(50);
                Controller101.SetRegister(Registers.Controller101.ERRMAP_TOOLHEAD, -1);
            }
            else if (state == TopoState.DisableHead)
            {
                Controller101.SetRegister(Registers.Controller101.ERRMAP_TOOLHEAD, -1);
            }
            else if (state == TopoState.Enabled)
            {
                Controller101.SetRegister(Registers.Controller101.ENABLE_TOPO, 1);
            }
            else if (state == TopoState.SetToT0)
            {
                Controller101.SetRegister(Registers.Controller101.ENABLE_TOPO, 1);
                Thread.Sleep(50);
                Controller101.SetRegister(Registers.Controller101.ERRMAP_TOOLHEAD, 0);
            }
            else if (state == TopoState.SetToT1)
            {
                Controller101.SetRegister(Registers.Controller101.ENABLE_TOPO, 1);
                Thread.Sleep(50);
                Controller101.SetRegister(Registers.Controller101.ERRMAP_TOOLHEAD, 1);
            }
        }

        /// <summary>
        /// True means the X and Y drives are enabled. False means disabled. 
        /// </summary>
        /// <returns></returns>
        public bool AreHWProtectBitsHigh()
        {
            var noErrorX = ((ToolHeads[0].X as Axis).HWProtectBits & HWProtectBits.STO_2) == HWProtectBits.NO_ERROR;
            var noErrorY = ((ToolHeads[0].Y as Axis).HWProtectBits & HWProtectBits.STO_2) == HWProtectBits.NO_ERROR;
            var noError = noErrorX && noErrorY;

            return !noError;
        }
        public bool CommutateMainAxes(ComtMode comtMode)
        {
            if (AreHWProtectBitsHigh())
            {
                Logger.WriteError("Commutation can not run while power to motor drives is disabled.");

                return false;
            }
            else
            {
                // Give time for power to settle before commutating
                Thread.Sleep(1000);

                DisableEvents |= HseEvents.AXES_NON_CRITICAL_ERROR;

                AgitoDEDToolAlarms thAlarm0 = (AgitoDEDToolAlarms)ToolHeadAlarmsList[0];

                if (thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE) && thAlarm0.StatRegY.Value.HasFlag(StatReg.COMMUTATION_DONE))
                    return true; // Do not commutate if not needed.

                // Only need to do for T0 because T1 shares the same xy axes. 
                if (!thAlarm0.StatRegX.Value.HasFlag(StatReg.COMMUTATION_DONE))
                {
                    (T0.X as AgitoMainAxis).CommutationMode = comtMode;
                    (T0.X as AgitoMainAxis).StartCommutation();
                }
                if (!thAlarm0.StatRegY.Value.HasFlag(StatReg.COMMUTATION_DONE))
                {
                    (T0.Y as AgitoMainAxis).CommutationMode = comtMode;
                    (T0.Y as AgitoMainAxis).StartCommutation();
                }


                Logger.WriteDebug("Commutating XY Axes.");

                while (T0.IsCommutating)
                {
                    Thread.Sleep(500);
                    Logger.WriteDebug("Waiting for Commutation.");
                }

                bool comtSuccessful = true;

                if (ToolHeads[0].X.IsCommutated)
                {
                    Logger.WriteDebug($" X0 Commutation Successful");
                }
                else
                {
                    Logger.WriteError($" X0 Commutation Failed");
                    comtSuccessful &= false;
                }
                if (ToolHeads[0].Y.IsCommutated)
                {
                    Logger.WriteDebug($" Y0 Commutation Successful");
                }
                else
                {
                    Logger.WriteError($" Y0 Commutation Failed");
                    comtSuccessful &= false;
                }

                DisableEvents &= ~HseEvents.AXES_NON_CRITICAL_ERROR;

                // Return true if succesfully commutated or false if not. 
                if (comtSuccessful)
                    return true;
                else
                    return false;
            }
        }

        #endregion

        #region Private Methods
        private double GetCalibrationStatus()
        {
            return ((_currentCalibrationStage + _currentProbeSample / _totalProbeSamples) / _totalCalibrationStages + _currentHeadCalibrating) / _totalHeadsCalibrating;
        }
        #endregion
    }
}
