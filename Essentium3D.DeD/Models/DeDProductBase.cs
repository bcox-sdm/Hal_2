using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.ModelLibrary;
using Essentium3D.ModelLibrary.Printer.Client;
using Essentium3D.DeD.Settings;
using System.Threading;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Support.Interfaces;
using Essentium3D.Agito.Core;
using Essentium3D.Hardware.Interfaces;
using Essentium3D.Hardware;
using Essentium3D.Hse.Settings;

namespace Essentium3D.DeD.Models
{
    public abstract class DeDProductBase : DeDRobotBase
    {
        #region Members
        protected double _totalProbeSamples = 1;
        protected double _currentProbeSample = 0;
        protected double _totalCalibrationStages = 1;
        protected double _currentCalibrationStage = 0;
        protected double _totalHeadsCalibrating = 1;
        protected double _currentHeadCalibrating = 0;
        protected string _resultsDir = "";
        #endregion

        #region Properties
        public override bool IsHoming => base.IsHoming;
        public override bool IsHomeSuccessful => base.IsHomeSuccessful;
        public override double PrintProgress => throw new NotImplementedException();
        public override bool IsPrintPaused { get => Messenger101.GetRegister<bool>(RegistersDeD.Controller101.PRINT_PAUSED); set => Messenger101.SetRegister(RegistersDeD.Controller101.PRINT_PAUSED, value); }
        public override double DynamicZOffset { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public override double TopoDisipationDistance { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public override string ConfigFilePath => $"{FilePaths.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}";
        public bool IsSynchronized => Messenger101.GetRegister<bool>(RegistersDeD.Controller101.AXES_SYNCHRONIZE_Z);
        public int CNCFreeSpace => Controller101.CNCA.FreeSpace;
        public bool IsCalibrationTouchActive => Messenger101.GetRegister<bool>(RegistersDeD.Controller101.TOUCH_DONE_CAL);
        public ON_OFF StepMode { get { return Controller101.CNCA.StepMode; } set { Controller101.CNCA.StepMode = value; } }
        public int FeedrateOverride { get { return Controller101.CNCA.Percents; } set { Controller101.CNCA.Percents = value; } }
        public bool IsTouchActive => Messenger101.GetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString());
        public CalibrationSettings CalibrationSettings { get; set; }
        public double CalibrationMinZ { get => Z0.ConvertToUserUnits(Controller101.GetRegister<int>(RegistersDeD.Controller101.MIN_Z_CAL)); set => Controller101.SetRegister(RegistersDeD.Controller101.MIN_Z_CAL, Z0.ConvertToCounts(value)); }
        public override TopoState TopoEnable { get => base.TopoEnable; set => base.TopoEnable = value; }
        public Registers RegistersDeD { get; } = new Registers();
        public double CalibrationProgress => GetCalibrationStatus();
        public FileWatcherList<Point3D> BedMappingResults { get; set; } = new FileWatcherList<Point3D>();
        public FileWatcherList<GoToPoint> BedMappingPoints { get; set; } = new FileWatcherList<GoToPoint>();
        public bool zWasManuallyZeroed { get; set; }
        public IStatusItem<LoggerState> LoggerState { get; protected set; }
        public IStatusItem<bool> CalibrationSensorStatus { get; protected set; }
        public IDigitalInput CalibrationSensor { get; protected set; }

        public ILaser Laser { get; protected set; }
        public IStatusItem<bool> LaserStatus { get; protected set; }
        public IStatusItem<bool> LaserWarningSignal { get; protected set; }
        public IStatusItem<bool> LaserErrorSignal { get; protected set; }


        public TouchSensor BLTouch;
        #endregion


        #region Public Methods
        public override void AbortAll()
        {
            //base.AbortAll();  Commented out the base call because we need to switch the definition of Heaters to a laser class. 
            Laser.Abort();
            MainAxes.ForEach(a => a.Abort());
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(e => e.Abort());
            Extruders.ForEach(e => e.Disable());
            AbortCalibrationRoutine();
        }

        public override void AbortCalibrationRoutine()
        {
            _mre.Reset();

            // Reset position limits if aborted.
            SetDefaultLimits();

            BLTouch.StowPin();

            Controller101.SetRegister(RegistersDeD.Controller101.START_TOUCH_ROUTINE_T0, false);
            Controller101.SetRegister(RegistersDeD.Controller101.START_TOUCH_ROUTINE_CAL, false);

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
            return Z0.ConvertToUserUnits(Controller101.GetRegister<int>(RegistersDeD.Controller101.SAMPLE_CAL));
        }
        public TriggerSourceType GetCalibrationTouchSource()
        {
            return (TriggerSourceType)(object)Controller101.GetRegister<int>(RegistersDeD.Controller101.PROBE_SOURCE_CAL);
        }

        public void StartCalibrationTouchRoutine()
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Start Cal Touch Routine";
                string message = $"Z axis not syncronized.";
                OnCriticalErrorEvent(new HseEventArgs(Events.SYNC_AXES_ERROR, location, message));
                return;
            }

