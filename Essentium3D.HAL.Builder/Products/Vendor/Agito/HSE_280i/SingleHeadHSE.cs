using System;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Framework.ModelLibrary.Printer.Client;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.ErrorHandler;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.ModelLibrary.Printer.Client;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Core.Segments;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public class SingleHeadHSE : SingleHeadCalibration, IAgitoProduct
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
         *		JJF -- Need to implement either Is-A or Has-A pattern in this class. Group by functionality. (HseBase, HseSingleHeadBase, HseSingleHead)
         *		JJF -- Remove uses of internal that are not needed or reduce to protected where applicable. 
         *		JJF -- Move members to members region to make code more uniform and readable. 
         *		JJF -- Remove underscores, pascal case, and mixed cases.
         */
        #endregion Description

        #region Members



        #endregion Members

        #region Properties



        #endregion Properties

        #region Constructor

        /// <summary>
        /// Constructor, starts build Single Head Product
        /// </summary>
        public SingleHeadHSE(string configBasePath = null, string configDirName = null)
        {
            if (configBasePath != null)
            {
                HSEFilePaths.CONFIG_BASE_PATH = configBasePath;
            }

            if (configDirName != null)
            {
                HSEFilePaths.CONFIG_FOLDER = configDirName;
            }

            Build();
        }

        #endregion Constructor

        #region Methods

        #region Public

        /// <summary>
        /// Sets the Feedrate Override for the CNC motion
        /// </summary>
        /// <param name="feedrateOverride"> In Percentage </param>
        public void SetFeedRateOverride(int feedrateOverride)
        {
            Controller0.CNCA.SpeedPercents = feedrateOverride;
        }

        public void AbortAll()
        {
            IsAborted = true;
            AbortCalibrationRoutine();
            MainAxes.ForEach(a => a.Abort());
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(e => e.Abort());
            Extruders.ForEach(e => e.Disable());
            Heaters.ForEach(h => h.Disable());
            if (!IsSynchronized)
            {
                SyncAxes_Abort();
            }
            TopoEnable = TopoState.DisableHead;
        }

        /// <summary>
        /// Routine that checks commutation and Errors
        /// </summary>
        public void CheckSystem()
        {
            IsChecking = true;
            foreach (var axis in from Controller cntrl in Controllers
                                 from Axis axis in cntrl.AxesList
                                 select axis)
            {
                if (!axis.IsCommutated)
                {
                    axis.StartCommutation();
                    Thread.Sleep(1000);
                }
                if (!axis.IsCommutated)
                    (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.AXES_CRITICAL_ERRORS, $"{axis.CNCName}", "Missing Commutation"));
            }

            ResetAxes();
            foreach (var axis in from Controller cntrl in Controllers
                                 from Axis axis in cntrl.AxesList
                                 select axis)
            {
                if (!axis.NoFault)
                    (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.AXES_CRITICAL_ERRORS, $"{axis.CNCName}", $"{AgitoErrorMapper.ConFltToHSEAxisErrors(axis.ConFlt)}"));
            }
            IsChecking = false;
        }

        /// <summary>
        /// Reset all axes
        /// </summary>
        public void ResetAxes()
        {
            MainAxes.ForEach(a => a.Reset());
            Extruders.ForEach(a => a.Reset());
            List<bool> heaterEnables = ToolHeadStatusList.Select(th => th.HEnable.Value == ON_OFF.ON).ToList();
            foreach ((AgitoHeater agitoHeater, bool b) in Heaters.Zip(heaterEnables, (heater, b) => (heater, b)))
            {
                agitoHeater.Reset();
                if (!b)
                {
                    agitoHeater.Disable();
                }
            }

            SyncAxes_Reset();
        }

        #region Synchronize Axes Methods

        public void SyncAxes_Enable()
        {
            Controller2.SetRegister<ON_OFF>($"{Controller102_Registers.AXES_SYNCHRONIZE_Z}", ON_OFF.ON);
        }

        public void SyncAxes_Disable()

        {
            Controller2.SetRegister<ON_OFF>($"{Controller102_Registers.AXES_SYNCHRONIZE_Z}", ON_OFF.OFF);
            Logger.WriteLine($"Disabling Sync Axes...");
            SyncAxes_WaitDeSync();
        }

        /// <summary>
        ///
        /// </summary>
        public void SyncAxes_Home()
        {
            Controller2.SetRegister<ON_OFF>($"{Controller102_Registers.AXES_HOME_Z}", ON_OFF.ON);
        }

        /// <summary>
        /// Commands a reset to the Synchronized axes, after reset axis will be in sync mode.
        /// </summary>
        public void SyncAxes_Reset()
        {
            Controller2.SetRegister<ON_OFF>($"{Controller102_Registers.AXES_RESET_Z}", ON_OFF.ON);
            //TODO: Remove while loop
            Logger.WriteLine($"Resetting Sync Axes...");
            Task task = Task.Run(() =>
            {
                while (SynchronizedAxes.Any(a => !a.IsInMotion | a.MotionMode != MotionModeType.ECAM_Dir) | Controller2.GetRegister<bool>($"{Controller102_Registers.AXES_RESET_Z}"))
                {
                    Thread.Sleep(100);
                }
            });
            if (task.Wait(TimeSpan.FromMilliseconds((HAL_EventHandler.Configuration.TimeOut_ResetAxis))))
                return;
            else
            {
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, "SyncAxes Reset", "Timeout"));
                return;
            }
        }

        public void SyncAxes_Abort()
        {
            if (Controller2.GetRegister<bool>(Controller102_Registers.AXES_HOME_Z))
                SynchronizedAxes.ForEach(a => a.Abort());
            Controller2.SetRegister<ON_OFF>($"{Controller102_Registers.AXES_ABORT_Z}", ON_OFF.ON);
        }

        /// <summary>
        /// Returns true if Timeout error
        /// </summary>
        internal bool SyncAxes_WaitDeSync()
        {
            Task task = Task.Run(() =>
            {
                while (IsSynchronized)
                {
                    Thread.Sleep(100);
                }
            });
            if (task.Wait(TimeSpan.FromMilliseconds((HAL_EventHandler.Configuration.TimeOut_Desync))))
                return false;
            else
            {
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, "SyncAxes Wait_Desync", "Timeout"));
                return true;
            }
        }

        #endregion Synchronize Axes Methods

        public dynamic GetStatus()
        {


            IToolHeadStatus statusToolHead = ToolHeadStatusList[ActiveToolHeadId];
            ICNCStatus statusCNC = CNCStatus;

            // start stopwatch on first poll
            if (!_trendStopWatch.IsRunning)
                _trendStopWatch.Start();

            long ts = _trendStopWatch.ElapsedTicks;
            PrinterStatus im = new PrinterStatus()
            {
                lightOnOff = false,
                AbIndex = 0,
                AblTouchSensor = statusToolHead.TouchSensor.Value,
                ActiveAblDone = false, // TODO: need to pull out abl completion via z offsets or flag
                ActiveTouchDone = false, // TODO: so we don't have to wait, needs to be implemented as it's own method or state
                AutoBedLevelIterations = null,
                AutoBedLevelPoints = null,
                Axe1Warnings = 0,
                Axe2Warnings = 0,
                Axe3Warnings = 0,
                Axe4Warnings = 0,
                Axe5Warnings = 0,
                Axe6Warnings = 0,
                Axe7Warnings = 0,
                AxeEStatus = 0,
                AxeHStatus = 0,
                AxeXStatus = 0,
                AxeYStatus = 0,
                AxeZ1Status = 0,
                AxeZ2Status = 0,
                AxeZ3Status = 0,
                BedPlanarizationPoints = null,
                BedPlanarizationResult = null,
                BedRequest = false,
                BedTarget = 0,
                BlPointsFn = "",
                CoolDownTime = 6, // S model cooldown
                //DecayHeight = 0,
                DemandPathVelocity = statusCNC.FeedRate.Value,
                DoorPolarity = false,
                //ElapsedPrintingTime = 0,
                Enable = false, // should likely get filled by state machine
                EnableTopo = false,
                Error = new ErrorInformation(), // no errors
                FanDuty = statusToolHead.PartFanDuty.Value,
                //FirstLayerOffset = 0,
                Hozzle = statusToolHead.HEnable.Value == ON_OFF.ON,
                //HozzleCTE = 0,
                HozzleCte = 0,
                HozzleTargetTemperature = statusToolHead.HTargetTemperature.Value,
                HozzleTemperature = statusToolHead.HTemperature.Value,
                HozzleTemperatureRef = statusToolHead.HTargetTemperature.Value,
                InPhaseX = true, // we aren't out of phase
                IOBoardStatus = null,
                Ir1Request = false,
                Ir1Target = 0,
                Ir2Request = false,
                Ir2Target = 0,
                IR2Valid = false,
                JogDistanceE = EDistance,
                JogDistanceXY = XYDistance,
                JogDistanceZ = ZDistance,
                JogMaxVelocityE = 250, // TODO: load from config
                JogMaxVelocityXY = 100, // TODO: load from config
                JogMaxVelocityZ = 100, // TODO: load from config
                JogVelocityE = ESpeed,
                JogVelocityXY = XYSpeed,
                JogVelocityZ = ZSpeed,
                MidasVersion = $"Agito HAL {FileVersionInfo.GetVersionInfo(System.Reflection.Assembly.GetExecutingAssembly().Location).ProductVersion ?? ""}",
                Model = ModelLibrary.Printer.Enums.ModelsEnum.HT,
                OffSet = _currentToolhead.TriggerDistance,
                Override = FeedrateOverride,
                PartFan = statusToolHead.PartFanEnable.Value == ON_OFF.ON,
                Pause = IsPrintPaused,
                PositionE = statusToolHead.PositionE.Value,
                PositionLimits = new List<LimitValues>(new LimitValues[] {
                    new LimitValues {
                        Axe = Framework.ModelLibrary.Printer.Enums.AxesEnum.X,
                        MaxMeasuredValue = _currentToolhead.X.MaxPositionLimit,
                        MinMeasuredValue = _currentToolhead.X.MinPositionLimit,
                        MaxTargetValue = _currentToolhead.X.MaxPositionLimit,
                        MinTargetValue = _currentToolhead.X.MinPositionLimit
                    },
                    new LimitValues {
                        Axe = Framework.ModelLibrary.Printer.Enums.AxesEnum.Y,
                        MaxMeasuredValue = _currentToolhead.Y.MaxPositionLimit,
                        MinMeasuredValue = _currentToolhead.Y.MinPositionLimit,
                        MaxTargetValue = _currentToolhead.Y.MaxPositionLimit,
                        MinTargetValue = _currentToolhead.Y.MinPositionLimit
                    },
                    new LimitValues {
                        Axe = Framework.ModelLibrary.Printer.Enums.AxesEnum.Z,
                        MaxMeasuredValue = _currentToolhead.Z.MaxPositionLimit,
                        MinMeasuredValue = _currentToolhead.Z.MinPositionLimit,
                        MaxTargetValue = _currentToolhead.Z.MaxPositionLimit,
                        MinTargetValue = _currentToolhead.Z.MinPositionLimit
                    }
                }),
                PositionX = statusToolHead.PositionX.Value,
                PositionY = statusToolHead.PositionY.Value,
                PositionZ1 = statusToolHead.PositionZ.Value,
                PrinterParameters = new ParametersConfiguration() // possibly fill this in from IProcess
                {
                    ExtrucionCompensation = statusToolHead.KValue.Value,
                    ExtrucionMultiplier = 1,
                    LayerCorrectionAmount = 0.05,
                    ParkPositionE = _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.E],
                    ParkPositionX = _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.X],
                    ParkPositionY = _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y],
                    ParkPositionZ = _currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Z],
                    StandByTempetureBed = 60,
                    StandByTempetureH1 = ActiveToolHeadId == 0 ? UserParameters.StanbyTemp_H0 : UserParameters.StanbyTemp_H1,
                    StandByTempetureIR1 = 20,
                    StandByTempetureIR2 = 20,
                    UtilityPositionX = _currentToolhead.ParkParameters[ParkOptions.Door][(int)ParkArgs.X],
                    UtilityPositionY = _currentToolhead.ParkParameters[ParkOptions.Door][(int)ParkArgs.Y],
                    UtilityPositionZ = _currentToolhead.ParkParameters[ParkOptions.Door][(int)ParkArgs.Z],
                },
                PrintFile = "",
                ProbeDistance = 0,
                Progress = 0,
                SafetyDoor = false, // ?
                SpeedMode = false, // ?
                Status = 0,
                SubStatus = 0, // also needs to be set in process, may not be applicable
                TrendCurrentExtruder = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.ECurrent.Value },
                TrendCurrentHozzle = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.HCurrent.Value },
                TrendHozzleSetTemperature = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.HTargetTemperature.Value },
                TrendHozzleTemperature = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.HTemperature.Value },
                TrendPositionZ = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.PositionZ.Value },
                TrendVelocity = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.VelZ.Value },
                TrendVelocityE = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.VelE.Value },
                TrendVelocityX = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.VelX.Value },
                TrendVelocityY = new TrendValue<double> { TimeStamp = ts, Value = statusToolHead.VelY.Value },
                VacuumError = false,
                VacuumOnOff = false,
                Warnings = false,
                ZHomeLearnedDone = true // Not sure if agito needs this anymore with the new bed level
            };

            return im;
        }

        public bool HomeAll()
        {
            int i = 0;

            TopoEnable = TopoState.Disabled;

            if (!IsSynchronized)
            {
                string location = "Homing";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return false;
            }

            EnableDynamicJogLimits = false;
            bool syncedHomeFlag = false;
            if (!MachineParameters.SkipSyncedZHome)
            {
                _mreCalibration.Set();

                Z1.SetPositionLimits(0, 10000);
                if (_mreCalibration.WaitOne(100) == false)
                {
                    return false;
                }

                //Synced motion down to first home flag.

                bool z1HomeFlagStatus = Z1.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                bool z2HomeFlagStatus = Z2.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                bool z3HomeFlagStatus = Z3.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                if (z1HomeFlagStatus || z2HomeFlagStatus || z3HomeFlagStatus)
                    syncedHomeFlag = true;
                else
                    Z1.JogVelocity(Directions.POSITIVE, MachineParameters.ZHomeSpeed);

                while (Z1.IsInMotion)
                {
                    if (_mreCalibration.WaitOne(100) == false)
                    {
                        return false;
                    }

                    z1HomeFlagStatus = Z1.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                    z2HomeFlagStatus = Z2.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);
                    z3HomeFlagStatus = Z3.StatusRegister.HasFlag(StatReg.HOME_SWITCH_ENABLED);

                    i = (i + 1) % 20;
                    if (i == 0)
                    {
                        Logger.WriteLine("Z1 Flag Status: " + z1HomeFlagStatus.ToString());
                        Logger.WriteLine("Z2 Flag Status: " + z2HomeFlagStatus.ToString());
                        Logger.WriteLine("Z3 Flag Status: " + z3HomeFlagStatus.ToString());
                    }

                    if (z1HomeFlagStatus || z2HomeFlagStatus || z3HomeFlagStatus)
                    {
                        Logger.WriteLine("Hit flag, Stopped");
                        syncedHomeFlag = true;
                        Z1.Stop();
                        while (Z1.IsInMotion)
                        {
                            i = (i + 1) % 20;
                            if (i == 0)
                            {
                                Logger.WriteLine("Waiting for Z to stop");
                            }

                            if (_mreCalibration.WaitOne(100) == false)
                            {
                                return false;
                            }
                        }
                        if (_mreCalibration.WaitOne(100) == false)
                        {
                            return false;
                        }
                    }
                }
                if (_mreCalibration.WaitOne(100) == false)
                {
                    return false;
                }
            }

            // Skip de-synced homing if synced homing was never succesful and we ran synced homing.
            if (syncedHomeFlag == false && !MachineParameters.SkipSyncedZHome)
            {
                string message = "Error on Synced Homing. Home did not complete Homing.";
                Logger.WriteLine(message);
                return false;
            }

            Logger.WriteLine("Starting De-synced homing sequence.");
            // De-Synced homing routine.
            HAL_EventHandler.DisableEvents |= HSE_Events.SYNC_AXES_ERROR;
            SyncAxes_Disable();
            SyncAxes_Home();
            Z1.Home();

            // If we skip the synced home, wait so that the Z axis can move down before starting to home other axes.
            if (MachineParameters.SkipSyncedZHome)
                Thread.Sleep(ProductParameters.HomeWaitZ);

            foreach (AgitoMainAxis axis in MainAxes)
            {
                if (axis == Z1)
                {
                    continue;
                }
                axis.Home();
            }

            while (ToolHeads[0].IsInMotion || ToolHeads[1].IsInMotion || Z2.IsInMotion || Z3.IsInMotion)
            {
                i = (i + 1) % 20;
                if (i == 0)
                {
                    Logger.WriteLine("Waiting for axes to stop");
                }
                if (_mreCalibration.WaitOne(100) == false)
                {
                    HAL_EventHandler.DisableEvents &= ~HSE_Events.SYNC_AXES_ERROR;
                    return false;
                }
            }

            if (_mreCalibration.WaitOne(100) == false)
            {
                HAL_EventHandler.DisableEvents &= ~HSE_Events.SYNC_AXES_ERROR;
                return false;
            }


            // If home is not succesful, make sure to reset sync the Z axes to avoid tilt.
            SyncAxes_Reset();
            HAL_EventHandler.DisableEvents &= ~HSE_Events.SYNC_AXES_ERROR;

            // This sets the max limit to the home position + offset, no matter the max limit was before. 
            // - Protects against not being able to complete a home sequence if someone messed up the z max limit value. 
            MachineParameters.ZMaxLimit = Math.Round(MachineParameters.ZHomePosition + MachineParameters.ZMaxLimOffset, 0); // Set Z max limit to ZHome + 5mm.
                                                                                                                            // serialize JSON directly to a file
            string machineParamsPath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.MACHINE_PARAMS}";
            File.WriteAllText(machineParamsPath, JsonConvert.SerializeObject(MachineParameters, Formatting.Indented));

            SetDefaultLimits();

            EnableDynamicJogLimits = true;

            // If home is successful and we get to the end of the routine, return true.
            return IsHomeSuccessful;
        }

        public void DisableAll()
        {
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(a => a.Disable());
            Heaters.ForEach(a => a.Disable());
            SyncAxes_Disable();
        }

        /// <summary>
        /// Set Current Positions with preloaded home values
        /// !!Pending to Load Home Positions from config file
        /// </summary>
        public void SetHomePositions()
        {

            //Reload MachineParameters in case ABL was performed already
            ReloadMachineParameters();

            //Set Limits
            SetDefaultLimits();

            foreach (AgitoToolhead th in _toolHeads)
            {
                th._x.Disable();
                th._y.Disable();
                th._x.SetPosition(th.X.HomePosition);
                th._y.SetPosition(th.Y.HomePosition);
                th._x.Enable();
                th._y.Enable();
            }

            HAL_EventHandler.DisableEvents |= HSE_Events.SYNC_AXES_ERROR;
            SyncAxes_Disable();

            // Disable motors so SetPosition behaves well
            Z1.Disable();
            Z2.Disable();
            Z3.Disable();

            Z2.SetPositionLimits(Z2.InitialConfiguration.MinPositionLimit, Z2.InitialConfiguration.MaxPositionLimit);
            Z3.SetPositionLimits(Z3.InitialConfiguration.MinPositionLimit, Z3.InitialConfiguration.MaxPositionLimit);

            //Set home positions
            Z1.SetPosition(MachineParameters.ZHomePosition);
            Z2.SetPosition(MachineParameters.ZHomePosition);
            Z3.SetPosition(MachineParameters.ZHomePosition);

            // Re-enable everything for sync
            Z1.Enable();
            Z2.Enable();
            Z3.Enable();

            SyncAxes_Reset();
            HAL_EventHandler.DisableEvents &= ~HSE_Events.SYNC_AXES_ERROR;
            SyncAxes_SetOffsets(MachineParameters.PhaseZ2, MachineParameters.PhaseZ3);
        }

        public void EnableAll()
        {
            MainAxes.ForEach(a => a.Enable());
            Extruders.ForEach(e => e.Enable());
            Heaters.ForEach(h => h.Enable());
            SyncAxes_Reset();
        }

        public bool IsJogging(HSE_AxisID axisId)
        {
            return GetAxisByAxisId(axisId).IsInMotion;
        }

        public void GroupMoveRelative(MoveRelativeCommand distances)
        {

            EnableDynamicJogLimits = true;
            _currentToolhead.X.MoveRelative(distances.X < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.X, distances.XYSpeed == 0 ? this.XYSpeed : distances.XYSpeed);
            _currentToolhead.Y.MoveRelative(distances.Y < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Y, distances.XYSpeed == 0 ? this.XYSpeed : distances.XYSpeed);
            _currentToolhead.Z.MoveRelative(distances.Z < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Z, distances.ZSpeed == 0 ? this.ZSpeed : distances.ZSpeed);
        }

        public void Jog(HSE_AxisID id, JogType jogType, Directions direction)
        {

            EnableDynamicJogLimits = true;
            Axis axis = this.GetAxisByAxisId(id);
            double distance, speed;
            switch (id)
            {
                case HSE_AxisID.X0:
                case HSE_AxisID.Y0:
                case HSE_AxisID.X1:
                case HSE_AxisID.Y1:
                    distance = XYDistance;
                    speed = XYSpeed;
                    break;

                case HSE_AxisID.E0:
                case HSE_AxisID.E1:
                    distance = EDistance;
                    speed = ESpeed;
                    break;

                case HSE_AxisID.Z1:
                    distance = ZDistance;
                    speed = ZSpeed;
                    break;

                default:
                    distance = 0;
                    speed = 0;
                    break;
            }

            switch (jogType)
            {
                case JogType.DISTANCE:
                    axis.MoveRelative(direction, distance, speed);
                    break;

                case JogType.VELOCITY:
                    axis.JogVelocity(direction, speed);
                    break;

                default:
                    break;
            }
        }

        private Axis GetAxisByAxisId(HSE_AxisID axisId)
        {
            // Modifying to be

            Axis axis = MainAxes.FirstOrDefault(a => a.ID == axisId);
            if (axis == null)
                axis = Extruders.FirstOrDefault(a => a.ID == axisId);
            if (axis == null)
                throw new HALException($"{axisId} is not declared in product");
            return axis;
        }

        public void Recover()
        {
            IsChecking = true;
            MainAxes.ForEach(a => a.Reset());
            MainAxes.ForEach(a => a.MotionMode = MotionModeType.PTP);
            SyncAxes_Reset();
            Heaters.ForEach(h => h.Reset());
            Heaters.ForEach(h => h.Disable());
            IsAborted = false;
            HAL_EventHandler.DisableEvents &= ~HSE_Events.SYNC_AXES_ERROR;
            IsChecking = false;
        }

        public void PrepareMachine()
        {
            IsChecking = true;
            Logger.WriteLine("Start Prepare Machine Routine");
            Logger.WriteLine("Downloading Parameters..");
            MainAxes.ForEach(a => a.Disable());
            MainAxes.ForEach(a => a.DownloadParameters(a.InitialConfiguration));
            MainAxes.ForEach(a => a.Acceleration = (a.InitialConfiguration.MaxAcceleration));
            MainAxes.ForEach(a => a.Deceleration = (a.InitialConfiguration.MaxAcceleration));
            HAL_EventHandler.DisableEvents |= HSE_Events.SYNC_AXES_ERROR;
            SyncAxes_Abort();
            //Wait For SyncAxes Desync
            if (SyncAxes_WaitDeSync())
            {
                return;
            }
            _toolHeads.ForEach(th => th.ConfigureRTD());
            SynchronizedAxes.ForEach(a => a.DownloadParameters(a.InitialConfiguration));
            SynchronizedAxes.ForEach(a =>
            {
                a.Acceleration = (a.InitialConfiguration.MaxAcceleration);
                a.Deceleration = (a.InitialConfiguration.MaxAcceleration);
            }
            );
            SyncAxes_Disable();

            SetDefaultLimits();
            SafeToolHeadDistance = MachineParameters.ToolHeadSafeDistance;
            EnableDynamicJogLimits = true;
            // Close all relays
            Logger.WriteLine("Resetting Hozzle Safety Relay...");
            _toolHeads.ForEach(t =>
            {
                t.HozzleSafetyRelayClose.Set(true);
                Thread.Sleep(100);
                t.HozzleSafetyRelayClose.Set(false);
            });

            _toolHeads.ForEach(t =>
            {
                Controller0.SetRegister<int>(t.Reg_HozzleCTE_Num.ToString(), Z1.ConvertToCounts(t.DefaultConfiguration.Hozzle_CTE_Num)); // Convert only the numerator to counts.
                Controller0.SetRegister<int>(t.Reg_HozzleCTE_Den.ToString(), (t.DefaultConfiguration.Hozzle_CTE_Den));

            });
            // Close all relays
            Logger.WriteLine("Recovering Standby Machine Status...");
            Recover();
            IsChecking = false;

            Messenger0.SetRegister<bool>(Controller101_Registers.BM_ENABLE_E0, ProductParameters.EnableBeastModeExtrusion);
            Messenger0.SetRegister<bool>(Controller101_Registers.BM_ENABLE_E1, ProductParameters.EnableBeastModeExtrusion);

            string bmEnable = ProductParameters.EnableBeastModeExtrusion ? "Enabled" : "Disabled";
            Logger.WriteLine($"Best Mode Extrusion: {bmEnable}");

            Logger.WriteLine("Done Prepare Machine Routine");
        }

        public void SetHeaterTemp(double temp)
        {
            _currentToolhead.Heater.SetTemp(temp);
        }

        public double GetHeaterTemp(int toolHead)
        {
            if (_toolHeads.Count > toolHead)
            {
                return _toolHeads[toolHead].Heater.GetTemp();
            }
            return 0.0;
        }

        public bool IsHeaterAtTemp(double percentThreshold = 5, int toolhead = -1, bool waitCheckCooldown = false)
        {
            // default to active toolhead
            toolhead = toolhead == -1 ? (int)_currentToolhead.ID : toolhead;
            double standbyTemp = toolhead == 0 ? UserParameters.StanbyTemp_H0 : UserParameters.StanbyTemp_H1;

            double temp = ToolHeads[toolhead].Heater.GetTemp();
            double setpoint = ToolHeads[toolhead].Heater.GetSetPoint();

            if (waitCheckCooldown)
            {
                // special case for setpoints that are below temperatures that can be cooled easily
                if (setpoint < 100)
                {
                    return temp < Math.Max(100, standbyTemp);
                }

                return Math.Abs((setpoint - temp)) <= (setpoint * (percentThreshold / 100.0));
            }
            else
            {
                return temp > (setpoint * (100 - percentThreshold) / 100);
            }


        }

        public void StopAxis(HSE_AxisID axisId)
        {
            Axis axis = GetAxisByAxisId(axisId);
            axis.Stop();
        }

        public void SetStandbyTemp(double temp)
        {
            //Consider adding Toolhead UserParams
            if (_currentToolhead.ID == HSE_ToolHeadID.T0)
                UserParameters.StanbyTemp_H0 = temp;
            if (_currentToolhead.ID == HSE_ToolHeadID.T1)
                UserParameters.StanbyTemp_H1 = temp;
        }

        public Axis GetToolHeadAxis(string axis, int toolId)
        {
            return _toolHeads[toolId].GetAxisByKey(axis[0]);
        }

        /*
        public string ReportAxisError()
        {
            StringBuilder sb = new StringBuilder();
            int initialLength = sb.Length;
            sb.AppendLine("Summary of Axes Errors:");
            foreach (var axis in from Axis axis in MainAxes.Concat(SynchronizedAxes).ToList()
                                 where axis.ConFlt != ConFlt.NO_FAULT
                                 select axis)
            {
                sb.AppendLine($"{axis.CNCName} error: {axis.ConFlt}");
            }
            if (sb.Length == initialLength)
                sb.AppendLine("No Errors!");
            return sb.ToString();
        }
        */

        /// <summary>
        /// Starts Timer that refresh machine data
        /// </summary>
        /// <param name="refreshRate"> In milliseconds </param>
        public void StartRefreshData(int refreshRate = 0)
        {
            _statusHandler.Start();
            HAL_EventHandler.Start();
        }

        /// <summary>
        /// Stop Timer that refresh machine data
        /// </summary>
        public void StopRefreshData()
        {
            _statusHandler.Stop();
            HAL_EventHandler.Stop();
        }

        /// <summary>
        /// Returns true if there is an Axes in Error State
        /// </summary>
        /// <returns></returns>
        public bool CheckAxesErrors()
        {
            return Controller0.AxesError | Controller2.AxesError;
        }

        public string ReportPrintProgress()
        {
            return $"Printing Segment: {CNCStatus.InMotionId.RawValue} / " +
                   $"Last Loaded Segment {CNCStatus.LastInBufferId.RawValue} :: " +
                   $"Printing Gcode {_gcodeSegmentStreamer.SegmentToGcodeLine(CNCStatus.InMotionId.RawValue)} / " +
                   $"Last Load Gcode {_gcodeSegmentStreamer.SegmentToGcodeLine(CNCStatus.LastInBufferId.RawValue)} / " +
                   $"Total Gcode {_gcodeTotal}";
        }

        public string ReportExtruderRegisters(int extruderId = 0)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append($"UserMode: {Extruders[extruderId].UserMode} | ");
            sb.Append($"IsInMotion: {Extruders[extruderId].IsInMotion} | ");
            sb.Append($"MotionMode: {(MotionModeType)Extruders[extruderId].MotionMode} | ");
            sb.Append($"Sync_Enabled: {Controller0.GetRegister<int>(Extruders[extruderId].CncSynchronizationEnabled.ToString())} | ");
            sb.Append($"Ratio: {Controller0.GetRegister<int>(Extruders[extruderId].CncRatio.ToString())} | ");
            sb.Append($"kValue: {Controller0.GetRegister<int>(Extruders[extruderId].CncKValue.ToString())} | ");
            sb.Append($"Speed: { Extruders[extruderId].Velocity} |");
            if (extruderId == 0)
                sb.Append($"prevCNCVel: {Controller0.GetRegister<int>(Controller101_Registers.PREVIOUS_CNC_VELOCITY_E0)}");
            else
                sb.Append($"prevCNCVel: {Controller0.GetRegister<int>(Controller101_Registers.PREVIOUS_CNC_VELOCITY_E1)}");
            return sb.ToString();
        }

        public void DisableHeater()
        {
            _currentToolhead.Heater.Disable();
        }

        public void EnableHeater()
        {
            _currentToolhead.Heater.Enable();
        }

        public void ResetLatchedErrors()
        {
            IsAborted = false;
            //foreach (var axis in from Controller cntrl in Controllers
            //                     from Axis axis in cntrl.AxesList
            //                     select axis)
            //{
            //    axis.ClearErrors();
            //}
            HAL_EventHandler.ClearLatchedErrors();
        }

        public double GetHeaterSetPoint(int toolHead)
        {
            if (_toolHeads.Count > toolHead)
            {
                return _toolHeads[toolHead].Heater.GetSetPoint();

            }
            return 0.0;
        }

        public void ResetControllerPrograms()
        {
            foreach (Controller cntr in Controllers)
            {
                cntr.UPManager.HaltAll();
                cntr.UPManager.ResetAll();
                cntr.UPManager.RunMainTask();
            }
            Task task = Task.Run(() =>
            {
                while (Controllers.Any(c => c.UPManager.ProgStat[1] == Essentium3D.Agito.Domain.ThreadState.Halted))
                {
                    Thread.Sleep(500);
                }
            });
            if (task.Wait(TimeSpan.FromMilliseconds((HAL_EventHandler.Configuration.TimeOut_ResetPrograms))))
            {
                SafeToolHeadDistance = MachineParameters.ToolHeadSafeDistance;
                EnableDynamicJogLimits = true;
                return;
            }
            else
            {
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.USER_PROGRAM_ERROR, "Reset Programs Timeout", "Timeout"));
                return;
            }

        }

        public void StartDataLogging()
        {
            ConfigureLogger(Controller0, isMainCNC: true);
            Controller0.DataLogger.LogFileName = $"{DateTime.Now.ToString("yyyy-MM-dd--HH-mm")}_{Path.GetFileNameWithoutExtension(FileName)}_101.txt";
            Controller0.DataLogger.LogFilePath = LogDataFilePath;
            List<string> columnNames = new List<string> { "TimeStamp[sec]", "Logging ID",
                "X0_PosRef", "X0_Pos", "X0_VelRef", "X0_Vel", "X0_Current",
                "Y0_PosRef", "Y0_Pos", "Y0_VelRef", "Y0_Vel", "Y0_Current",
                "Z1_PosRef", "Z1_Pos", "Z1_VelRef", "Z1_Vel", "Z1_Current",
                "E0_PosRef", "E0_Pos", "E0_VelRef", "E0_Vel", "E0_Current",
                "X1_PosRef", "X1_Pos", "X1_VelRef", "X1_Vel", "X1_Current",
                "Y1_PosRef", "Y1_Pos", "Y1_VelRef", "Y1_Vel", "Y1_Current",
                "E1_PosRef", "E1_Pos", "E1_VelRef", "E1_Vel", "E1_Current",
                "H0_TempRef", "H0_Temp", "H1_TempRef", "H1_Temp", "CNC_SegmentID",};
            LoggerHeader loggerHeader = new LoggerHeader
            {
                ColumnNames = columnNames,
                Description = "This file contains Axis data of: X0/1, Y0/1, E0/1, Z1, H0/1, CNC Segment ID",
                FileName = FileName,
                MachineID = "000"
            };
            Controller0.DataLogger.StartUploadTimer(loggerHeader);

            ConfigureLogger(Controller2);
            Controller2.DataLogger.LogFileName = $"{DateTime.Now.ToString("yyyy-MM-dd--HH-mm")}_{Path.GetFileNameWithoutExtension(FileName)}_103.txt";
            Controller2.DataLogger.LogFilePath = LogDataFilePath;
            columnNames = new List<string> { "TimeStamp[sec]", "Logging ID",
                "Z2_PosRef", "Z2_Pos", "Z2_VelRef", "Z2_Vel", "Z2_Current",
                "Z3_PosRef", "Z3_Pos", "Z3_VelRef", "Z3_Vel", "Z3_Current",
                "H0_PosRef", "H0_Pos", "H0_VelRef", "H0_Vel", "H0_Current",
                "H1_PosRef", "H1_Pos", "H1_VelRef", "H1_Vel", "H1_Current"};

            loggerHeader = new LoggerHeader
            {
                ColumnNames = columnNames,
                Description = "This file contains Axis data of: Z1, Z2, H0, H1",
                FileName = FileName,
                MachineID = "000"
            };
            Controller2.DataLogger.StartUploadTimer(loggerHeader);

        }

        public void StopDataLogging()
        {
            Controller0.DataLogger.StopUploadTimer();
            Controller2.DataLogger.StopUploadTimer();
        }

        public void OpenLatestDataLog()
        {
            Process.Start(ProductParameters.DefaultTextEditor, $"{Controller0.DataLogger.LogFilePath}{Controller0.DataLogger.LogFileName}");
        }

        private void ConfigureLogger(Controller controller, bool isMainCNC = false)
        {
            controller.DataLogger.Gap = controller.InitialConfiguration.DataLoggerGap;
            controller.DataLogger.LogMode = controller.InitialConfiguration.DataLoggerMode;
            controller.DataLogger.UploadRefreshPeriod = controller.InitialConfiguration.UploadRefreshPeriod;
            controller.DataLogger.ConfigureLoggerDefault(controller.AxesList);
            //TODO: Make logging configuration more interactive or configurable
            if (isMainCNC)
            {
                for (int i = 0; i < _toolHeads.Count; i++)
                {
                    AgitoToolhead toolhead = _toolHeads[i];
                    Register tempRef = null;
                    Register temp = null;
                    switch (toolhead.ID)
                    {
                        case HSE_ToolHeadID.T0:
                            tempRef = new Register(Controller101_Registers.TEMPERATURE_REFERENCE_H0);
                            temp = new Register(Controller101_Registers.TEMPERATURE_H0);
                            break;
                        case HSE_ToolHeadID.T1:
                            tempRef = new Register(Controller101_Registers.TEMPERATURE_REFERENCE_H1);
                            temp = new Register(Controller101_Registers.TEMPERATURE_H1);
                            break;
                        default:
                            break;
                    }
                    if (tempRef != null && temp != null)
                    {
                        controller.DataLogger.ConfigureLogDataEntry(toolhead._extruder, $"{tempRef.ArrayType}", isArray: true, tempRef.Index, 8, 2 * i + 1);
                        controller.DataLogger.ConfigureLogDataEntry(toolhead._extruder, $"{temp.ArrayType}", isArray: true, temp.Index, 8, 2 * i + 2);
                    }
                }
                // ADD CNC Segment ID
                controller.DataLogger.ConfigureLogDataEntry(_toolHeads[0]._x, $"CNCAStatus", isArray: true, index: 9, group: 8, 5);
            }
        }

        public void ConnectAxes()
        {
            List<Axis> axes = new List<Axis>();
            axes.AddRange(Controller0Axes);
            axes.AddRange(Controller2Axes);
            foreach (Axis axis in axes)
            {
                if (axis.ConnectionStatus != CiStatus_1.CONNECTED)
                {
                    axis.Connect();
                }
            }
        }

        public void CommutateMainAxes(ComtMode mode)
        {
            this.HAL_EventHandler.DisableEvents |= HSE_Events.AXES_CRITICAL_ERRORS;
            foreach (AgitoToolhead th in _toolHeads)
            {
                th._x.CommutationMode = mode;
                th._x.StartCommutation();
                th._y.CommutationMode = mode;
                th._y.StartCommutation();
            }
            Logger.WriteLine($"Commutating XY Axes...");
            Task task = Task.Run(() =>
            {
                while (IsCommutating)
                {
                    Thread.Sleep(500);
                }
            });
            if (task.Wait(TimeSpan.FromMilliseconds((HAL_EventHandler.Configuration.TimeOut_ResetPrograms))))
                return;
            else
            {
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.AXES_NON_CRITICAL_ERROR, "Main Axis Commutation", "Timeout"));
            }
            this.HAL_EventHandler.DisableEvents &= ~HSE_Events.AXES_CRITICAL_ERRORS;

        }

        public void LoadUserProgram(string upPath101, string upPath103)
        {
            StopDataLogging();
            StopRefreshData();
            Controller0.UPManager.HaltAll();
            Controller2.UPManager.HaltAll();
            AbortAll();
            Controller0Axes.ForEach(a => a.Disable());
            Controller2Axes.ForEach(a => a.Disable());
            Thread.Sleep(1000);
            AbortAll();
            Controller0Axes.ForEach(a => a.Disable());
            Controller2Axes.ForEach(a => a.Disable());
            Thread.Sleep(4000);

            up101Done = false;
            up103Done = false;

            Controller0.LoadUserProgram(upPath101, onEnd: delegate (string s)
            {
                if (s == "")
                {
                    Controller0.UPManager.HaltAll();
                    Controller0.UPManager.ResetAll();
                    Controller0.UPManager.RunMainTask();
                    up101Done = true;
                }
                Logger.WriteLine($"UP Download 101 Done {s}");
            });

            Controller2.LoadUserProgram(upPath103, onEnd: delegate (string s)
            {
                if (s == "")
                {
                    Controller2.UPManager.HaltAll();
                    Controller2.UPManager.ResetAll();
                    Controller2.UPManager.RunMainTask();
                    up103Done = true;
                }
                Logger.WriteLine($"UP Download 103 Done {s}");
            });
        }

        public void SaveStandbyTemp(double temp, int toolhead = -1)
        {
            int id = toolhead == -1 ? (int)_currentToolhead.ID : toolhead;

            // serialize JSON directly to a file
            string configPath = $"{configFilePath}{HSEFileNames.USER_PARAMS}";

            UserParametersType userParameters = ConfigurationFileManager.LoadConfigurationFile<UserParametersType>(configPath);

            switch (id)
            {
                case 0:
                    userParameters.StanbyTemp_H0 = temp;
                    break;
                case 1:
                    userParameters.StanbyTemp_H1 = temp;
                    break;
                default:
                    break;
            }

            File.WriteAllText(configPath, JsonConvert.SerializeObject(userParameters, Formatting.Indented));
        }

        public void SavePark(int toolhead = -1)
        {
            int id = toolhead == -1 ? (int)_currentToolhead.ID : toolhead;

            string configFile = id == 0 ? HSEFileNames.TOOLHEAD_0 : HSEFileNames.TOOLHEAD_1;

            // serialize JSON directly to a file
            string configPath = $"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{configFile}";

            ToolHeadParametersType toolHeadConfig = ConfigurationFileManager.LoadConfigurationFile<ToolHeadParametersType>(configPath);

            toolHeadConfig.ParkParameters = _toolHeads[id].ParkParameters;

            File.WriteAllText(configPath, JsonConvert.SerializeObject(toolHeadConfig, Formatting.Indented));
        }

        public void Wipe(int toolhead)
        {
            var _converter = new AgitoConverter(_toolHeads, CNCParameters, MachineParameters);

            var initialParkSegments = Utilities.GenerateParkSegments(ParkOptions.G27_M125, _toolHeads[toolhead], 100);
            initialParkSegments.AddRange(Utilities.GenerateParkSegments(ParkOptions.Purge, _toolHeads[toolhead], 100));
            var wipeSegments = Utilities.GenerateWipeSegments(2, new List<AgitoToolhead> { _toolHeads[toolhead] });
            var parkSegments = Utilities.GenerateParkSegments(ParkOptions.G27_M125, _toolHeads[toolhead]);
            parkSegments.AddRange(Utilities.GenerateParkSegments(ParkOptions.Purge, _toolHeads[toolhead]));

            Controller0.CNCB.PushMultipleSegments(initialParkSegments);
            Controller0.CNCB.PushMultipleSegments(_converter.CreateInitialConfigurations());
            Controller0.CNCB.PushMultipleSegments(wipeSegments);
            Controller0.CNCB.PushMultipleSegments(parkSegments);

            Controller0.CNCB.Start();
        }

        public virtual void StartCNC()
        {
            IsPrintPaused = false;
            // File Conversion
            Logger.WriteLine("Converting Gcode...");
            string fileToProcess = Path.Combine(FileDirectory, FileName);
            _gcodeSegmentStreamer = new GcodeSegmentStreamer(fileToProcess, _toolHeads.ToList<AgitoToolhead>(), CNCParameters, MachineParameters, ProductParameters.StreamBufferSize ?? 50);

            // Buffer Preparation
            Controller0.CNCA.Clear();
            Controller0.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            _toolHeads.ForEach(t => t._extruder.Enable());
            Logger.WriteLine($"Initial Buffer size: {Controller0.CNCA.FreeSpace}, number of GCodeLines = {_gcodeSegmentStreamer.TotalGcodeLines}");
            _gcodeTotal = _gcodeSegmentStreamer.TotalGcodeLines;

            Logger.WriteLine($"Downloading Segments...");
            FillBuffer(ProductParameters.ComputerBufferSize);
            Logger.WriteLine($"After Preload Buffer size: {Controller0.CNCA.FreeSpace}, number of Remaining Lines = {_gcodeSegmentStreamer.TotalGcodeLines - _gcodeSegmentStreamer.LastProcessedGcodeLine}");
            _toolHeads.ForEach(t => t._extruder.ResetJamCounter());
            Controller0.CNCA.Start();
            Controller0.CNCA.Unpause();
        }

        public virtual void RestartCNC()
        {
            PopPrintState();
            PauseCNC();

            IsPrintPaused = false;

            //string fileToProcess = Path.Combine(FileDirectory, FileName);
            //CNCSegment lastMovingSegment = null;

            //ConversionState savedState = ConversionState.Instance;

            //AgitoConverter converter = new AgitoConverter(_toolHeads.ToList<IToolHeadConvertable>(), CNCParameters, MachineParameters);

            //int lastMotionSegmentId = Controller0.CNCA.InMotionId;
            //// count lines since we won't be able to estimate progress via segments
            //using (StreamReader reader = new StreamReader(File.Open(fileToProcess, FileMode.Open, FileAccess.Read, FileShare.Read)))
            //{
            //    int tempLine = 0;
            //    int segmentCounter = 6;
            //    string line;
            //    GnodeFactory gnodeFactory = new GnodeFactory();
            //    while ((line = reader.ReadLine()) != null)
            //    {
            //        tempLine += 1;
            //        if (tempLine >= _gcodeSegmentStreamer.SegmentToGcodeLine(lastMotionSegmentId) - 10)
            //        {
            //            Gnode.Gnode gnode = gnodeFactory.CreateGnode(line);
            //            if (gnode.Code != -1)
            //            {
            //                List<CNCSegment> list = converter.ParseGnodeToSegment(gnode);
            //                if (list != null)
            //                {
            //                    segmentCounter += list.Count;
            //                    if (segmentCounter >= lastMotionSegmentId)
            //                    {
            //                        lastMovingSegment = list.LastOrDefault(s => s.isMotion);
            //                        break;
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}

            //ConversionState.Instance = savedState;

            // Buffer Preparation (without clear)
            Controller0.CNCA.InvolvedAxes.ForEach(a => a.Enable());
            _toolHeads.ForEach(t => t._extruder.Enable());
            _toolHeads.ForEach(t => t._extruder.ResetJamCounter());
            Controller0.CNCA.Start();

            //if (lastMovingSegment != null)
            //{
            //    foreach (AgitoToolhead t in _toolHeads)
            //    {
            //        if ((lastMovingSegment.InvolvedAxes.Contains(t._x.PortId) ||
            //             lastMovingSegment.InvolvedAxes.Contains(t._y.PortId) ||
            //             lastMovingSegment.InvolvedAxes.Contains(t._extruder.PortId))
            //            &&
            //            (lastMovingSegment.Type == SegmentType.T1_LinearMotion ||
            //             lastMovingSegment.Type == SegmentType.T2_ArcMotion ||
            //             lastMovingSegment.Type == SegmentType.T3_HelixMotion ||
            //             lastMovingSegment.Type == SegmentType.T9_WriteToArray))
            //        {
            //            t._extruder.PopRegisters();
            //        }
            //        else
            //        {
            //            t._extruder.PopRegisters(false);
            //        }
            //    }
            //}

            foreach (AgitoToolhead t in _toolHeads)
            {
                t._extruder.PopRegisters(usePTP: false);
            }

            Thread.Sleep(200);

            UnPauseCNC();
        }

        public void StopCNC()
        {
            EnableDynamicJogLimits = true;
            Controller0.CNCA.StopCNC();
        }

        public void AbortCNC()
        {
            EnableDynamicJogLimits = true;
            Controller0.CNCA.Abort();
        }

        public void PauseCNC()
        {
            EnableDynamicJogLimits = true;
            Controller0.CNCA.Pause();
        }

        public void UnPauseCNC()
        {
            EnableDynamicJogLimits = false;
            Controller0.CNCA.Unpause();
        }

        public void DoStepCNC()
        {
            Controller0.CNCA.DoStep();
        }

        /// <summary>
        /// Fills buffer at maximum. Returns true if there are missing Gcodes to send.
        /// </summary>
        public bool FillBuffer(int initialLoadCount = 0)
        {
            if (_gcodeSegmentStreamer.SegmentAvailable())
            {
                try
                {
                    int counter = 0;
                    //TODO: Move Constants to AgitoParameters
                    List<CNCSegment> subSegments = new List<CNCSegment>();
                    int freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                    int nextMemory = _gcodeSegmentStreamer.PeekBuffer().Parameters.Count + +AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE;
                    int initialFreeMemory = initialLoadCount > 0 ? freeMemory : 0;

                    initialLoadCount = Math.Min(initialLoadCount, initialFreeMemory);

                    while (freeMemory > (initialFreeMemory - initialLoadCount + nextMemory) && _gcodeSegmentStreamer.SegmentAvailable())
                    {
                        if (IsAborted || IsPrintPaused)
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
                            Controller0.CNCA.PushMultipleSegments(subSegments, AgitoParameters.DisableBulkSegments);
                            subSegments.Clear();
                        }

                        if (_gcodeSegmentStreamer.SegmentAvailable())
                            nextMemory = _gcodeSegmentStreamer.PeekBuffer().Parameters.Count +
                                         AuxiliaryConstants.SEGMENT_OVERHEAD_SIZE; //Segment_ID + Type + Parameters + Segment_ID
                        freeMemory = Controller0.CNCA.FreeSpace - AuxiliaryConstants.CNC_BUFFER_THRESHOLD;
                        if (counter++ > 100)
                        {
                            counter = 0;
                            Logger.WriteLine(
                                $"Buffer Free Memory: {freeMemory}, Remaining GCode Lines:{_gcodeSegmentStreamer.TotalGcodeLines - _gcodeSegmentStreamer.LastProcessedGcodeLine}");
                        }
                        Thread.Sleep(5);
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteLine($"Error downloading segments: \n{ex.Message}");
                }
            }

            return _gcodeSegmentStreamer.SegmentAvailable();
        }

        public void PushPrintState()
        {
            //Clear queue so we're the only print state saved
            _axesPrintPositions.Clear();

            // Save toolhead position
            foreach (AgitoToolhead t in _toolHeads)
            {
                _axesPrintPositions.Enqueue(t.X.Position);
                _axesPrintPositions.Enqueue(t.Y.Position);
                _axesPrintPositions.Enqueue(GetHeaterSetPoint((int)t.ID));
                t._extruder.PushRegisters();
                Logger.WriteLine($"Saved {t.ID}: X{t.X.Position} Y{t.Y.Position} Z{Z1.Position} H{GetHeaterSetPoint((int)t.ID)}");
            }

            // Save bed position
            _axesPrintPositions.Enqueue(Z1.Position);
        }

        public void PopPrintState()
        {
            // Do XY motions first
            foreach (AgitoToolhead t in _toolHeads)
            {
                double xPos = _axesPrintPositions.Dequeue();
                double yPos = _axesPrintPositions.Dequeue();
                double hSet = _axesPrintPositions.Dequeue();

                // Heat up
                t._heater.Enable();
                t._heater.SetTemp(hSet);

                // Move
                t.X.MoveAbsolute(xPos, XYSpeed);
                t.Y.MoveAbsolute(yPos, XYSpeed);

                Logger.WriteLine($"Restored {t.ID}: X{xPos} Y{yPos} H{hSet}");
            }

            // Wait for everything
            foreach (AgitoToolhead t in _toolHeads)
            {
                SpinWait.SpinUntil(() => !t.IsInMotion, 60 * 1000);
                SpinWait.SpinUntil(() => IsHeaterAtTemp(5, (int)t.ID, ProductParameters.WaitForCooldownOnResume), 60 * 1000);
            }

            // Do Z motion last
            Z1.MoveAbsolute(_axesPrintPositions.Dequeue(), ZSpeed);
            SpinWait.SpinUntil(() => !Z1.IsInMotion, 60 * 1000);
        }

        public void ResetProgress()
        {
            _gcodeTotal = 0;
        }

        public void CloseGCodeStream()
        {
            _gcodeSegmentStreamer?.Close();
        }

        #endregion Public

        #region Protected



        #endregion Protected

        #region Private



        #endregion Private

        #endregion Methods

        #region Nested



        #endregion Nested
    }
}
