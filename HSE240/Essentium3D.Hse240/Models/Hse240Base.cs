using Common;
using Common.Events;
using CommonNet6;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Features;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Gcode;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.ModelLibrary;
using Essentium3D.ModelLibrary.Printer.Client;
using Essentium3D.Support.Extensions;
using Essentium3D.Support.Interfaces;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Models
{
    /// <summary>
    /// This base class is used to implement all the control system logic with no peripherals
    /// Peripherals should be implemented in Hse240 class to decouple the control system from the peripherals
    /// </summary>
    public abstract class Hse240Base : HseBase, IHseBase, IMachineCalibration, IMapCalibration
    {
        //TODO: Organize methods in sections/regions based on functionality

        #region Description
        /*
         *	Description:
         *		[None]
         *	
         *	Application:
         *		[None]
         *		
         *	Developer:
         *		[None]
         *		
         */
        #endregion Description

        #region Members

        public override string ConfigFilePath => $"{FilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}";
        public event EventHandler<double> RaiseCalibrationProgressUpdate;

        private double _totalProbeSamples = 1;
        private double _currentProbeSample = 0;
        private double _totalCalibrationStages = 1;
        private double _currentCalibrationStage = 0;
        private double _totalHeadsCalibrating = 1;
        private double _currentHeadCalibrating = 0;

        #endregion Members

        #region Properties
        /// <summary>
        /// Controls the the enabing of 80v power to the machine.
        /// </summary>
        public IDigitalOutput SoftEnable { get; set; }

        public IDigitalInput CalibrationSensor { get; protected set; }

        public IStatusItem<bool> CalibrationSensorStatus { get; protected set; }

        protected AgitoHeater H1 { get; set; }

        protected HseToolheadBase T1 { get; set; }
        public override bool StepMode { get { return Controller101.CNCA.StepMode == ON_OFF.ON; } set { Controller101.CNCA.StepMode = value ? ON_OFF.ON : ON_OFF.OFF; } }


        public override int FeedrateOverride { get { return Controller101.CNCA.Percents; } set { Controller101.CNCA.Percents = value; } }


        public override double PrintProgress { get=> _gcodeTotal!=0?_gcodeSegmentStreamer.SegmentToGcodeLine(CNCStatus.InMotionId.Value) / (double)_gcodeTotal * 100.0:0; }

        public override long PrintTotalLines { get => _gcodeTotal; }

        public override long PrintCurrentLine { get => _gcodeSegmentStreamer.SegmentToGcodeLine(CNCStatus.InMotionId.Value); }

        public double TopoDisipationDistance { get; set; }

        public double CalibrationProgress => GetCalibrationStatus();

        public SwapToolheadMode ActiveToolHeadMode { get; set; }

        /// <summary>
        /// Variables used to live monitor the bed sampling
        /// </summary>
        public FileWatcherList<GoToPoint> BedMappingPoints = new FileWatcherList<GoToPoint>();

        /// <summary>
        /// Variable used to live monitor the bed mapping results
        /// </summary>
        public FileWatcherList<Point3D> BedMappingResults = new FileWatcherList<Point3D>();

        public Registers Registers240 { get; } = new Registers();

        public IAnalogInput PressureSensor { get; protected set; }

        #endregion Properties

        #region Constructor

        public Hse240Base()
        {
        }

        #endregion Constructor

        #region IMachineCalibration

        /// <summary>
        /// Finds max limits
        /// </summary>
        public void CalibrateAxesMaxLimit()
        {
            _mre.Set();

            // Iterate through X, Y and Z axis max limit calibration routine
            foreach (var axis in MainAxes)
            {
                // Initialize axis name
                string axisName = null;
                if (axis == X0) axisName = "X";
                if (axis == Y0) axisName = "Y";
                if (axis == Z0) axisName = "Z";

                // Start user program max limit routine
                Logger.WriteDebug($"Starting {axisName} Axis Max Limit Calibration");
                axis.StartMaxLimitRoutine();
                Thread.Sleep(100);
                Console.WriteLine("Calibrating");

                // Monitor if max limit routine finishes within desired time span
                Task task = Task.Run(() =>
                {
                    while (axis.GetMaxLimitRoutineStatus)
                    {
                        if (!_mre.WaitOne(100)) return;
                    }
                });

                // Error out if max limit routine has timed out
                if (!task.Wait((int)EventSettings.TimeOut_AxisCalibration))
                {
                    AbortAll();
                    string location = $"{axisName} Axis";
                    string message = "Max limit routine has timed out";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.AXES_CALIBRATION_ERROR, ModelNameConversions.CNC(axis.CNCName), message));
                    return;
                }

                // Retrieve sampled max limit position
                double sample = axis.GetMaxLimitSample;

                axis.MoveAbsolute(sample - 1, axisName == "Z" ? ZSpeed : XYSpeed);
                axis.MaxPositionLimit = sample;

                // Save sampled position to json file
                string file = $"{ConfigFilePath}{FilePathCommon.AGITO_FOLDER}{FilePathCommon.AXES_FOLDER}{axisName}.json";
                switch (axisName)
                {
                    case "X":
                        var xSettings = Settings.X0.Load(file);
                        xSettings.MaxPositionLimit = sample;
                        xSettings.Save();
                        break;

                    case "Y":
                        var ySettings = Settings.Y0.Load(file);
                        ySettings.MaxPositionLimit = sample;
                        ySettings.Save();
                        break;

                    case "Z":
                        var zSettings = Settings.Z1.Load(file);
                        zSettings.MaxPositionLimit = sample;
                        zSettings.Save();
                        break;
                }

                Console.WriteLine($"Axis {axisName} Max Limit  = {sample}");
            }
        }

        #endregion

        #region IMapCalibration
        public TopoState TopoEnable { get => GetTopoState(); set => SetTopoState(value); }
        public abstract double DynamicZOffset { get; set; }

        public void SetTopoState(TopoState state)
        {
            if (state == TopoState.Disabled)
            {
                Controller101.SetRegister(Registers240.Controller101.ENABLE_TOPO, 0);

                Thread.Sleep(50);

                Controller101.SetRegister(Registers240.Controller101.ERRMAP_TOOLHEAD, -1);
            }
            else if (state == TopoState.DisableHead)
            {
                Controller101.SetRegister(Registers240.Controller101.ERRMAP_TOOLHEAD, -1);
            }
            else if (state == TopoState.Enabled)
            {
                Controller101.SetRegister(Registers240.Controller101.ENABLE_TOPO, 1);
            }
            else if (state == TopoState.SetToT0)
            {
                Controller101.SetRegister(Registers240.Controller101.ENABLE_TOPO, 1); // Controller101.Routines.pup2::topoEnable

                Thread.Sleep(50);

                Controller101.SetRegister(Registers240.Controller101.ERRMAP_TOOLHEAD, 0); // Controller101.Routines.pup2::headErrMap
            }
            else if (state == TopoState.SetToT1)
            {
                Controller101.SetRegister(Registers240.Controller101.ENABLE_TOPO, 1);

                Thread.Sleep(50);

                Controller101.SetRegister(Registers240.Controller101.ERRMAP_TOOLHEAD, 1);
            }
        }

        public TopoState GetTopoState()
        {
            int isTopoEnabled = Controller101.GetRegister<int>(Registers240.Controller101.ENABLE_TOPO);

            if (isTopoEnabled == 0) return TopoState.Disabled;
            if (isTopoEnabled == 1) return TopoState.Enabled;

            Logger.WriteError("The error map is reading something other than disabled or 3D map.");
            TopoEnable = TopoState.Disabled; // Disable it so that the user does not get stuck.
            return TopoState.Disabled;
        }
        #endregion

        #region Methods

        #region Public


        public override bool EnableHeaterAndWaitTemperature(int toolheadId, double tempRef)
        {
            var tokenSource2 = new CancellationTokenSource();
            CancellationToken ct = tokenSource2.Token;
            int timeout = 240000;
            int threashold = 5;
            int i = 0;


            var tool = ToolHeads[toolheadId];
            tool.Heater.Setpoint = tempRef;
            tool.Heater.Enable = true;
            var task = Task.Run(() =>
            {
                while (Math.Abs(tempRef - tool.Heater.Temperature) > threashold)
                {
                    if (ct.IsCancellationRequested)
                        break;

                    // Turn on fan if cooling is needed
                    if (tempRef - tool.Heater.Temperature > 0) // Does it needs to heat up?
                    {
                        tool.PartFan.Enable = false;
                    }
                    else // Needs to cool down
                    {
                        tool.PartFan.Enable = true;
                        tool.PartFan.DutyCycle = 100;
                    }

                    i = (i + 1) % 5;
                    if (i == 0)
                    {
                        Logger.WriteInfo($"TempError = {Math.Abs(tempRef - tool.Heater.Temperature)}, Threashold = {threashold}");
                    }
                    Task.Delay(1000).Wait();

                };
                Logger.WriteInfo($"Temp Ok");
            }, ct);

            if (!task.Wait(TimeSpan.FromMilliseconds(timeout)))
            {
                tool.Heater.Enable = false;
                Logger.WriteError($"Thermal - runaway detected on EnableHeaterAndWaitTemperature: TempRef={tempRef}, Temp={tool.Heater.Temperature}, Timeout={(double)timeout / 1000}");
                string message = $"Thermal - runaway detected on EnableHeaterAndWaitTemperature";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)HseEvents.THERMAL_RUNAWAY, (toolheadId == 0 ? ModelNames.Heater0 : ModelNames.Heater1), message));
                tokenSource2.Cancel();
                return false;
            }
            return true;
        }

        public override bool EnableHeaterWithoutWaitToReachTemperature(int toolheadId, double tempRef)
        {
            var tokenSource2 = new CancellationTokenSource();
            CancellationToken ct = tokenSource2.Token;
            int timeout = 240000;
            int threashold = 5;
            int i = 0;


            var tool = ToolHeads[toolheadId];
            tool.Heater.Setpoint = (tempRef);
            tool.Heater.Enable = true;
            var task = Task.Run(() =>
            {
                while (Math.Abs(tempRef - tool.Heater.Temperature) > threashold)
                {
                    if (ct.IsCancellationRequested)
                        break;

                    // Turn on fan if cooling is needed
                    if (tempRef - tool.Heater.Temperature > 0) // Does it needs to heat up?
                    {
                        tool.PartFan.Enable = false;
                    }
                    else // Needs to cool down
                    {
                        tool.PartFan.Enable = true;
                        tool.PartFan.DutyCycle = 100;
                    }

                    i = (i + 1) % 5;
                    if (i == 0)
                    {
                        Logger.WriteInfo($"TempError = {Math.Abs(tempRef - tool.Heater.Temperature)}, Threashold = {threashold}");
                    }
                    Task.Delay(1000).Wait();

                };
                Logger.WriteInfo($"Temp Ok");
            }, ct);

         
            return true;
        }

        /// <summary>
        /// Returns true if Routine succesfull, Perform Wipe Motion using the CNCB for fluid motion
        /// </summary>
        /// <param name="toolHeadId"></param>
        /// <param name="wipeOptions"></param>
        /// <returns></returns>
        public bool Wipe(int toolHeadId, double? Temperature, double? StandByTemperature, WipeOptions wipeOptions = WipeOptions.Blade)
        {
            if (Temperature is not null)
            {
                bool Heater = EnableHeaterAndWaitTemperature(toolHeadId, Temperature.Value);
                if (!Heater)
                {
                    return Heater;
                }
            }

            try
            {
                Park();

                // CNCB Motion
                Controller101.CNCB.InvolvedAxes = new List<Axis>() { X0, Y0, Z0 };
                List<CNCSegment> wipeSegments = WipeUtilities.GenerateWipeSegments(wipeOptions, new List<HseToolheadBase> { ToolHeads[toolHeadId] as HseToolheadBase });

                Controller101.CNCB.PushMultipleSegments(ConversionUtilities.GetPathVectorParameters(CncSettings.PathAcceleration, CncSettings.PathDeceleration));

                // Jump Velocity 0
                List<CNCSegment> configuration = new List<CNCSegment>();
                List<AxisMove> auxMoves = new List<AxisMove>();

                // Get Jump Velocities from the Axis information
                auxMoves.Add(new AxisMove() { Port = X0.PortId, TargetPosition = 0 });
                auxMoves.Add(new AxisMove() { Port = Y0.PortId, TargetPosition = 0 });
                auxMoves.Add(new AxisMove() { Port = Z0.PortId, TargetPosition = 0 });

                //Create Segment and return
                T15SetMaximalVelocityJumpParams jumpVelocityConfiguration = new T15SetMaximalVelocityJumpParams(auxMoves, VelocityJumpMode.ApplyJumpMode);
                Controller101.CNCB.PushMultipleSegments(new List<CNCSegment>() { jumpVelocityConfiguration.GetSegment() });
                Controller101.CNCB.PushMultipleSegments(wipeSegments);

                Controller101.CNCB.Start();

                while(Controller101.CNCB.CNC_FIFO_MotionStatus == CNCFIFOMotionStatus.IN_MOTION)
                {
                    Thread.Sleep(100);
                }

                Park();

                if (StandByTemperature is not null)
                {
                    ToolHeads[toolHeadId].Heater.Setpoint = (StandByTemperature.Value);
                }
                return true;
            }
            catch
            {
                return false;
            }

        }

        public virtual void AbortCalibrationRoutine()
        {
            _mre.Reset();
        }

        public override void AbortAll()
        {
            IsAborted = true;
            IsPaused = false;
            AbortCalibrationRoutine();
            base.AbortAll();
            TopoEnable = TopoState.DisableHead;
            ResetMcodeRequests();
        }

        public sealed override void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false)
        {
            MainAxes.ForEach(x => x.Enable());

            var parkX = CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.X];
            var parkY = CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.Y];
            var parkZ = CurrentToolHead.G27_P0_1_Z;

            CurrentToolHead.X.Enable();
            CurrentToolHead.Y.Enable();
            CurrentToolHead.Z.Enable();

            if (retractExtruder)
            {
                var eSpeed = CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.ESpeed];

                CurrentToolHead.Extruder.MoveRelative(Directions.NEGATIVE, CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.E], eSpeed);
            }

            var prevXYSpeed = XYSpeed;
            var prevZSpeed = ZSpeed;

            XYSpeed = CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.XYSpeed];
            ZSpeed = CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.ZSpeed];


            if (CurrentToolHead.Z.Position < parkZ)
            {
                CurrentToolHead.Z.MoveAbsolute(parkZ, ZSpeed);
                while (CurrentToolHead.Z.IsInMotion)
                {
                    Thread.Sleep(50);
                    if (IsAborted)
                    {
                        return;
                    }
                }
            }

            MoveToPoint(parkX, parkY, CurrentToolHead.Z.Position);
            XYSpeed = prevXYSpeed;
            ZSpeed = prevZSpeed;

            while(CurrentToolHead.IsInMotion)
            {
            }
        }

        public bool IsHVEnabled
        {
            get
            {
                var xHWProtectBits = (T0.X as Axis).HWProtectBits;
                var yHWProtectBits = (T0.Y as Axis).HWProtectBits;
                var zHWProtectBits = (T0.Z as Axis).HWProtectBits;

                var xOk = !xHWProtectBits.HasFlag(HWProtectBits.STO_2);
                var yOk = !yHWProtectBits.HasFlag(HWProtectBits.STO_2);
                var zOk = !zHWProtectBits.HasFlag(HWProtectBits.STO_2);
                return xOk && yOk && zOk;

            }
        }

        /// <summary>
        /// Pulses digital output to enable machine. (this is a substitute for the hardware enable button).
        /// </summary>
        public bool SoftwarePowerEnable()
        {
            if (IsHVEnabled)
            {
                // Dont wast time enabling if alreading enabled. 

                return true;
            }
            else
            {
                var stabalizeSeconds = 8;
                var sleepIntervalSeconds = 100;
                var purgeStopWatch = new Stopwatch();

                SoftEnable.SetState(true.ToDigitalState());

                Thread.Sleep(100);

                SoftEnable.SetState(false.ToDigitalState());

                purgeStopWatch.Start();

                while ((purgeStopWatch.Elapsed.TotalSeconds < stabalizeSeconds))
                {
                    // Can take about 2-4 seconds for the HWPortection bits to
                    // ract to an estop, so we have to keep checking for that time. 

                    if (IsHVEnabled)
                    {
                        // Succeeded in enable power to machine. 
                       
                        return true;
                    }

                    Thread.Sleep(sleepIntervalSeconds);
                }

                // Timed out before HW enable bits went low. 

                return false;
            }
        }

        /// <summary>
        /// Return true if succesfully commutated or false if not.
        /// </summary>
        public override bool CommutateMainAxes(ComtMode comtMode)
        {
            // Only need to do for T0 because T1 shares the same xy axes. 
            // Give time for power to settle before commutating
            // JJF -- potential infinite loop. Is there a hardware timeout?

            if (!IsHVEnabled)
            {
                Logger.WriteError("Commutation can not run while power to motor drives is disabled.");

                return false;
            }

            //Check if simulation
            if ((T0.X as Axis).MotorType == MotorType.Simulation && (T0.Y as Axis).MotorType == MotorType.Simulation)
                return true;

                var count = 0;
            var maxTries = 3;
            var commutaionCompletedX = T0.X.IsCommutated;
            var commutaionCompletedY = T0.X.IsCommutated;

            Thread.Sleep(1000);

            if (commutaionCompletedX && commutaionCompletedY)
            {
                return true;
            }

            try
            {
                DisableEvents |= HseEvents.AXES_NON_CRITICAL_ERROR;

                do
                {
                    var success = CommutateInternal();

                    if (success)
                    {
                        return true;
                    }

                    Thread.Sleep(1000);

                } while (count++ < maxTries);
            }
            finally
            {
                DisableEvents &= ~HseEvents.AXES_NON_CRITICAL_ERROR;
            }

            return false;

            bool CommutateInternal()
            {
                if (!commutaionCompletedX)
                {
                    (T0.X as AgitoMainAxis).CommutationMode = comtMode;
                    (T0.X as AgitoMainAxis).StartCommutation();
                }
                if (!commutaionCompletedY)
                {
                    (T0.Y as AgitoMainAxis).CommutationMode = comtMode;
                    (T0.Y as AgitoMainAxis).StartCommutation();
                }

                do
                {
                    Logger.WriteDebug("Waiting for Commutation...");

                    Thread.Sleep(500);

                } while (T0.IsCommutating);

                var xComplete = ToolHeads[0].X.IsCommutated;
                var yComplete = ToolHeads[0].Y.IsCommutated;

                Logger.WriteDebug(xComplete ? $" X0 Commutation Successful" : $"X0 Commutation Failed");
                Logger.WriteDebug(yComplete ? $" Y0 Commutation Successful" : $"Y0 Commutation Failed");

                return xComplete && yComplete;
            }
        }

        public override bool DownloadConfigurations()
        {
            Logger.WriteDebug("Downloading Parameters..");

            MainAxes.ForEach(a => a.Disable());
            MainAxes.ForEach(a => a.DownloadParameters(a.InitialConfiguration));
            Extruders.ForEach(a => a.DownloadParameters(a.InitialConfiguration));
            Extruders.ForEach(a => a.Jerk = JerkType.No_Jerk); // Need this line because E axis can not operate with Jerk.
            Extruders.ForEach(a => a.MaxPositionLimit = a.ConvertToUserUnits(Int32.MaxValue - 1)); // Set Extruders to max pos limits, the number 1 is to avoid rounding issues
            Extruders.ForEach(a => a.MinPositionLimit = a.ConvertToUserUnits(Int32.MinValue + 1)); // Set Extruders to min pos limits, the number 1 is to avoid rounding issues

            ToolHeads.ForEach(th => (th as HseToolheadBase).ConfigureRTD());

            Logger.WriteDebug("Resetting Hozzle Safety Relay...");

            ToolHeads.ForEach(t =>
            {
                t.HozzleSafetyRelayClose.SetState(true.ToDigitalState());

                Thread.Sleep(100);

                t.HozzleSafetyRelayClose.SetState(false.ToDigitalState());

                //send the hozzle CTE ratio to the user programs. 
                Controller101.SetRegister((t as HseToolheadBase).Reg_HozzleCTE_Num.ToString(), (t.Settings as IHseToolheadSettings).Hozzle_CTE_Num);
                Controller101.SetRegister((t as HseToolheadBase).Reg_HozzleCTE_Den.ToString(), (t.Settings as IHseToolheadSettings).Hozzle_CTE_Den);
                Controller101.SetRegister((t as HseToolheadBase).Reg_RefTemp.ToString(), (int)UserSettings.ToolheadStandbyTemps[t.ID]);
            });

            return true;
        }

        public sealed override bool EnableHighVoltage()
        {
            Logger.WriteDebug("Starting Enable");

            var isPowerEnabled = SoftwarePowerEnable();

            if (isPowerEnabled)
            {
                Logger.WriteDebug("Power was successfully enabled to motor drives");
            }
            else
            {
                Logger.WriteError("Could not enable power to motor drives. Prepare machine failed.");
            }

            return isPowerEnabled;
        }

        public sealed override bool CommutateMainAxes()
        {
            var commutationComplete = CommutateMainAxes(ComtMode.JUMP_TO_ZERO_PHASE);

            if (!commutationComplete)
            {
                return false;
            }

            SetDefaultLimits();

            Logger.WriteDebug("Recovering Standby Machine Status...");

            Recover();

            return true;
        }

        public sealed override void Recover()
        {
            if(Controller101.UPManager.ProgStateAll != ProgStat.RUNNING)
            {
                Logger.WriteDebug("User Program Error Detected. Resetting User Program Error...");

                this.ResetControllerPrograms();
            }
            MainAxes.ForEach(a => a.Reset());
            MainAxes.ForEach(a => a.MotionMode = MotionModeType.PTP);
            Heaters.ForEach(h => h.Reset());
            Heaters.ForEach(h => h.Disable());
            IsAborted = false;
        }

        public sealed override string ReportVendorSpecificError()
        {
            StringBuilder sb = new StringBuilder();
            ToolHeadAlarmsList.ForEach(t => sb.Append(t.ReportVendorError()));
            ControllerAlarmList.ForEach(c => sb.Append(c.ReportVendorError()));
            return sb.ToString();
        }

        /// <summary>
        /// Set z limits to hozzle with max offset if in print, this way both heads print.
        /// Set z limits to hozzle with min offset otherwise, this way you can not jog into either hozzle.
        /// </summary>
        /// <param name="inPrint"></param>
        public override void SetZLimits(bool inPrint = false)
        {
            double zLimitOffset = 0;
            List<double> thZOffsets = new List<double>();

            // Get list of toolhead Z offsets. 
            ToolHeads.ForEach(th => thZOffsets.Add(th.Offsets[2]));

            if (inPrint)
                zLimitOffset = thZOffsets.Min();
            else
                zLimitOffset = ToolHeads[ActiveToolHeadId].Offsets[2];

            Z0.SetPositionLimits(ToolHeads[0].Z.MinPositionLimit + zLimitOffset, ToolHeads[0].Z.MaxPositionLimit);
        }

        #endregion Public

        #region Protected

        protected void ResetMcodeRequests()
        {
            foreach (var code in Codes)
            {
                if (code.Value is McodeBase)
                {
                    foreach (var RequestSetParameter in (code.Value as McodeBase).RequestSetParameterList)
                    {
                        // Write the request register flag back to 0. 
                        Controller101.SetRegister<int>(RequestSetParameter.RequestRegister.ToString(), 0);
                    }
                }
            }
        }

        /// <summary>
        /// Event wrapper for progress updates during calibration
        /// </summary>
        protected virtual void OnRaiseCalibrationProgressUpdate()
        {
            // Make a temporary copy of the event to avoid possibility of
            // a race condition if the last subscriber unsubscribes
            // immediately after the null check and before the event is raised.
            EventHandler<double> raiseEvent = RaiseCalibrationProgressUpdate;

            // Event will be null if there are no subscribers
            raiseEvent?.Invoke(this, CalibrationProgress);
        }

        #endregion Protected

        #region Private

        private double GetCalibrationStatus()
        {
            return ((_currentCalibrationStage + _currentProbeSample / _totalProbeSamples) / _totalCalibrationStages + _currentHeadCalibrating) / _totalHeadsCalibrating;
        }

        #endregion Private

        #endregion Methods

    }
}
