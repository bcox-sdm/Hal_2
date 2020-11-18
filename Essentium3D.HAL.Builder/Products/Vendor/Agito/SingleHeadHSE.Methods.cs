using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.GnodeToCNCSegments;
using Essentium3D.Agito.Segments;
using Essentium3D.Framework.ModelLibrary.Printer.Client;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.ModelLibrary.Printer.Client;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class SingleHeadHSE : IProduct
    {

        public void CloseSafetyRelay()
        {
            _currentToolhead.HozzleSafetyRelay.Set(true);
            Thread.Sleep(100);
            _currentToolhead.HozzleSafetyRelay.Set(false);
        }

        public void OpenSafetyRelay()
        {
            throw new NotImplementedException();
            /*
            _currentToolhead.HozzleSafetyRelay.Set(true);
            Thread.Sleep(100);
            _currentToolhead.HozzleSafetyRelay.Set(false);
            */
        }

        /// <summary>
        /// Sets the Feedrate Override for the CNC motion
        /// </summary>
        /// <param name="feedrateOverride"> In Percentage </param>
        public void SetFeedRateOverride(int feedrateOverride)
        {
            Controller0.CNCA.Percents = feedrateOverride;
        }

        public void AbortAll()
        {
            IsAborted = true;
            AbortABL();
            MainAxes.ForEach(a => a.Abort());
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(e => e.Abort());
            Extruders.ForEach(e => e.Disable());
            Heaters.ForEach(h => h.Disable());
            if(!IsSynchronized)
            {
                SyncAxes_Abort();
            }
                
        }

        public void StopAll()
        {
            MainAxes.ForEach(a => a.Stop());
            Extruders.ForEach(e => e.Stop());
        }

        /// <summary>
        /// Connect to control system
        /// </summary>
        public void Connect()
        {
            Controllers.ForEach(ctrl => ctrl.Connect());
        }

        /// <summary>
        /// Disconnect control system
        /// </summary>
        public void Disconnect()
        {
            foreach (Controller controller in Controllers.Where(controller => controller.IsConnected))
            {
                controller.StopAllStatTimer();

                controller.Disconnect();
            }
        }

        /// <summary>
        /// Routine that checks commutation and Errors
        /// </summary>
        public void CheckSystem()
        {
            foreach (var axis in from Controller cntrl in Controllers
                                 from Axis axis in cntrl.AxesList
                                 select axis)
            {
                if (!axis.IsCommutated)
                {
                    axis.StartCommutation();
                    Thread.Sleep(1000);
                }
                //TODO: Replace Exception with Event
                if (!axis.IsCommutated)
                    throw new Exception($"{axis.CNCName} is not commutated");

            }

            ResetAxes();
            foreach (var axis in from Controller cntrl in Controllers
                                 from Axis axis in cntrl.AxesList
                                 select axis)
            {
                //TODO: Replace Exception with Event
                if (!axis.NoFault)
                    throw new Exception($"{axis.CNCName} has a fault: {axis.ConFlt}");
            }
        }

        /// <summary>
        /// Reset all axes
        /// </summary>
        public void ResetAxes()
        {
            MainAxes.ForEach(a => a.Reset());
            Extruders.ForEach(a => a.Reset());
            Heaters.ForEach(a => a.Reset());
            SyncAxes_Reset();
        }

        #region Synchronize Axes Methods

        public void SyncAxes_Enable()
        {
            Controller2.SetRegister<ON_OFF>($"{Controller2_Registers.AXES_SYNCHRONIZE_Z}", ON_OFF.ON);
        }

        public void SyncAxes_Disable()

        {
            Controller2.SetRegister<ON_OFF>($"{Controller2_Registers.AXES_SYNCHRONIZE_Z}", ON_OFF.OFF);
            Logger.WriteLine($"Disabling Sync Axes...");
            Thread.Sleep(500);
        }

        /// <summary>
        ///
        /// </summary>
        public void SyncAxes_Home()
        {
            Controller2.SetRegister<ON_OFF>($"{Controller2_Registers.AXES_HOME_Z}", ON_OFF.ON);
        }

        /// <summary>
        /// Commands a reset to the Synchronized axes, after reset axis will be in sync mode.
        /// </summary>
        public void SyncAxes_Reset()
        {
            Controller2.SetRegister<ON_OFF>($"{Controller2_Registers.AXES_RESET_Z}", ON_OFF.ON);
            //TODO: Remove while loop
            //Logger.WriteLine($"Reseting Sync Axes...");
            int counter = 0;
            while (SynchronizedAxes.Any(a => !a.IsInMotion | a.MotionMode != MotionModeType.ECAM_Dir) | Controller2.GetRegister<bool>($"{Controller2_Registers.AXES_RESET_Z}"))
            {
                counter++;
                if (counter++ > 3)
                    throw new Exception("Reset Sync Axes  not successful");
                Thread.Sleep(300);
            }
        }

        /// <summary>
        /// Commands the offsets to the Synchronized Z Axis
        /// </summary>
        /// <param name="z2Offset"> In User Units (mm) </param>
        /// <param name="z3Offset"> In User Units (mm) </param>
        public void SyncAxes_SetOffsets(double z2Offset, double z3Offset)
        {
            //TODO: Replace for configuration files
            Controller2.SetRegister<int>(Controller2_Registers.OFFSET_REFERENCE_Z2, Z2.ConvertToCounts(z2Offset));
            Controller2.SetRegister<int>(Controller2_Registers.OFFSET_REFERENCE_Z3, Z3.ConvertToCounts(z3Offset));
            Logger.WriteLine($"Applying Sync Axes Offsets...");
            while (SynchronizedAxes.Any(a => !a.IsInMotion | a.MotionMode != MotionModeType.ECAM_Dir))
            {
                Thread.Sleep(500);
            }
        }

        public void SyncAxes_Abort()
        {
            if (Controller2.GetRegister<bool>(Controller2_Registers.AXES_HOME_Z))
                SynchronizedAxes.ForEach(a => a.Abort());
            Controller2.SetRegister<ON_OFF>($"{Controller2_Registers.AXES_ABORT_Z}", ON_OFF.ON);
        }

        #endregion Synchronize Axes Methods

        private Stopwatch trendStopWatch = new Stopwatch();
        public dynamic GetStatus()
        {
            // start stopwatch on first poll
            if (!trendStopWatch.IsRunning)
                trendStopWatch.Start();

            long ts = trendStopWatch.ElapsedTicks;
            PrinterImage im = new PrinterImage()
            {
                lightOnOff = false,
                AbIndex = 0,
                AblTouchSensor = ToolHeads[ActiveToolHead].TouchSensor.Get(),
                ActiveAblDone = true, // TODO: need to pull out abl completion via z offsets or flag
                ActiveTouchDone = true, // TODO: so we don't have to wait, needs to be implemented as it's own method or state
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
                CoolDownTime = 6, // S model cooldown
                DecayHeight = 0,
                DemandPathVelocity = 0,
                DoorPolarity = false,
                ElapsedPrintingTime = 0,
                Enable = false, // should likely get filled by state machine
                EnableTopo = false,
                Error = new ErrorInformation(), // no errors
                FanDuty = ToolHeads[ActiveToolHead].PartFan.DutyCycle,
                FirstLayerOffset = 0,
                Hozzle = ToolHeads[ActiveToolHead].Heater.StatusParams.MotorOn == ON_OFF.ON,
                HozzleCTE = 0,
                HozzleTargetTemperature = (double)GetHeaterSetPoint(ActiveToolHead),
                HozzleTemperature = (double)GetHeaterTemp(ActiveToolHead),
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
                MidasVersion = "Agito",
                Model = ModelLibrary.Printer.Enums.ModelsEnum.HT,
                OffSet = ToolHeads[ActiveToolHead].TriggerDistance,
                Override = FeedrateOverride,
                PartFan = ToolHeads[ActiveToolHead].PartFan.Enable,
                Pause = IsPrintPaused,
                PositionE = ToolHeads[ActiveToolHead].Extruder.PositionParams.Pos,
                PositionLimits = new List<LimitValues>( new LimitValues[] {
                    new LimitValues {
                        Axe = Framework.ModelLibrary.Printer.Enums.AxesEnum.X,
                        MaxMeasuredValue = ToolHeads[ActiveToolHead].X.InitialConfiguration.MaxPositionLimit,
                        MinMeasuredValue = ToolHeads[ActiveToolHead].X.InitialConfiguration.MinPositionLimit,
                        MaxTargetValue = ToolHeads[ActiveToolHead].X.InitialConfiguration.MaxPositionLimit,
                        MinTargetValue = ToolHeads[ActiveToolHead].X.InitialConfiguration.MinPositionLimit
                    },
                    new LimitValues {
                        Axe = Framework.ModelLibrary.Printer.Enums.AxesEnum.Y,
                        MaxMeasuredValue = ToolHeads[ActiveToolHead].Y.InitialConfiguration.MaxPositionLimit,
                        MinMeasuredValue = ToolHeads[ActiveToolHead].Y.InitialConfiguration.MinPositionLimit,
                        MaxTargetValue = ToolHeads[ActiveToolHead].Y.InitialConfiguration.MaxPositionLimit,
                        MinTargetValue = ToolHeads[ActiveToolHead].Y.InitialConfiguration.MinPositionLimit
                    },
                    new LimitValues {
                        Axe = Framework.ModelLibrary.Printer.Enums.AxesEnum.Z,
                        MaxMeasuredValue = ToolHeads[ActiveToolHead].Z.InitialConfiguration.MaxPositionLimit,
                        MinMeasuredValue = ToolHeads[ActiveToolHead].Z.InitialConfiguration.MinPositionLimit,
                        MaxTargetValue = ToolHeads[ActiveToolHead].Z.InitialConfiguration.MaxPositionLimit,
                        MinTargetValue = ToolHeads[ActiveToolHead].Z.InitialConfiguration.MinPositionLimit
                    }
                } ),
                PositionX = ToolHeads[ActiveToolHead].X.PositionParams.Pos,
                PositionY = ToolHeads[ActiveToolHead].Y.PositionParams.Pos,
                PositionZ1 = Z1.PositionParams.Pos,
                PrinterParameters = new ParametersConfiguration() // possibly fill this in from IProcess
                {
                    ExtrucionCompensation = 1,
                    LayerCorrectionAmount = 0,
                    ParkPositionE = ToolHeads[ActiveToolHead].ParkEDistance,
                    ParkPositionX = ToolHeads[ActiveToolHead].ParkXPosition,
                    ParkPositionY = ToolHeads[ActiveToolHead].ParkYPosition,
                    ParkPositionZ = ToolHeads[ActiveToolHead].ParkZDistance,
                    StandByTempetureBed = 60,
                    StandByTempetureH1 = UserParameters.StanbyTemp_H0,
                    StandByTempetureIR1 = 20,
                    StandByTempetureIR2 = 20,
                    UtilityPositionX = ToolHeads[ActiveToolHead].ParkXPosition,
                    UtilityPositionY = ToolHeads[ActiveToolHead].ParkYPosition,
                    UtilityPositionZ = 50
                },
                PrintFile = "",
                ProbeDistance = 0,
                Progress = 0,
                SafetyDoor = false, // ?
                SpeedMode = false, // ?
                Status = 0,
                SubStatus = 0, // also needs to be set in process, may not be applicable
                TrendCurrentExtruder = new TrendValue<double> { TimeStamp = ts, Value = ToolHeads[ActiveToolHead].Extruder.CurrentParams.MotorCurr / 1000 },
                TrendCurrentHozzle = new TrendValue<double> { TimeStamp = ts, Value = Heaters[ActiveToolHead].CurrentParams.MotorCurr / 1000 },
                TrendHozzleSetTemperature = new TrendValue<double> { TimeStamp = ts, Value = (double)GetHeaterSetPoint(ActiveToolHead) },
                TrendHozzleTemperature = new TrendValue<double> { TimeStamp = ts, Value = GetHeaterTemp(ActiveToolHead) },
                TrendPositionZ = new TrendValue<double> { TimeStamp = ts, Value = Z1.PositionParams.Pos },
                TrendVelocity = new TrendValue<double> { TimeStamp = ts, Value = Feedrate },
                TrendVelocityE = new TrendValue<double> { TimeStamp = ts, Value = ToolHeads[ActiveToolHead].Extruder.VelocityParams.VelAverage },
                TrendVelocityX = new TrendValue<double> { TimeStamp = ts, Value = ToolHeads[ActiveToolHead].X.VelocityParams.VelAverage },
                TrendVelocityY = new TrendValue<double> { TimeStamp = ts, Value = ToolHeads[ActiveToolHead].Y.VelocityParams.VelAverage },
                VacuumError = false,
                VacuumOnOff = false,
                Warnings = false,
                ZHomeLearnedDone = true // Not sure if agito needs this anymore with the new bed level
            };

            return im;
        }

        public void Halt()
        {
            MainAxes.ForEach(a => a.Stop());
        }

        public void HomeAll()
        {
            SyncAxes_Disable();
            SyncAxes_Home();
            Z1.Home();
            Thread.Sleep(ProductParameters.HomeWaitZ); 
            foreach(MainAxis axis in MainAxes)
            {
                if (axis == Z1)
                    continue;
                axis.Home();
            }
        }

        /// <summary>
        /// Set Current Positions with preloaded home values
        /// !!Pending to Load Home Positions from config file
        /// </summary>
        public void SetHomePositions()
        {
            //Set Limits,
            foreach (ToolHead th in ToolHeads)
            {
                th.X.SetPositionLimits(th.X.InitialConfiguration.MinPositionLimit, th.X.InitialConfiguration.MaxPositionLimit);
                th.Y.SetPositionLimits(th.Y.InitialConfiguration.MinPositionLimit, th.Y.InitialConfiguration.MaxPositionLimit);
                th.X.SetPosition(th.X.InitialConfiguration.HomePosition);
                th.Y.SetPosition(th.Y.InitialConfiguration.HomePosition);
                
            }

            //Set Home Positions

            SyncAxes_Disable();
            Z1.SetPosition(MachineParameters.ZHomePosition);
            Z2.SetPosition(MachineParameters.ZHomePosition);
            Z3.SetPosition(MachineParameters.ZHomePosition);
            Z1.SetPositionLimits(MachineParameters.ZMinLimit, MachineParameters.ZMaxLimit);
            Z2.SetPositionLimits(Z2.InitialConfiguration.MinPositionLimit, Z2.InitialConfiguration.MaxPositionLimit);
            Z3.SetPositionLimits(Z3.InitialConfiguration.MinPositionLimit, Z3.InitialConfiguration.MaxPositionLimit);
            //Z2.SetPositionLimits(MachineParameters.ZMinLimit + MachineParameters.PhaseZ2, MachineParameters.ZMaxLimit + MachineParameters.PhaseZ2);
            //Z3.SetPositionLimits(MachineParameters.ZMinLimit + MachineParameters.PhaseZ3, MachineParameters.ZMaxLimit + MachineParameters.PhaseZ3);
            //  TODO: Change to configuration file
            SyncAxes_Reset();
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

        public void MoveToPoint(double x, double y, double z, bool safeZFirst = false)
        {
            ToolHeads[ActiveToolHead].Z.MoveAbsolute(z, ZSpeed);
            while (safeZFirst & ToolHeads[ActiveToolHead].Z.IsInMotion)
            {
                //TODO: Remove while loop
                Thread.Sleep(500);
            }
            if (ToolHeads[ActiveToolHead].Z.ConFlt != ConFlt.NO_FAULT)
                return;
            ToolHeads[ActiveToolHead].X.MoveAbsolute(x, XYSpeed);
            ToolHeads[ActiveToolHead].Y.MoveAbsolute(y, XYSpeed);
        }

        public void MoveRelative(MoveRelativeCommand distances)
        {
            ToolHeads[ActiveToolHead].X.MoveRelative(distances.X < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.X, distances.XYSpeed == 0 ? this.XYSpeed : distances.XYSpeed);
            ToolHeads[ActiveToolHead].Y.MoveRelative(distances.Y < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Y, distances.XYSpeed == 0 ? this.XYSpeed : distances.XYSpeed);
            ToolHeads[ActiveToolHead].Z.MoveRelative(distances.Z < 0 ? Directions.NEGATIVE : Directions.POSITIVE, distances.Z, distances.ZSpeed == 0 ? this.ZSpeed : distances.ZSpeed);
        }

        public void Jog(HSE_AxisID id, JogType jogType, Directions direction)
        {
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
                throw new Exception($"{axisId} is not declared in product");
            return axis;
        }

        public void DisableAll()
        {
            MainAxes.ForEach(a => a.Disable());
            Extruders.ForEach(a => a.Disable());
            Heaters.ForEach(a => a.Disable());
            SyncAxes_Disable();
        }

        public void Park()
        {
            double E = ToolHeads[ActiveToolHead].ParkEDistance;
            double X = ToolHeads[ActiveToolHead].ParkXPosition;
            double Y = ToolHeads[ActiveToolHead].ParkYPosition;
            double Z = ToolHeads[ActiveToolHead].ParkZDistance;

            MoveToPoint(X, Y, Z, true);
        }

        public bool PermitABL()
        {
            throw new NotImplementedException();
        }

        public bool PermitPark()
        {
            return true;
            throw new NotImplementedException();
        }

        public bool PermitRunning()
        {
            return true;
            throw new NotImplementedException();
        }

        public void RecoverMachine()
        {
            MainAxes.ForEach(a => a.Reset());
            MainAxes.ForEach(a => a.MotionMode = MotionModeType.PTP);
            SyncAxes_Reset();
            Heaters.ForEach(h => h.Reset());
            Heaters.ForEach(h => h.Disable());
            IsAborted = false;
        }

        public void PrepareMachine()
        {
            MainAxes.ForEach(a => a.Disable());
            MainAxes.ForEach(a => a.DownloadParameters(a.InitialConfiguration));
            SyncAxes_Abort();
            //TODO: replace exception with return and event message
            int counter = 0;
            while (IsSynchronized)
            {
                Thread.Sleep(100);
                if (counter++ > 3)
                    throw new Exception("Not possible to Abort Sync Axes");
            }
            ToolHeads.ForEach(th => th.ConfigureRTD());
            SynchronizedAxes.ForEach(a => a.DownloadParameters(a.InitialConfiguration));
            SyncAxes_Disable();
            //Z1.SetPosition(0);
            //Z2.SetPosition(0);
            //Z3.SetPosition(0);
            Z1.SetPositionLimits(MachineParameters.ZMinLimit, MachineParameters.ZMaxLimit);
            Z2.SetPositionLimits(Z2.InitialConfiguration.MinPositionLimit, Z2.InitialConfiguration.MaxPositionLimit);
            Z3.SetPositionLimits(Z3.InitialConfiguration.MinPositionLimit, Z3.InitialConfiguration.MaxPositionLimit);

            // Close all relays
            ToolHeads.ForEach(t =>
            {
                t.HozzleSafetyRelay.Set(true);
                Thread.Sleep(100);
                t.HozzleSafetyRelay.Set(false);
            });

            RecoverMachine();
        }

        public void SetHeaterTemp(double temp)
        {
            Heater heater = ToolHeads[ActiveToolHead].Heater;
            Controller0.SetRegister<int>(heater.Reg_TemperatureReference.ToString(), (int)(temp * AuxiliaryConstants.C_TO_milliC_MULTIPLIER));
        }

        public double GetHeaterTemp(int toolHead)
        {
            if (ToolHeads.Count > toolHead)
            {
                Heater heater = ToolHeads[toolHead].Heater;
                return Controller0.GetRegister<int>(heater.Reg_Temperature.ToString()) * AuxiliaryConstants.milliC_TO_C_MULTIPLIER;
            }
            return 0.0;
        }

        public bool IsHeaterAtTemp(double percentThreshold = 5, int toolhead = -1)
        {
            double temp;
            double setpoint;
            // default to active toolhead
            if (toolhead == -1)
            {
                temp = GetHeaterTemp(ActiveToolHead);
                setpoint = GetHeaterSetPoint(ActiveToolHead);
            }
            else
            {
                temp = GetHeaterTemp(toolhead);
                setpoint = GetHeaterSetPoint(toolhead);
            }
            return Math.Abs((setpoint - temp) / setpoint) < percentThreshold / 100.0;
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
            return ToolHeads[toolId].GetAxisByKey(axis[0]);
        }

        public string ReportHomeError()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Summary:");
            foreach (var axis in from Axis axis in MainAxes.Concat(SynchronizedAxes).ToList()
                                 where axis.HomingStat != HomingStatType.HomeSuccesful
                                 select axis)
            {
                sb.AppendLine($"{axis.CNCName} home status: {axis.HomingStat}");
            }
            return sb.ToString();
        }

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

        /// <summary>
        /// Starts Timer that refresh machine data
        /// </summary>
        /// <param name="refreshRate"> In milliseconds </param>
        public void StartRefreshData(int refreshRate= 0)
        {
            if (refreshRate == 0)
            {
                Controller0.AllStatRefreshPeriod = Controller0.DefaultConfiguration.AllStatRefreshPeriod;
                Controller2.AllStatRefreshPeriod = Controller2.DefaultConfiguration.AllStatRefreshPeriod;
            }
            else
            {
                Controller0.AllStatRefreshPeriod = refreshRate;
                Controller2.AllStatRefreshPeriod = refreshRate;
            }
            Controller0.StartAllStatTimer();
            Controller2.StartAllStatTimer();
        }

        /// <summary>
        /// Stop Timer that refresh machine data
        /// </summary>
        public void StopRefreshData()
        {
            Controller0.StopAllStatTimer();
            Controller2.StopAllStatTimer();
        }

        /// <summary>
        /// Returns true if there is an Axes in Error State
        /// </summary>
        /// <returns></returns>
        public bool CheckAxesErrors() => Controller0.AxesError | Controller2.AxesError;

        public string ReportPrintProgress()
        {
            return $"{Controller0.CNCA.Parameters.InMotionId}/{Controller0.CNCA.Parameters.LastUsedId}/{SegmentTotal}";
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
                sb.Append($"prevCNCVel: {Controller0.GetRegister<int>(Controller0_Registers.PREVIOUS_CNC_VELOCITY_E0)}");
            else
                sb.Append($"prevCNCVel: {Controller0.GetRegister<int>(Controller0_Registers.PREVIOUS_CNC_VELOCITY_E1)}");
            return sb.ToString();
        }

        public void DisableHeater()
        {
            ToolHeads[ActiveToolHead].Heater.Disable();
        }

        public void EnableHeater()
        {
            ToolHeads[ActiveToolHead].Heater.Enable();
        }


        public void ResetLatchedErrors()
        {
            foreach(Controller cntrl in Controllers)
            {
                cntrl.ResetLatchedErrors();
            }
        }

        public double GetHeaterSetPoint(int toolHead)
        {
            if (ToolHeads.Count > toolHead)
            {
                Heater heater = ToolHeads[toolHead].Heater;
                return Controller0.GetRegister<int>(heater.Reg_TemperatureReference.ToString()) * AuxiliaryConstants.milliC_TO_C_MULTIPLIER;
            }
            return 0.0;
        }


        public void ResetControllerPrograms()
        {
            foreach(Controller cntr in Controllers)
            {
                cntr.UPManager.HaltAll();
                cntr.UPManager.ResetAll();
                cntr.UPManager.RunMainTask();
            }
        }


        public void StartDataBack()
        {
            ConfigureLogger(Controller0);
            Controller0.DataLogger.LogFileName = $"{Path.GetFileNameWithoutExtension(FileName)}_{DateTime.Now.ToString("yyyy-dd-M--HH-mm")}.txt";
            Controller0.DataLogger.LogFilePath = LogDataFilePath;
            Controller0.DataLogger.StartUploadTimer();
            Controller0.DataLogger.Enable();

        }

        public void StopDataBack()
        {
            Controller0.DataLogger.StopUploadTimer();
        }

        public void OpenDataBack()
        {
            Process.Start(ProductParameters.DefaultTextEditor, $"{Controller0.DataLogger.LogFilePath}{Controller0.DataLogger.LogFileName}");
        }


        private static void ConfigureLogger(Controller controller)
        {
            controller.DataLogger.Gap = controller.DefaultConfiguration.DataLoggerGap;
            controller.DataLogger.LogMode = controller.DefaultConfiguration.DataLoggerMode;
            controller.DataLogger.UploadRefreshPeriod = controller.DefaultConfiguration.UploadRefreshPeriod;
            controller.DataLogger.ConfigureLoggerDefault(controller.AxesList);
        }
    }
}