            Logger.WriteLine($"Starting Touch Routine");
            Z0.Enable();
            Controller101.SetRegister<int>(RegistersDeD.Controller101.Z_SEARCH_SPEED, Z0.ConvertToCounts(BedSettings.TouchFastSpeed));
            Controller101.SetRegister<int>(RegistersDeD.Controller101.LOW_SPEED, Z0.ConvertToCounts(BedSettings.TouchSlowSpeed));
            Controller101.SetRegister<bool>(RegistersDeD.Controller101.START_TOUCH_ROUTINE_CAL, true);
            Thread.Sleep(100); //Wait for subroutine to process
        }
        public override void BedMapping(int toolHead = 0)
        {
            throw new NotImplementedException();
        }
        public override void BedHomeRoughTouch()
        {
            throw new NotImplementedException();
        }

        public override void CheckSystem()
        {
            base.CheckSystem();
        }

        public override void CloseSafetyRelay()
        {
            throw new NotImplementedException();
        }

        public override void Connect()
        {
            base.Connect();
            BLTouch.Connect();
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
            BLTouch.Disconnect();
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

        public override dynamic GetStatus()
        {
            throw new NotImplementedException();
        }

        public override void OnCriticalErrorEvent(HseEventArgs args)
        {
            base.OnCriticalErrorEvent(args);
        }

        public override void OnNonCriticalErrorEvent(HseEventArgs args)
        {
            base.OnNonCriticalErrorEvent(args);
        }

        public override void OpenLatestDataLog()
        {
            throw new NotImplementedException();
        }

        public override void OpenSafetyRelay()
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

        public override void ResetLatchedErrors()
        {
            base.ResetLatchedErrors();
        }


        public override TopoState GetTopoState()
        {
            int isTopoEnabled = Controller101.GetRegister<int>(RegistersDeD.Controller101.ENABLE_TOPO);

            if (isTopoEnabled == 0) return TopoState.Disabled;
            if (isTopoEnabled == 1) return TopoState.Enabled;

            Logger.WriteLine("The error map is reading something other than disabled or 3D map.");
            TopoEnable = TopoState.Disabled; // Disable it so that the user does not get stuck.
            return TopoState.Disabled;
        }
        public override void SetTopoState(TopoState state)
        {
            if (state == TopoState.Disabled)
            {
                Controller101.SetRegister(RegistersDeD.Controller101.ENABLE_TOPO, 0);
                Thread.Sleep(50);
                Controller101.SetRegister(RegistersDeD.Controller101.ERRMAP_TOOLHEAD, -1);
            }
            else if (state == TopoState.DisableHead)
            {
                Controller101.SetRegister(RegistersDeD.Controller101.ERRMAP_TOOLHEAD, -1);
            }
            else if (state == TopoState.Enabled)
            {
                Controller101.SetRegister(RegistersDeD.Controller101.ENABLE_TOPO, 1);
            }
            else if (state == TopoState.SetToT0)
            {
                Controller101.SetRegister(RegistersDeD.Controller101.ENABLE_TOPO, 1);
                Thread.Sleep(50);
                Controller101.SetRegister(RegistersDeD.Controller101.ERRMAP_TOOLHEAD, 0);
            }
            else if (state == TopoState.SetToT1)
            {
                Controller101.SetRegister(RegistersDeD.Controller101.ENABLE_TOPO, 1);
                Thread.Sleep(50);
                Controller101.SetRegister(RegistersDeD.Controller101.ERRMAP_TOOLHEAD, 1);
            }
        }

        public override void SetZLimits(bool inPrint = false)
        {
            base.SetZLimits(inPrint);
        }

        public override string ToString()
        {
            return base.ToString();
        }

        protected override void CheckAlarms()
        {
            base.CheckAlarms();
        }

        protected override void CheckPeripheralMcodeStatus()
        {
            base.CheckPeripheralMcodeStatus();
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
                Logger.WriteLine("Commutation can not run while power to motor drives is disabled.");

                return false;
            }
            else
            {
                // Give time for power to settle before commutating
                Thread.Sleep(1000);

                DisableEvents |= Events.AXES_NON_CRITICAL_ERROR;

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


                Logger.WriteLine("Commutating XY Axes.");

                while (T0.IsCommutating)
                {
                    Thread.Sleep(500);
                    Logger.WriteLine("Waiting for Commutation.");
                }

                bool comtSuccessful = true;

                if (ToolHeads[0].X.IsCommutated)
                {
                    Logger.WriteLine($" X0 Commutation Successful");
                }
                else
                {
                    Logger.WriteLine($" X0 Commutation Failed");
                    comtSuccessful &= false;
                }
                if (ToolHeads[0].Y.IsCommutated)
                {
                    Logger.WriteLine($" Y0 Commutation Successful");
                }
                else
                {
                    Logger.WriteLine($" Y0 Commutation Failed");
                    comtSuccessful &= false;
                }

                DisableEvents &= ~Events.AXES_NON_CRITICAL_ERROR;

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
