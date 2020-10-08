using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.GnodeToCNCSegments;
using Essentium3D.Agito.Segments;
using Essentium3D.Algorithms.BedLeveling;
using Essentium3D.Framework.ModelLibrary.Printer.Client;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.ModelLibrary.Printer.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class SingleHeadHSE : IProduct
    {
        private ManualResetEvent mre = new ManualResetEvent(true);
        /// <summary>
        /// Enable/Disable CNC step mode
        /// </summary>
        /// <param name="stepMode"> Enable = True, Disable = False</param>
        public void SetCNCStepMode(ON_OFF stepMode)
        {
            Controller0.CNCA.StepMode = stepMode;
        }

        /// <summary>
        /// Sets the Feedrate Override for the CNC motion
        /// </summary>
        /// <param name="feedrateOverride"> In Percentage </param>
        public void SetFeedRateOverride(int feedrateOverride)
        {
            Controller0.CNCA.Percents = feedrateOverride;
        }

        /// <summary>
        /// Start CNC motion, requires that the Controller buffer is preloaded with segments.
        /// </summary>
        public void StartSyncCNC(AgitoConverter converter)
        {
            try
            {
                //DataBlocks  Dataflow Configuration
                var blockOptions = new DataflowBlockOptions();
                blockOptions.BoundedCapacity = InitialCncConfiguration.ComputerBufferSize;
                blockOptions.EnsureOrdered = true;
                var _buffer = new BufferBlock<IEnumerable<CNCSegment>>(blockOptions);

                _start = false;
                Controller0.CNCA.Clear();

                string FileToProcess = string.Empty;
                FileToProcess = FileDirectory.ToString() + FileName.ToString();

                Task readFileTask = converter.ConvertFileAsync(_buffer, FileToProcess);
                Task sendSegments = QueueSegments(_buffer);

                if (readFileTask.IsFaulted)
                    throw readFileTask.Exception;

                if (sendSegments.IsFaulted)
                    throw sendSegments.Exception;

                Task.WaitAll(sendSegments, readFileTask);
            }
            catch (Exception ex)
            {
                throw ex;
            }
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
            if (!IsSynchronized)
                SynchronizedAxes.ForEach(a => a.Abort());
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
                if (!axis.IsCommutated)
                    throw new Exception($"{axis.CNCName} is not commutated");

            }

            ResetAxes();
            foreach (var axis in from Controller cntrl in Controllers
                                 from Axis axis in cntrl.AxesList
                                 select axis)
            {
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
            while (SynchronizedAxes.Any(a => a.IsInMotion | a.MotionMode != MotionModeType.PTP))
            {
                Thread.Sleep(500);
            }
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
                if (counter > 3)
                    throw new Exception("Axes Sync not successful");

                Thread.Sleep(500);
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

        #endregion Synchronize Axes Methods


        /// <summary>
        /// Triggers the Auto Bed Level routine
        /// </summary>
        public async virtual void StartABL()
        {
            mre.Set();
            X0.Enable();
            Y0.Enable();
            Z1.Enable();
            E0.Disable();
            Controller2.SetRegister(Controller2_Registers.TEMPERATURE_REFERENCE_H0, 220000);

            //TODO: Replace to read from file
            Vector3 point1 = new Vector3(90, 30, 25);
            Vector3 point2 = new Vector3(370, 480, 25);
            Vector3 point3 = new Vector3(650, 30, 25);

            List<Vector3> points = new List<Vector3> { point1, point2, point3 };

            double[] error = new double[] { 1000, 1000, 1000 };
            double error_limit = 0.5;

            await Task.Run(() =>
            {
                while (mre.WaitOne(1) && (error[0] > error_limit | error[1] > error_limit | error[2] > error_limit))
                {
                    if (mre.WaitOne(1) == false)
                        break;

                    List<Vector3> results = new List<Vector3>();

                    foreach (Vector3 point in points)
                    {
                        if (mre.WaitOne(1) == false)
                            break;
                        Logger.WriteLine($"Moving to Z:{point.Z}");
                        Z1.MoveAbsolute(position: point.Z, speed: 10);
                        while (Z1.IsInMotion)
                        {
                            if (mre.WaitOne(1) == false)
                                break;
                            Thread.Sleep(500);
                        }
                        if (mre.WaitOne(1) == false)
                            break;

                        Logger.WriteLine($"Moving to X:{point.X}, Y{point.Y}");
                        X0.MoveAbsolute(position: point.X, speed: 100);
                        Y0.MoveAbsolute(position: point.Y, speed: 100);
                        while (X0.IsInMotion || Y0.IsInMotion)
                        {
                            if (mre.WaitOne(1) == false)
                                break;
                            Thread.Sleep(500);
                        }
                        if (mre.WaitOne(1) == false)
                            break;

                        Logger.WriteLine($"Starting Touch Routine");
                        Z1.Enable();
                        bool lastStartTouch = Controller0.GetRegister<bool>(Controller0_Registers.LAST_START_TOUCH_ROUTINE);
                        Controller0.SetRegister<int>(Controller0_Registers.FAST_SPEED, Z1.ConvertToCounts(5));
                        Controller0.SetRegister<bool>(Controller0_Registers.START_TOUCH_ROUTINE, !lastStartTouch);
                        Thread.Sleep(100); //Wait for subroutine to process
                        
                        bool activeTouchRoutine = Controller0.GetRegister<bool>(Controller0_Registers.TOUCH_ROUTINE_ACTIVE);
                        Logger.WriteLine("########### Active Touch Routine: " + activeTouchRoutine.ToString());
                        while (activeTouchRoutine)
                        {
                            if (mre.WaitOne(1) == false)
                                break;
                            bool sensor = X0.GetDigitalInput(8);
                            Logger.WriteLine($"Sensor Value: {sensor}");
                            Thread.Sleep(500);
                            activeTouchRoutine = Controller0.GetRegister<bool>(Controller0_Registers.TOUCH_ROUTINE_ACTIVE);
                        }
                        if (mre.WaitOne(1) == false)
                            break;

                        double sample = Z1.ConvertToUserUnits(Controller0.GetRegister<int>(Controller0_Registers.SAMPLE)) + ToolHeads[0].TriggerDistance;
                        results.Add(new Vector3(point.X, point.Y, (float)sample));
                    }

                    Z1.MoveAbsolute(25, 5);

                    while (Z1.IsInMotion)
                    {
                        if (mre.WaitOne(1) == false)
                            break;
                        Thread.Sleep(500);
                    }
                    if (mre.WaitOne(1) == false)
                        break;
                    Logger.WriteLine("RESULTS = ");
                    int i = 0;
                    foreach (Vector3 result in results)
                    {
                        if (mre.WaitOne(1) == false)
                            break;
                        Logger.WriteLine($"{result.Z}");
                        error[i++] = Math.Abs(result.Z);
                    }
                    if (mre.WaitOne(1) == false)
                        break;

                    BedLeveler bedLeveler = new BedLeveler();
                    double[] z_offsets = bedLeveler.ThreePointBedLevel(results[0], results[1], results[2]);
                    Logger.WriteLine("Offsets = ");
                    foreach (double offset in z_offsets)
                    {
                        if (mre.WaitOne(1) == false)
                            break;
                        Logger.WriteLine($"{offset}");
                    }
                    if (mre.WaitOne(1) == false)
                        break;
                    Logger.WriteLine($"VALUES BEFORE COMPENSATION");
                    Logger.WriteLine($"Z1 Position: {Z1.Position }");
                    double currentZ2offset = Z2.ConvertToUserUnits(Controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z2));
                    double currentZ3offset = Z3.ConvertToUserUnits(Controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z3));
                    Logger.WriteLine($"Z2 Offset: {currentZ2offset}");
                    Logger.WriteLine($"Z3 Offset: {currentZ3offset}");

                    Z1.SetPosition(Z1.Position + z_offsets[0]);
                    double newZ2offset = currentZ2offset + z_offsets[1];
                    double newZ3offset = currentZ3offset + z_offsets[2];
                    Controller2.SetRegister<int>(Controller2_Registers.OFFSET_REFERENCE_Z2, Z2.ConvertToCounts(newZ2offset));
                    Controller2.SetRegister<int>(Controller2_Registers.OFFSET_REFERENCE_Z3, Z3.ConvertToCounts(newZ3offset));

                    Thread.Sleep(1000);

                    Logger.WriteLine($"VALUES AFTER COMPENSATION");
                    currentZ2offset = Z2.ConvertToUserUnits(Controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z2));
                    currentZ3offset = Z3.ConvertToUserUnits(Controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z3));

                    Logger.WriteLine($"Z1 Position: {Z1.Position }");
                    Logger.WriteLine($"Z2 Offset: {currentZ2offset}");
                    Logger.WriteLine($"Z3 Offset: {currentZ3offset}");

                    Logger.WriteLine($"Z Home Should be: {ToolHeads[0].Z.InitialConfiguration.HomePosition + z_offsets[0]}");
                }
            });
        }


        public void AbortABL()
        {
            mre.Reset();
        }

        public dynamic CurrentValues()
        {
            throw new NotImplementedException();
        }


        public dynamic GetStatus()
        {
            UInt32 ts = (UInt32)((DateTimeOffset)DateTime.Now).ToUnixTimeMilliseconds();
            PrinterImage im = new PrinterImage()
            {
                lightOnOff = false,
                AbIndex = 0,
                AblTouchSensor = false,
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
                JogDistanceE = 10, // TODO: load from config
                JogDistanceXY = 10, // TODO: load from config
                JogDistanceZ = 10, // TODO: load from config
                JogMaxVelocityE = 100, // TODO: load from config
                JogMaxVelocityXY = 100, // TODO: load from config
                JogMaxVelocityZ = 100, // TODO: load from config
                JogVelocityE = 10, // TODO: load from config
                JogVelocityXY = 10, // TODO: load from config
                JogVelocityZ = 10, // TODO: load from config
                MidasVersion = "Agito",
                Model = 0,
                OffSet = 0,
                Override = 0,
                PartFan = ToolHeads[ActiveToolHead].PartFan.Enable,
                Pause = false,
                PositionE = ToolHeads[ActiveToolHead].Extruder.Position,
                PositionLimits = new List<LimitValues>( new LimitValues[] { // TODO: Read some sort of config
                    new LimitValues {
                        Axe = Framework.ModelLibrary.Printer.Enums.AxesEnum.X,
                        MaxMeasuredValue = 735,
                        MinMeasuredValue = -2,
                        MaxTargetValue = 730,
                        MinTargetValue = -1
                    },
                    new LimitValues {
                        Axe = Framework.ModelLibrary.Printer.Enums.AxesEnum.Y,
                        MaxMeasuredValue = 505,
                        MinMeasuredValue = -2,
                        MaxTargetValue = 500,
                        MinTargetValue = -1
                    },
                    new LimitValues {
                        Axe = Framework.ModelLibrary.Printer.Enums.AxesEnum.Z,
                        MaxMeasuredValue = 605,
                        MinMeasuredValue = -2,
                        MaxTargetValue = 600,
                        MinTargetValue = -1
                    }
                } ),
                PositionX = ToolHeads[ActiveToolHead].X.Position,
                PositionY = ToolHeads[ActiveToolHead].Y.Position,
                PositionZ1 = Z1.Position,
                PrinterParameters = new ParametersConfiguration() // possibly fill this in from IProcess
                {
                    ExtrucionCompensation = 1,
                    LayerCorrectionAmount = 0,
                    ParkPositionE = 0,
                    ParkPositionX = 0,
                    ParkPositionY = 0,
                    ParkPositionZ = 25,
                    StandByTempetureBed = 60,
                    StandByTempetureH1 = 220,
                    StandByTempetureIR1 = 20,
                    StandByTempetureIR2 = 20,
                    UtilityPositionX = 0,
                    UtilityPositionY = 0,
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
                TrendPositionZ = new TrendValue<double> { TimeStamp = ts, Value = Z1.Position },
                TrendVelocity = new TrendValue<double> { TimeStamp = ts, Value = ToolHeads[ActiveToolHead].Y.Velocity },
                TrendVelocityE = new TrendValue<double> { TimeStamp = ts, Value = ToolHeads[ActiveToolHead].Extruder.Velocity },
                TrendVelocityX = new TrendValue<double> { TimeStamp = ts, Value = ToolHeads[ActiveToolHead].X.Velocity },
                TrendVelocityY = new TrendValue<double> { TimeStamp = ts, Value = ToolHeads[ActiveToolHead].Y.Velocity },
                VacuumError = false,
                VacuumOnOff = false,
                Warnings = false, // BAD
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
            MainAxes.ForEach(a => a.Home());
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
                th.Z.SetPosition(th.Z.InitialConfiguration.HomePosition);
            }

            //Set Home Positions

            SyncAxes_Disable();
            SynchronizedAxes.ForEach(a => a.SetPositionLimits(a.InitialConfiguration.MinPositionLimit, a.InitialConfiguration.MaxPositionLimit));
            SynchronizedAxes.ForEach(a => a.SetPosition(a.InitialConfiguration.HomePosition));
            //  TODO: Change to configuration file
            SyncAxes_Reset();
            SyncAxes_SetOffsets(0, 0);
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
                Thread.Sleep(500);
            }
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
            throw new NotImplementedException();
        }

        public bool PermitABL()
        {
            throw new NotImplementedException();
        }

        public bool PermitPark()
        {
            throw new NotImplementedException();
        }

        public bool PermitRunning()
        {
            return true;
            throw new NotImplementedException();
        }

        public void RecoverMachine()
        {
            MainAxes.ForEach(a => a.Enable());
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
            RecoverMachine();
        }

        public void SetHeaterTemp(double temp)
        {
            Heater heater = ToolHeads[ActiveToolHead].Heater;
            Controller0.SetRegister<int>(heater.TemperatureReference.ToString(), (int)(temp * AuxiliaryConstants.C_TO_milliC_MULTIPLIER));
        }

        public double GetHeaterTemp(int toolHead)
        {
            if (ToolHeads.Count > toolHead)
            {
                Heater heater = ToolHeads[toolHead].Heater;
                return Controller0.GetRegister<int>(heater.Temperature.ToString()) * AuxiliaryConstants.milliC_TO_C_MULTIPLIER;
            }
            return 0.0;
        }

        public void StopAxis(HSE_AxisID axisId)
        {
            foreach (var axis in from MainAxis axis in MainAxes
                                 where axis.ID == axisId
                                 select axis)
            {
                axis.Stop();
            }
            foreach (var axis in from Extruder axis in Extruders
                                 where axis.ID == axisId
                                 select axis)
            {
                axis.Stop();
            }
        }

        public void SetStandbyTemp(double temp)
        {
            throw new NotImplementedException();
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
        public void StartRefreshData(int refreshRate)
        {
            Controller0.AllStatRefreshPeriod = refreshRate;
            Controller2.AllStatRefreshPeriod = refreshRate;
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
            return $"{Controller0.CNCA.InMotionId}/{Controller0.CNCA.LastUsedId}";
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

        public double StartTouchRoutine(ManualResetEvent mre)
        {
            Logger.WriteLine($"Starting Touch Routine");
            Z1.Enable();
            bool lastStartTouch = Controller0.GetRegister<bool>(Controller0_Registers.LAST_START_TOUCH_ROUTINE);
            Controller0.SetRegister<int>(Controller0_Registers.FAST_SPEED, Z1.ConvertToCounts(5));
            Controller0.SetRegister<bool>(Controller0_Registers.START_TOUCH_ROUTINE, !lastStartTouch);
            Thread.Sleep(100); //Wait for subroutine to process

            bool activeTouchRoutine = Controller0.GetRegister<bool>(Controller0_Registers.TOUCH_ROUTINE_ACTIVE);

            while (activeTouchRoutine)
            {
                if (mre.WaitOne(1) == false)
                    break;
                bool sensor = X0.GetDigitalInput(8);
                Logger.WriteLine($"Sensor Value: {sensor}");
                Thread.Sleep(500);
                activeTouchRoutine = Controller0.GetRegister<bool>(Controller0_Registers.TOUCH_ROUTINE_ACTIVE);
            }

            double sample = Z1.ConvertToUserUnits(Controller0.GetRegister<int>(Controller0_Registers.SAMPLE));
            Logger.WriteLine($"Sample: {sample}");
            return sample;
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
                return Controller0.GetRegister<int>(heater.TemperatureReference.ToString()) * AuxiliaryConstants.milliC_TO_C_MULTIPLIER;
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
    }
}