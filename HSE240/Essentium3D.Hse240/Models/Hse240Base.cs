using Common;
using Common.Events;
using CommonApp.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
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
    public abstract class Hse240Base : HseCommon
    {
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

        public override string ConfigFilePath => $"{HseFilePathCommon.CONFIG_BASE_PATH}{FilePaths.CONFIG_FOLDER}";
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

        protected AgitoToolheadBase T1 { get; set; }
        public override ON_OFF StepMode { get { return Controller101.CNCA.StepMode; } set { Controller101.CNCA.StepMode = value; } }

        public override int FeedrateOverride { get { return Controller101.CNCA.Percents; } set { Controller101.CNCA.Percents = value; } }


        public override double PrintProgress { get=> _gcodeTotal!=0?_gcodeSegmentStreamer.SegmentToGcodeLine(CNCStatus.InMotionId.Value) / (double)_gcodeTotal * 100.0:0; }

        public override long PrintTotalLines { get => _gcodeTotal; }

        public override long PrintCurrentLine { get => _gcodeSegmentStreamer.SegmentToGcodeLine(CNCStatus.InMotionId.Value); }

        public override double TopoDisipationDistance { get; set; }

        public double CalibrationProgress => GetCalibrationStatus();

        /// <summary>
        /// Variables used to live monitor the bed sampling
        /// </summary>
        public FileWatcherList<GoToPoint> BedMappingPoints = new FileWatcherList<GoToPoint>();

        /// <summary>
        /// Variable used to live monitor the bed mapping results
        /// </summary>
        public FileWatcherList<Point3D> BedMappingResults = new FileWatcherList<Point3D>();

        public IStatusItem<LoggerState> LoggerState { get; protected set; }

        public Registers Registers240 { get; } = new Registers();

        public IAnalogInput PressureSensor { get; protected set; }

        #endregion Properties

        #region Constructor

        public Hse240Base()
        {
            CommonEvents.InitializeEvents(typeof(AppEvents));
        }

        #endregion Constructor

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
            tool.Heater.SetTemp(tempRef);
            tool.Heater.Enable();
            var task = Task.Run(() =>
            {
                while (Math.Abs(tempRef - tool.Heater.GetTemp()) > threashold)
                {
                    if (ct.IsCancellationRequested)
                        break;

                    // Turn on fan if cooling is needed
                    if (tempRef - tool.Heater.GetTemp() > 0) // Does it needs to heat up?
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
                        Logger.WriteInfo($"TempError = {Math.Abs(tempRef - tool.Heater.GetTemp())}, Threashold = {threashold}");
                    }
                    Task.Delay(1000).Wait();

                };
                Logger.WriteInfo($"Temp Ok");
            }, ct);

            if (!task.Wait(TimeSpan.FromMilliseconds(timeout)))
            {
                tool.Heater.Disable();
                Logger.WriteError($"Thermal - runaway detected on EnableHeaterAndWaitTemperature: TempRef={tempRef}, Temp={tool.Heater.GetTemp()}, Timeout={(double)timeout / 1000}");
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
            tool.Heater.SetTemp(tempRef);
            tool.Heater.Enable();
            var task = Task.Run(() =>
            {
                while (Math.Abs(tempRef - tool.Heater.GetTemp()) > threashold)
                {
                    if (ct.IsCancellationRequested)
                        break;

                    // Turn on fan if cooling is needed
                    if (tempRef - tool.Heater.GetTemp() > 0) // Does it needs to heat up?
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
                        Logger.WriteInfo($"TempError = {Math.Abs(tempRef - tool.Heater.GetTemp())}, Threashold = {threashold}");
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

            var gCodeUtilites = new GCodeUtilities();

            try
            {
                Controller101.CNCB.InvolvedAxes = new List<Axis>() { X0, Y0, Z0 };


                var initialParkSegments = gCodeUtilites.GenerateParkSegments(ParkOptions.G27_M125, _toolHeads[toolHeadId], 100);
                List<CNCSegment> wipeSegments = gCodeUtilites.GenerateWipeSegments((int)wipeOptions, new List<AgitoToolheadBase> { _toolHeads[toolHeadId] });
                List<CNCSegment> parkSegments = gCodeUtilites.GenerateParkSegments(ParkOptions.G27_M125, _toolHeads[toolHeadId]);

                Controller101.CNCB.PushMultipleSegments(initialParkSegments);
                Controller101.CNCB.PushMultipleSegments(GCodeUtilities.GetPathVectorParameters(_toolHeads[toolHeadId], CncSettings));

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
                Controller101.CNCB.PushMultipleSegments(parkSegments);

                Controller101.CNCB.Start();

                while(Controller101.CNCB.CNC_FIFO_MotionStatus == CNCFIFOMotionStatus.IN_MOTION)
                {
                    Thread.Sleep(100);
                }

                if (StandByTemperature is not null)
                {
                    ToolHeads[toolHeadId].Heater.SetTemp(StandByTemperature.Value);
                }
                return true;
            }
            catch
            {
                return false;
            }

        }

        public override void AbortCalibrationRoutine()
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

        public override void BedHomeRoughTouch(double? CalibrationTemp, double? StandByTemp)
        {
            throw new BaseNotImplementedException();
        }

        public override void BedMapping(int toolHead , double? CalibrationTemp, double? StandByTemp)
        {
            throw new BaseNotImplementedException();
        }

        public override void CreateAxes()
        {
            throw new BaseNotImplementedException();
        }

        public override void CreateAxesList()
        {
            throw new BaseNotImplementedException();
        }

        public override void CreateCncAxes()
        {
            throw new BaseNotImplementedException();
        }

        public override void CreateCommunicationPorts()
        {
            throw new BaseNotImplementedException();
        }

        public override void CreateControllers()
        {
            throw new BaseNotImplementedException();
        }

        public override void CreateParameters()
        {
            throw new BaseNotImplementedException();
        }

        public override void CreatePeripherals()
        {
            throw new BaseNotImplementedException();
        }

        public override void CreateToolHead()
        {
            throw new BaseNotImplementedException();
        }

        public override dynamic GetStatus()
        {
            throw new BaseNotImplementedException();
        }

        public override void SetHomePositions()
        {
            throw new BaseNotImplementedException();
        }

        public override bool HomeAll()
        {
            throw new BaseNotImplementedException();
        }

        public override TopoState GetTopoState()
        {
            throw new BaseNotImplementedException();
        }

        public override void SetTopoState(TopoState topoState)
        {
            throw new BaseNotImplementedException();
        }

        /// <summary>
        /// Close all safety relays
        /// </summary>
        public sealed override void CloseSafetyRelay()
        {
            foreach (var th in _toolHeads)
            {
                th.HozzleSafetyRelayClose.SetState(true.ToDigitalState());
                Thread.Sleep(100);
                th.HozzleSafetyRelayClose.SetState(false.ToDigitalState());
            }
            
        }

        /// <summary>
        /// Open current toolhead safety relay
        /// </summary>
        public sealed override void OpenSafetyRelay()
        {
            _currentToolhead.HozzleSafetyRelayOpen.SetState(true.ToDigitalState());
            Thread.Sleep(100);
            _currentToolhead.HozzleSafetyRelayOpen.SetState(false.ToDigitalState());
        }

        public sealed override void Park(ParkOptions parkOptions = ParkOptions.Purge, bool retractExtruder = false)
        {
            MainAxes.ForEach(x => x.Enable());

            var parkX = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.X];
            var parkY = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.Y];
            var parkZ = _currentToolhead.G27_P0_1_Z;

            _currentToolhead.X.Enable();
            _currentToolhead.Y.Enable();
            _currentToolhead.Z.Enable();

            if (retractExtruder)
            {
                var eSpeed = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.ESpeed];

                CurrentToolHead.Extruder.MoveRelative(Directions.NEGATIVE, CurrentToolHead.ParkParameters[parkOptions][(int)ParkArgs.E], eSpeed);
            }

            var prevXYSpeed = XYSpeed;
            var prevZSpeed = ZSpeed;

            XYSpeed = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.XYSpeed];
            ZSpeed = _currentToolhead.ParkParameters[parkOptions][(int)ParkArgs.ZSpeed];


            if (CurrentToolHead.Z.Position < parkZ)
            {
                _currentToolhead.Z.MoveAbsolute(parkZ, ZSpeed);
                while (_currentToolhead.Z.IsInMotion)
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

            while(_currentToolhead.IsInMotion)
            {
            }
        }

        /// <summary>
        /// Pulses digital output to enable machine. (this is a substitute for the hardware enable button).
        /// </summary>
        public bool SoftwarePowerEnable()
        {
            if (!AreHWProtectBitsHigh())
            {
                // Dont wast time enabling if alreading enabled. 

                return true;
            }
            else
            {
                var stabalizeSeconds = 4;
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

                    if (!AreHWProtectBitsHigh())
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

        /// <summary>
        /// Return true if succesfully commutated or false if not.
        /// </summary>
        public bool CommutateMainAxes(ComtMode comtMode)
        {
            // Only need to do for T0 because T1 shares the same xy axes. 
            // Give time for power to settle before commutating
            // JJF -- potential infinite loop. Is there a hardware timeout?

            if (AreHWProtectBitsHigh())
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

            _toolHeads.ForEach(th => th.ConfigureRTD());

            Logger.WriteDebug("Resetting Hozzle Safetty Relay...");

            _toolHeads.ForEach(t =>
            {
                t.HozzleSafetyRelayClose.SetState(true.ToDigitalState());

                Thread.Sleep(100);

                t.HozzleSafetyRelayClose.SetState(false.ToDigitalState());

                //send the hozzle CTE ratio to the user programs. 
                Controller101.SetRegister(t.Reg_HozzleCTE_Num.ToString(), t.Settings.Hozzle_CTE_Num);
                Controller101.SetRegister(t.Reg_HozzleCTE_Den.ToString(), t.Settings.Hozzle_CTE_Den);
                Controller101.SetRegister(t.Reg_RefTemp.ToString(), (int)UserSettings.ToolheadStandbyTemps[t.GetId()]);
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
            if(Controller101.UserProgramError)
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
                zLimitOffset = _toolHeads[ActiveToolHeadId].Offsets[2];

            Z0.SetPositionLimits(ToolHeads[0].Z.MinPositionLimit + zLimitOffset, ToolHeads[0].Z.MaxPositionLimit);
        }

        #endregion Public

        #region Protected

        protected void ResetMcodeRequests()
        {
            foreach (var code in Codes)
            {
                if (code.Value is Mcode)
                {
                    foreach (var RequestSetParameter in (code.Value as Mcode).RequestSetParameterList)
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

        #region Nested

        public class BaseNotImplementedException : NotImplementedException
        {
            public BaseNotImplementedException() : base("Implemented in derived class.")
            {

            }
        }

        #endregion Nested
    }
}
