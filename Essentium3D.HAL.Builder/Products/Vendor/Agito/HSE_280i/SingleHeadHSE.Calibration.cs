using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Algorithms.BedLeveling;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.ModelLibrary;
using Essentium3D.ModelLibrary.Printer.Client;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class SingleHeadHSE : IProduct
    {
        #region Private Members
        private double _totalProbeSamples = 1;
        private double _currentProbeSample = 0;
        private double _totalCalibrationStages = 1;
        private double _currentCalibrationStage = 0;
        private double _totalHeadsCalibrating = 1;
        private double _currentHeadCalibrating = 0;
        private string resultsDir = "";

        protected ManualResetEvent _mreCalibration = new ManualResetEvent(true);
        #endregion Private Members

        #region Public Members

        public int ABLIndex;

        public double ABLLastSample;

        public FileWatcherList<GoToPoint> ABLPoints = new FileWatcherList<GoToPoint>();

        public FileWatcherList<Iteration> ABLIterations = new FileWatcherList<Iteration>();

        public FileWatcherList<GoToPoint> BedMappingPoints = new FileWatcherList<GoToPoint>();

        public FileWatcherList<Point3D> BedMappingResults = new FileWatcherList<Point3D>();

        /// <summary>
        /// Returns the current progress of
        /// </summary>
        public double CalibrationProgress => ((_currentCalibrationStage + (_currentProbeSample / _totalProbeSamples)) / _totalCalibrationStages + _currentHeadCalibrating) / _totalHeadsCalibrating;

        #endregion


        #region Events
        public event EventHandler<double> RaiseCalibrationProgressUpdate;

        #endregion Events


        public void AbortCalibrationRoutine()
        {
            _mreCalibration.Reset();

            // Reset position limits if aborted.
            SetDefaultLimits();

            Controller0.SetRegister<bool>(Controller101_Registers.START_TOUCH_ROUTINE_T0, false);
            Controller0.SetRegister<bool>(Controller101_Registers.START_TOUCH_ROUTINE_T1, false);
            Controller0.SetRegister<bool>(Controller101_Registers.START_TOUCH_ROUTINE_CAL, false);
        }

        public void StartTouchRoutine(int toolHead = -1)
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Start Touch Routine";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return;
            }

            AgitoToolhead currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];
            Logger.WriteLine($"Starting Touch Routine");
            Z1.Enable();
            Controller0.SetRegister<int>(Controller101_Registers.FAST_SPEED, Z1.ConvertToCounts(BedParameters.TouchFastSpeed));
            Controller0.SetRegister<int>(Controller101_Registers.LOW_SPEED, Z1.ConvertToCounts(BedParameters.TouchLowSpeed));
            Controller0.SetRegister<bool>(currentToolhead.Reg_StartTouchRoutine.ToString(), true);
            Thread.Sleep(100); //Wait for subroutine to process
        }

        public double GetTouchSample(int toolHead = -1)
        {

            AgitoToolhead currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];
            return Z1.ConvertToUserUnits(Controller0.GetRegister<int>(currentToolhead.Reg_TouchSample.ToString())) + currentToolhead.TriggerDistance;
        }

        public void StartCalibrationTouchRoutine()
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Start Cal Touch Routine";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return;
            }

            Logger.WriteLine($"Starting Touch Routine");
            Z1.Enable();
            Controller0.SetRegister<int>(Controller101_Registers.FAST_SPEED, Z1.ConvertToCounts(BedParameters.TouchFastSpeed));
            Controller0.SetRegister<int>(Controller101_Registers.LOW_SPEED, Z1.ConvertToCounts(BedParameters.TouchLowSpeed));
            Controller0.SetRegister<bool>(Controller101_Registers.START_TOUCH_ROUTINE_CAL, true);
            Thread.Sleep(100); //Wait for subroutine to process
        }

        public bool GetIsTouchActive(int toolHead = -1)
        {

            AgitoToolhead currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];
            return Messenger0.GetRegister<bool>(currentToolhead.Reg_StartTouchRoutine.ToString());
        }

        public double GetCalibrationTouchSample() => Z1.ConvertToUserUnits(Controller0.GetRegister<int>(Controller101_Registers.SAMPLE_CAL));

        public TriggerSourceType GetCalibrationTouchSource() => (TriggerSourceType)(object)Controller0.GetRegister<int>(Controller101_Registers.PROBE_SOURCE_CAL);

        /// <summary>
        /// Triggers ZhomeRoughTouch routine. Single sample in center of bed to compensate the offset from homing
        /// </summary>
        public virtual void BedHomeRoughTouch()
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Z Home Rough Touch";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return;
            }

            ActiveToolHeadId = 0;
            _mreCalibration.Set();
            X0.Enable();
            Y0.Enable();
            Z1.Enable();

            // heat hozzle to reference temp to account for thermal expansion
            _toolHeads[0]._heater.SetTemp(CalibrationParameters.refTemp);
            _toolHeads[0]._heater.Enable();
            _toolHeads[0]._extruder.Disable();

            // wait for hozzle heat up or cool down
            while (Math.Abs(_toolHeads[0].Heater.GetTemp() - _toolHeads[0]._heater.GetSetPoint()) > 10.0)
            {
                if (!_mreCalibration.WaitOne(100))
                    return;
            }

            // Make sure mapping isnt applied while sampling
            TopoEnable = TopoState.Disabled;

            // Open up negative position limit on Z axis during ABL.
            Z1.MinPositionLimit = BedParameters.RoughTouchMinZ;

            // Move to Z start postion
            _currentToolhead.Z.MoveAbsolute(position: BedParameters.RoughTouchPosition[2], speed: BedParameters.RoutineZSpeedToBeFixed);
            while (_currentToolhead.Z.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            // Move to XY start postion
            _currentToolhead.X.MoveAbsolute(position: BedParameters.RoughTouchPosition[0], speed: BedParameters.RoutineXYSpeedToBeFixed);
            _currentToolhead.Y.MoveAbsolute(position: BedParameters.RoughTouchPosition[1], speed: BedParameters.RoutineXYSpeedToBeFixed);

            while (_currentToolhead.X.IsInMotion || _currentToolhead.Y.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            if (_currentToolhead.TouchSensor.Get())
            {
                Logger.WriteLine("Sensor is already pressed please check the system");
                return;
            }

            Logger.WriteLine($"Starting Touch Routine");

            // Sets the fast and slow speeds on the controller registers.
            CalibrationMinZ = BedParameters.RoughTouchMinZ;
            StartTouchRoutine();

            while (Controller0.GetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString()))
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
                Logger.WriteLine($"Sensor Value: {_currentToolhead.TouchSensor.Get()}");
            }

            if (_mreCalibration.WaitOne(100) == false)
                return;

            double sample = GetTouchSample();

            Z1.MoveAbsolute(BedParameters.SafeDistanceToBeFixed, BedParameters.RoutineZSpeedToBeFixed);
            while (Z1.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            if (Math.Abs(sample) > BedParameters.MaxOffsetCompensationLimit)
            {
                AbortCalibrationRoutine();
                string message = $"Rough Touch Error: Offset exceeds limit: Z1:{sample:00.00}";
                (HAL_EventHandler as AgitoEventHandler).OnNonCriticalErrorEvent(new HAL_EventArgs(HSE_Events.NON_CRICITAL_EVENT, message));
                return;
            }

            // Apply the offset
            double[] zOffsets = { -sample, 0, 0 };
            ApplyZOffsets(zOffsets);
        }

        /// <summary>
        /// Triggers the Auto Bed Level routine
        /// </summary>
        public virtual void StartABL()
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Auto Bed Level";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return;
            }

            IsABLActive = true;
            ActiveToolHeadId = 0;
            _mreCalibration.Set();
            X0.Enable();
            Y0.Enable();
            Z1.Enable();
            // heat hozzle to reference temp to account for thermal expansion
            _toolHeads[0]._heater.SetTemp(CalibrationParameters.refTemp);
            _toolHeads[0]._heater.Enable();
            _toolHeads[0]._extruder.Disable();

            // wait for hozzle heat up or cool down
            while (Math.Abs(_toolHeads[0].Heater.GetTemp() - _toolHeads[0]._heater.GetSetPoint()) > 10.0)
            {
                if (!_mreCalibration.WaitOne(100))
                    return;
            }

            // Make sure mapping isnt applied while sampling
            TopoEnable = TopoState.Disabled;

            // Open up negative position limit on Z axis during ABL.
            Z1.SetPositionLimits(SyncBedParameters.BedLevelMinZ, Z1.InitialConfiguration.MaxPositionLimit);

            // Notify HMI to update view
            ABLIterations = new FileWatcherList<Iteration>() { Edited = true };
            ABLPoints.Edited = true;

            List<Vector3> points = new List<Vector3>();

            List<double[]> blPoints = BedLevelPoints.Points;
            foreach (double[] pos in blPoints)
            {
                if (pos.Length < 3)
                {
                    Logger.WriteLine("Auto Bed Level Points must have 3 numbers per line.");
                    AbortCalibrationRoutine();
                    return;
                }
                try
                {
                    Vector3 tempPnt = new Vector3(Convert.ToInt32(pos[0]), Convert.ToInt32(pos[1]), Convert.ToInt32(SyncBedParameters.ZStartTouchPosition));
                    points.Add(tempPnt);
                }
                catch
                {
                    Logger.WriteLine("Auto Bed Level Points parsing issue");
                    AbortCalibrationRoutine();
                }
            }


            ABLPoints.Values.Clear();

            // Construct ABLPoints
            foreach (Vector3 point in points)
            {
                ABLPoints.Values.Add(
                    new GoToPoint()
                    {
                        X = (int)point.X,
                        Y = (int)point.Y,
                        Z_Safe = (int)point.Z,
                        Measure = 0,
                        Sample = false,
                        Sampling = false
                    });
            }

            bool isZPhaseGTErrLimit = true;
            int iteration = 0;
            bool isIterLimitExceeded = false;

            while (_mreCalibration.WaitOne(100) && (!isIterLimitExceeded) && isZPhaseGTErrLimit)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;

                List<Vector3> results = new List<Vector3>();


                foreach (Vector3 point in points)
                {
                    if (_mreCalibration.WaitOne(100) == false)
                        return;

                    Logger.WriteLine($"Moving to Z:{point.Z}");
                    Z1.MoveAbsolute(position: point.Z, speed: SyncBedParameters.RoutineZSpeed);
                    while (Z1.IsInMotion)
                    {
                        if (_mreCalibration.WaitOne(100) == false)
                            return;
                    }
                    if (_mreCalibration.WaitOne(100) == false)
                        return;

                    Thread.Sleep(100); // Extra sleep for safety

                    Logger.WriteLine($"Moving to X:{point.X}, Y{point.Y}");
                    _currentToolhead.X.MoveAbsolute(position: point.X, speed: SyncBedParameters.RoutineXYSpeed);
                    _currentToolhead.Y.MoveAbsolute(position: point.Y, speed: SyncBedParameters.RoutineXYSpeed);
                    while (_currentToolhead.X.IsInMotion || _currentToolhead.Y.IsInMotion)
                    {
                        if (_mreCalibration.WaitOne(100) == false)
                            return;
                    }
                    if (_mreCalibration.WaitOne(100) == false)
                        return;


                    if (_currentToolhead.TouchSensor.Get())
                    {
                        Logger.WriteLine("Sensor is already pressed please check the system");
                        return;
                    }


                    Logger.WriteLine($"Starting Touch Routine");

                    // Sets the fast and slow speeds on the controller registers.
                    StartTouchRoutine();


                    while (Controller0.GetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString()))
                    {
                        if (_mreCalibration.WaitOne(100) == false)
                            return;
                        Logger.WriteLine($"Sensor Value: {_currentToolhead.TouchSensor.Get()}");
                    }

                    if (_mreCalibration.WaitOne(100) == false)
                        return;

                    double sample = GetTouchSample();
                    results.Add(new Vector3(point.X, point.Y, (float)sample));

                    ABLLastSample = sample;
                    ABLPoints.Values[ABLIndex].Measure = sample;
                    ABLPoints.Values[ABLIndex].Sample = true;

                    ABLIndex = (ABLIndex + 1) % ABLPoints.Values.Count;
                }


                Thread.Sleep(100); // Extra sleep for safety

                // Z1.MoveAbsolute(MachineParameters.BedLevelingZSafeDistance, MachineParameters.BedLevelingZSpeed); - Alexi
                Z1.MoveAbsolute(points[0].Z, SyncBedParameters.RoutineXYSpeed);
                while (Z1.IsInMotion)
                {
                    if (_mreCalibration.WaitOne(100) == false)
                        return;
                }
                if (_mreCalibration.WaitOne(100) == false)
                    return;

                Logger.WriteLine("RESULTS = ");

                BedLeveler bedLeveler = new BedLeveler();

                // Read in Z screw coordinates, used for Z offset calculation.
                List<Vector3> screwCrdnts = new List<Vector3>();
                screwCrdnts.Add(new Vector3(SyncBedParameters.Z1ScrewCrdnts[0], SyncBedParameters.Z1ScrewCrdnts[1], SyncBedParameters.Z1ScrewCrdnts[2]));
                screwCrdnts.Add(new Vector3(SyncBedParameters.Z2ScrewCrdnts[0], SyncBedParameters.Z2ScrewCrdnts[1], SyncBedParameters.Z2ScrewCrdnts[2]));
                screwCrdnts.Add(new Vector3(SyncBedParameters.Z3ScrewCrdnts[0], SyncBedParameters.Z3ScrewCrdnts[1], SyncBedParameters.Z3ScrewCrdnts[2]));
                screwCrdnts.Add(new Vector3(SyncBedParameters.T0inScrewCrdnts[0], SyncBedParameters.T0inScrewCrdnts[1], SyncBedParameters.T0inScrewCrdnts[2]));

                // Perform Z offset calculation and store results in array.
                double[] z_offsets = bedLeveler.NPointBedLevel(results, screwCrdnts);

                // Check that something did not go wrong and the offsets are within a reasonable threshold.
                if (Math.Abs(z_offsets[0]) > BedParameters.MaxOffsetCompensationLimit ||
                    Math.Abs(z_offsets[1]) > SyncBedParameters.MaxPhaseLimit ||
                    Math.Abs(z_offsets[2]) > SyncBedParameters.MaxPhaseLimit)
                {
                    AbortCalibrationRoutine();
                    string message = $"ABL Error: Offsets exceed limits: Z1:{z_offsets[0]:00.00}, Z2:{z_offsets[1]:00.00}, Z3:{z_offsets[2]:00.00}";
                    (HAL_EventHandler as AgitoEventHandler).OnNonCriticalErrorEvent(new HAL_EventArgs(HSE_Events.ABL_ITERATIONS, message));
                    return;
                }

                // Check if any of the calculated phase (or Z1) change is greater than error limit, if less, ABL has perfomed succesfully and will exit out.
                isZPhaseGTErrLimit = Math.Abs(z_offsets[0]) > SyncBedParameters.BedLevelingErrorLimit ||
                                Math.Abs(z_offsets[1]) > SyncBedParameters.BedLevelingErrorLimit ||
                                Math.Abs(z_offsets[2]) > SyncBedParameters.BedLevelingErrorLimit;

                Logger.WriteLine($"VALUES BEFORE COMPENSATION:");
                this.ReportZOffsets();

                ApplyZOffsets(z_offsets);

                Logger.WriteLine($"VALUES AFTER COMPENSATION:");
                this.ReportZOffsets();
                Logger.WriteLine($"Z Home Changed to : {BedParameters.HomePosition}");

                ABLIterations.Values.Add(new Iteration()
                {
                    Num = iteration,
                    Points = results.Select(v => (double)v.Z).ToList()
                });

                iteration += 1;
                // If iteration limit is exceeded, log and exit.
                isIterLimitExceeded = iteration > SyncBedParameters.MaxBedLevelingIterations;
                if (isIterLimitExceeded)
                {
                    string message = "Auto Bed Leveling Iteration Limit Exceeded. If issue persists, contact Essentium";
                    (HAL_EventHandler as AgitoEventHandler).OnNonCriticalErrorEvent(new HAL_EventArgs(HSE_Events.ABL_ITERATIONS, message));
                }
            }

            // Park before exiting
            Park();

            while (ToolHeads[0].IsInMotion || ToolHeads[1].IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            // Write out Bed Level results to json object
            List<double[]> blResults = new List<double[]>();
            foreach (GoToPoint gtp in ABLPoints.Values)
            {
                double[] tempPnt = { gtp.X, gtp.Y, gtp.Measure };
                blResults.Add(tempPnt);
            }
            BedLevelPoints.Points = blResults;
            // serialize JSON directly to a file
            string bedLevelPointsPath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.BED_LEVEL_POINTS}";
            File.WriteAllText(bedLevelPointsPath, JsonConvert.SerializeObject(BedLevelPoints, Formatting.Indented));

            // Reset position limits after successful ABl.
            SetDefaultLimits();

            ABLPoints.Edited = false;
            ABLIterations.Edited = false;
            IsABLActive = false;
        }

        /// <summary>
        /// Triggers the Auto Bed Level routine
        /// </summary>
        public virtual void AutoBedLevel(bool runOnce = false)
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Auto Bed Level";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return;
            }

            IsABLActive = true;
            ActiveToolHeadId = 0;
            _mreCalibration.Set();
            X0.Enable();
            Y0.Enable();
            Z1.Enable();
            // heat hozzle to reference temp to account for thermal expansion
            _toolHeads[0]._heater.SetTemp(CalibrationParameters.refTemp);
            _toolHeads[0]._heater.Enable();
            _toolHeads[0]._extruder.Disable();

            // wait for hozzle heat up or cool down
            while (Math.Abs(_toolHeads[0].Heater.GetTemp() - _toolHeads[0]._heater.GetSetPoint()) > 10.0)
            {
                if (!_mreCalibration.WaitOne(100))
                    return;
            }

            // Make sure mapping isnt applied while sampling
            TopoEnable = TopoState.Disabled;

            // Open up negative position limit on Z axis during ABL.
            Z1.MinPositionLimit = SyncBedParameters.BedLevelMinZ;

            // Notify HMI to update view
            ABLIterations = new FileWatcherList<Iteration>() { Edited = true };
            ABLPoints.Edited = true;

            List<double[]> points = new List<double[]>();

            // What do I need to do:
            //  - make a new file, bed level points
            //    . In there will be the able points and results
            //  - You need to add a parameter to the Bed find parameters for bed level Z height. 
            //  - source the points from the new file.
            //  - write the results to the new file. 

            List<double[]> blPoints = BedLevelPoints.Points;
            foreach (double[] pos in blPoints)
            {
                if (pos.Length < 3)
                {
                    Logger.WriteLine("Auto Bed Level Points must have 3 numbers per line.");
                    AbortCalibrationRoutine();
                    return;
                }
                try
                {
                    double[] tempPnt = { pos[0], pos[1], Convert.ToInt32(SyncBedParameters.ZStartTouchPosition)};
                    points.Add(tempPnt);
                }
                catch
                {
                    Logger.WriteLine("Auto Bed Level Points parsing issue");
                    AbortCalibrationRoutine();
                }
            }


            ABLPoints.Values.Clear();

            // Construct ABLPoints
            foreach (double[] point in points)
            {
                ABLPoints.Values.Add(
                    new GoToPoint()
                    {
                        X = (int)point[0],
                        Y = (int)point[1],
                        Z_Safe = (int)point[2],
                        Measure = 0,
                        Sample = false,
                        Sampling = false
                    });
            }

            // Move Z to safe position.
            Z1.MoveAbsolute(SyncBedParameters.SafeDistance, SyncBedParameters.RoutineZSpeed);
            while (Z1.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            bool isZPhaseGTErrLimit = true;
            int iteration = 0;
            bool isIterLimitExceeded = false;

            while (_mreCalibration.WaitOne(100) && (!isIterLimitExceeded) && isZPhaseGTErrLimit)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;

                List<double[]> results = new List<double[]>();

                // Start ABL. (Only one iteration)
                foreach (double[] point in points)
                {
                    if (_mreCalibration.WaitOne(100) == false)
                        return;

                    Logger.WriteLine($"Moving to Z:{point[2]}");
                    Z1.MoveAbsolute(position: point[2], speed: SyncBedParameters.RoutineZSpeed);
                    while (Z1.IsInMotion)
                    {
                        if (_mreCalibration.WaitOne(100) == false)
                            return;
                    }
                    if (_mreCalibration.WaitOne(100) == false)
                        return;

                    Thread.Sleep(100); // Extra sleep for safety

                    Logger.WriteLine($"Moving to X:{point[0]}, Y{point[1]}");
                    _currentToolhead.X.MoveAbsolute(position: point[0], speed: SyncBedParameters.RoutineXYSpeed);
                    _currentToolhead.Y.MoveAbsolute(position: point[1], speed: SyncBedParameters.RoutineXYSpeed);
                    while (_currentToolhead.X.IsInMotion || _currentToolhead.Y.IsInMotion)
                    {
                        if (_mreCalibration.WaitOne(100) == false)
                            return;
                    }
                    if (_mreCalibration.WaitOne(100) == false)
                        return;


                    if (_currentToolhead.TouchSensor.Get())
                    {
                        Logger.WriteLine("Sensor is already pressed please check the system");
                        return;
                    }


                    Logger.WriteLine($"Starting Touch Routine");

                    // Sets the fast and slow speeds on the controller registers.
                    StartTouchRoutine();


                    while (Controller0.GetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString()))
                    {
                        if (_mreCalibration.WaitOne(100) == false)
                            return;
                        Logger.WriteLine($"Sensor Value: {_currentToolhead.TouchSensor.Get()}");
                    }

                    if (_mreCalibration.WaitOne(100) == false)
                        return;

                    double sample = GetTouchSample();
                    double[] tempRes = { point[0], point[1], sample };
                    results.Add(tempRes);

                    ABLLastSample = sample;
                    ABLPoints.Values[ABLIndex].Measure = sample;
                    ABLPoints.Values[ABLIndex].Sample = true;

                    ABLIndex = (ABLIndex + 1) % ABLPoints.Values.Count;
                }

                Thread.Sleep(100); // Extra sleep for safety

                Z1.MoveAbsolute(points[0][2], SyncBedParameters.RoutineZSpeed);

                while (Z1.IsInMotion)
                {
                    if (_mreCalibration.WaitOne(100) == false)
                        return;
                }
                if (_mreCalibration.WaitOne(100) == false)
                    return;

                Logger.WriteLine("RESULTS = ");

                BedLeveler bedLeveler = new BedLeveler();

                // Read in Z screw coordinates, used for Z offset calculation.
                List<double[]> screwCrdnts = new List<double[]>();
                double[] z1 = { SyncBedParameters.Z1ScrewCrdnts[0], SyncBedParameters.Z1ScrewCrdnts[1], SyncBedParameters.Z1ScrewCrdnts[2] };
                double[] z2 = { SyncBedParameters.Z2ScrewCrdnts[0], SyncBedParameters.Z2ScrewCrdnts[1], SyncBedParameters.Z2ScrewCrdnts[2] };
                double[] z3 = { SyncBedParameters.Z3ScrewCrdnts[0], SyncBedParameters.Z3ScrewCrdnts[1], SyncBedParameters.Z3ScrewCrdnts[2] };
                double[] zO = { SyncBedParameters.T0inScrewCrdnts[0], SyncBedParameters.T0inScrewCrdnts[1], SyncBedParameters.T0inScrewCrdnts[2] };

                screwCrdnts.Add(z1);
                screwCrdnts.Add(z2);
                screwCrdnts.Add(z3);
                screwCrdnts.Add(zO);


                // Perform Z offset calculation and store results in array.
                double[] z_offsets = bedLeveler.NPointBedLevel(results, screwCrdnts, out double[] planeNorm, out double B0);

                // Check that something did not go wrong and the offsets are within the threshold.
                if (Math.Abs(z_offsets[0]) > BedParameters.MaxOffsetCompensationLimit ||
                    Math.Abs(z_offsets[1]) > SyncBedParameters.MaxPhaseLimit ||
                    Math.Abs(z_offsets[2]) > SyncBedParameters.MaxPhaseLimit)
                {
                    AbortCalibrationRoutine();
                    string message = $"ABL Error: Offsets exceed limits: Z1:{z_offsets[0]:00.00}, Z2:{z_offsets[1]:00.00}, Z3:{z_offsets[2]:00.00}";
                    (HAL_EventHandler as AgitoEventHandler).OnNonCriticalErrorEvent(new HAL_EventArgs(HSE_Events.ABL_ITERATIONS, message));
                    return;
                }

                // Check if any of the calculated phase (or Z1) change is greater than error limit, if less, ABL has perfomed succesfully and will exit out.
                isZPhaseGTErrLimit = Math.Abs(z_offsets[0]) > SyncBedParameters.BedLevelingErrorLimit ||
                                Math.Abs(z_offsets[1]) > SyncBedParameters.BedLevelingErrorLimit ||
                                Math.Abs(z_offsets[2]) > SyncBedParameters.BedLevelingErrorLimit;

                Logger.WriteLine($"VALUES BEFORE COMPENSATION:");
                this.ReportZOffsets();

                ApplyZOffsets(z_offsets);

                Logger.WriteLine($"VALUES AFTER COMPENSATION:");
                this.ReportZOffsets();
                Logger.WriteLine($"Z Home Changed to : {BedParameters.HomePosition}");


                // Reset position limits after successful ABl.
                SetDefaultLimits();

                ABLIterations.Values.Add(new Iteration()
                {
                    Num = iteration,
                    Points = results.Select(v => v[2]).ToList()
                });

                iteration += 1;
                // If iteration limit is exceeded, log and exit.
                isIterLimitExceeded = iteration > SyncBedParameters.MaxBedLevelingIterations;
                if (isIterLimitExceeded)
                {
                    string message = "Auto Bed Leveling Iteration Limit Exceeded. If issue persists, contact Essentium";
                    (HAL_EventHandler as AgitoEventHandler).OnNonCriticalErrorEvent(new HAL_EventArgs(HSE_Events.ABL_ITERATIONS, message));
                }

                if (runOnce)
                    isIterLimitExceeded = true;
            }

            // Park before exiting
            Park();

            while (ToolHeads[0].IsInMotion || ToolHeads[1].IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            // Write out Bed Level results to json object
            List<double[]> blResults = new List<double[]>();
            foreach (GoToPoint gtp in ABLPoints.Values)
            {
                double[] tempPnt = { gtp.X, gtp.Y, gtp.Measure };
                blResults.Add(tempPnt);
            }
            BedLevelPoints.Points = blResults;
            // serialize JSON directly to a file
            string bbedLevelPointsPath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.BED_LEVEL_POINTS}";
            File.WriteAllText(bbedLevelPointsPath, JsonConvert.SerializeObject(BedLevelPoints, Formatting.Indented));

            ABLPoints.Edited = false;
            ABLIterations.Edited = false;
            IsABLActive = false;
        }

        /// <summary>
        /// Reports to the logger the values of Z1 positions and Sync Axes Offsets
        /// </summary>
        private void ReportZOffsets()
        {
            Logger.WriteLine($"Z1 Position: {Z1.Position }");
            Logger.WriteLine($"Z2 Offset: {Z2.ConvertToUserUnits(Controller2.GetRegister<int>(Controller102_Registers.OFFSET_Z2))}");
            Logger.WriteLine($"Z3 Offset: {Z3.ConvertToUserUnits(Controller2.GetRegister<int>(Controller102_Registers.OFFSET_Z3))}");
        }

        /// <summary>
        /// Used for applying Z offsets to all 3 z motors.
        /// </summary>
        /// <param name="z_offsets"></param>
        public void ApplyZOffsets(double[] z_offsets)
        {
            double currentZ2offset = Z2.ConvertToUserUnits(Controller2.GetRegister<int>(Controller102_Registers.OFFSET_Z2));
            double currentZ3offset = Z3.ConvertToUserUnits(Controller2.GetRegister<int>(Controller102_Registers.OFFSET_Z3));

            //Update Bed and Sync Bed Parameters
            BedParameters.HomePosition += Math.Round(z_offsets[0], 3);
            SyncBedParameters.PhaseZ2 += Math.Round(z_offsets[1], 3);
            SyncBedParameters.PhaseZ3 += Math.Round(z_offsets[2], 3);
            BedParameters.MaxLimit = Math.Round(BedParameters.HomePosition + BedParameters.MaxLimOffset, 0); // Set Z max limit to ZHome + 5mm.

            // serialize JSON directly to a file
            string BedParamsPath = $"{configFilePath}{HSEFileNames.BED_PARAMS}";
            File.WriteAllText(BedParamsPath, JsonConvert.SerializeObject(BedParameters, Formatting.Indented));

            // serialize JSON directly to a file
            string SyncBedParamsPath = $"{featuresPath}{HSEFileNames.SYNC_BED_PARAMS}";
            File.WriteAllText(SyncBedParamsPath, JsonConvert.SerializeObject(SyncBedParameters, Formatting.Indented));

            // Update limits
            SetDefaultLimits();

            Z1.Disable();
            Z1.SetPosition(Z1.Position + z_offsets[0]);
            Z1.Enable();
            double newZ2offset = currentZ2offset + z_offsets[1];
            double newZ3offset = currentZ3offset + z_offsets[2];
            SyncAxes_SetOffsets(newZ2offset, newZ3offset);
        }

        /// <summary>
        /// Bed map for given tool head and perform ABL as well.
        /// </summary>
        /// <param name="toolHead"></param>
        public virtual void BedMappingWithABL(int toolHead = 0, bool skipABLandDataTrans = false)
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Bed Mapping";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return;
            }

            _mreCalibration.Set();

            double refTemp = CalibrationParameters.refTemp;
            if (toolHead == 1)
                refTemp = CalibrationParameters.refTemp1;

            // heat hozzle to reference temp to account for thermal expansion
            _toolHeads[toolHead]._heater.SetTemp(refTemp);
            _toolHeads[toolHead]._heater.Enable();
            _toolHeads[toolHead]._extruder.Disable();

            // wait for hozzle heat up or cool down
            while (Math.Abs(_toolHeads[toolHead].Heater.GetTemp() - _toolHeads[toolHead]._heater.GetSetPoint()) > 10.0)
            {
                if (!_mreCalibration.WaitOne(100))
                    return;
            }

            // Set X grid start parameter based on head
            double startX = ToolHeads[toolHead].MappingXStart;
            double startY = BedMappingParameters.MappingGridStartY;
            double startZ;

            startZ = BedMappingParameters.MappingGridStartZ;

            double minZ = BedMappingParameters.MappingMinZ;

            double xInc = BedMappingParameters.IncrementX;
            double yInc = BedMappingParameters.IncrementY;

            int xN = BedMappingParameters.GridNxM[0];
            int yN = BedMappingParameters.GridNxM[1];

            // Make sure mapping isnt applied while sampling
            TopoEnable = TopoState.Disabled;

            MoveToPoint(
            startX,
            startY,
            BedMappingParameters.SafeDistance, false);

            while (_currentToolhead.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            // Start grid point aquisition.
            GridProbeResult gpResults = GridProbe((startX, startY, startZ), (xInc, yInc), (xN, yN), 1, minZ, toolHead, false, "", true);

            // Move Z down to avoid collision with calibration sensor.
            ToolHeads[toolHead].Z.MoveAbsolute(BedMappingParameters.SafeDistance, BedMappingParameters.RoutineZSpeed);
            while (Z1.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            // Write out Bed Map results to json object
            List<double[]> bmResults_B4Trans = new List<double[]>();
            double xVal;
            double yVal = startY; ;

            for (int i = 0; i < gpResults.ProbeMatrix.RowCount; i++)
            {
                xVal = startX;
                for (int j = 0; j < gpResults.ProbeMatrix.ColumnCount; j++)
                {
                    double[] tempPntDouble = { xVal, yVal, (gpResults.ProbeMatrix[i, j] + _currentToolhead.TriggerDistance) };
                    bmResults_B4Trans.Add(tempPntDouble);

                    xVal += xInc;
                }
                yVal += yInc;
            }

            // Move back to home position before exiting.
            //double xPos = _currentToolhead._x.HomePosition;
            //double yPos = _currentToolhead._y.HomePosition;
            //Logger.WriteLine($"Moving to X:{xPos}, Y{yPos}");
            //_currentToolhead.X.MoveAbsolute(position: xPos, speed: BedFindParameters.BedLevelingXYSpeed);
            //_currentToolhead.Y.MoveAbsolute(position: yPos, speed: BedFindParameters.BedLevelingXYSpeed);
            //while (_currentToolhead.X.IsInMotion || _currentToolhead.Y.IsInMotion)
            //{
            //    if (_mreCalibration.WaitOne(100) == false)
            //        return;
            //}
            //if (_mreCalibration.WaitOne(100) == false)
            //    return;

            List<double[]> bmResults = bmResults_B4Trans;

            // Read in Z screw coordinates, used for Z offset calculation.
            List<double[]> screwCrdnts = new List<double[]>();
            double[] z1 = { SyncBedParameters.Z1ScrewCrdnts[0],     SyncBedParameters.Z1ScrewCrdnts[1],     SyncBedParameters.Z1ScrewCrdnts[2] };
            double[] z2 = { SyncBedParameters.Z2ScrewCrdnts[0],     SyncBedParameters.Z2ScrewCrdnts[1],     SyncBedParameters.Z2ScrewCrdnts[2] };
            double[] z3 = { SyncBedParameters.Z3ScrewCrdnts[0],     SyncBedParameters.Z3ScrewCrdnts[1],     SyncBedParameters.Z3ScrewCrdnts[2] };
            double[] zO = { SyncBedParameters.T0inScrewCrdnts[0],   SyncBedParameters.T0inScrewCrdnts[1],   SyncBedParameters.T0inScrewCrdnts[2] };

            screwCrdnts.Add(z1);
            screwCrdnts.Add(z2);
            screwCrdnts.Add(z3);
            screwCrdnts.Add(zO);

            if (!skipABLandDataTrans)
            {
                BedLeveler bedLeveler = new BedLeveler();

                // Perform Z offset calculation and store results in array.
                double[] z_offsets = bedLeveler.NPointBedLevel(bmResults, screwCrdnts, out double[] planeNorm, out double B0);

                // Check that something did not go wrong and the offsets are within the threshold.
                if (Math.Abs(z_offsets[0]) > BedParameters.MaxOffsetCompensationLimit ||
                    Math.Abs(z_offsets[1]) > SyncBedParameters.MaxPhaseLimit ||
                    Math.Abs(z_offsets[2]) > SyncBedParameters.MaxPhaseLimit)
                {
                    AbortCalibrationRoutine();
                    string message = $"Bed Leveling Error in Combined Map/ABL Routine: Calculated offsets exceed limits: Z1:{z_offsets[0]:00.00}, Z2:{z_offsets[1]:00.00}, Z3:{z_offsets[2]:00.00}";
                    (HAL_EventHandler as AgitoEventHandler).OnNonCriticalErrorEvent(new HAL_EventArgs(HSE_Events.ABL_ITERATIONS, message)); // Alexi - do we need to make an HSE event for each specific error.
                    return;
                }

                // Apply leveling adjustments calculated from bed map data.
                ApplyZOffsets(z_offsets);

                // Transform the bedmap points taken before ABL, to where they are after the ABL adjustment.
                bmResults = Transform_ABL_Pnts(planeNorm, screwCrdnts, bmResults, B0);
            }

            // Park before exiting
            Park();

            while (ToolHeads[0].IsInMotion || ToolHeads[1].IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            // Reset position limits.
            SetDefaultLimits();

            if (toolHead == 0)
                BedMapResults.BedMapResultsT0 = bmResults;
            else if (toolHead == 1)
                BedMapResults.BedMapResultsT1 = bmResults;
            else
            {
                Logger.WriteLine("Invalid toolhead input for writing output file. Contact Essentium");
                return;
            }

            // serialize JSON directly to a file
            string bedFineParamsPath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.BED_MAP_RESULTS}";
            File.WriteAllText(bedFineParamsPath, JsonConvert.SerializeObject(BedMapResults, Formatting.Indented));

            TopoDataWrite(toolHead); // Stores the new bed map data on the controller and writes it to the error map as well.
        }

        /// <summary>
        /// Only used for testing!
        /// </summary>
        public void Trnsfm_ABL_Pnts_Test()
        {
            List<double[]> bmResults = BedMapResults.BedMapResultsT0;
            BedLeveler bedLeveler = new BedLeveler();

            // Read in Z screw coordinates, used for Z offset calculation.
            List<double[]> screwCrdnts = new List<double[]>();
            double[] z1 = { SyncBedParameters.Z1ScrewCrdnts[0], SyncBedParameters.Z1ScrewCrdnts[1], SyncBedParameters.Z1ScrewCrdnts[2] };
            double[] z2 = { SyncBedParameters.Z2ScrewCrdnts[0], SyncBedParameters.Z2ScrewCrdnts[1], SyncBedParameters.Z2ScrewCrdnts[2] };
            double[] z3 = { SyncBedParameters.Z3ScrewCrdnts[0], SyncBedParameters.Z3ScrewCrdnts[1], SyncBedParameters.Z3ScrewCrdnts[2] };
            double[] zO = { SyncBedParameters.T0inScrewCrdnts[0], SyncBedParameters.T0inScrewCrdnts[1], SyncBedParameters.T0inScrewCrdnts[2] };
            screwCrdnts.Add(z1);
            screwCrdnts.Add(z2);
            screwCrdnts.Add(z3);
            screwCrdnts.Add(zO);

            // Perform Z offset calculation and store results in array.
            double[] z_offsets = bedLeveler.NPointBedLevel(bmResults, screwCrdnts, out double[] planeNorm, out double B0);

            List<double[]> adjustedBmResults = Transform_ABL_Pnts(planeNorm, screwCrdnts, bmResults, B0);
        }

        List<double[]> Transform_ABL_Pnts(double[] planeNorm, List<double[]> screwCrdnts,
                                          List<double[]> bmPoints, double B0)
        {
            BedLeveler bl = new BedLeveler();

            // Break out the Screw Coordinates so math is more legible.
            double[] z1Screw = screwCrdnts[0];
            double[] zOScrew = screwCrdnts[3];

            double[] bmPoints_X = new double[bmPoints.Count];
            double[] bmPoints_Y = new double[bmPoints.Count];
            double[] bmPoints_Z = new double[bmPoints.Count];

            int index = 0;
            foreach (double[] element in bmPoints)
            {
                bmPoints_X[index] = element[0];
                bmPoints_Y[index] = element[1];
                bmPoints_Z[index] = element[2];

                index++;
            }
            double[] ones = Enumerable.Repeat<double>(1, bmPoints.Count).ToArray();
            Matrix<double> points = DenseMatrix.OfRowArrays(bmPoints_X, bmPoints_Y, bmPoints_Z, ones);

            // Create the vectors that will make up the transform.
            double[] nvCFz = planeNorm;

            // Normalize the vector.
            nvCFz = bl.NormalizeArray(nvCFz);

            double[] unitZVec = { 0, 0, 1 };
            // Get axis of rotation about which entire coordinate frame rotates.
            // Get angle of that rotation.
            double[] axisCrdntRotation = bl.NormalizeArray(bl.CrossProduct(nvCFz, unitZVec));
            double axisRotationAngle = bl.AngleBetweenVectors(nvCFz, unitZVec);

            // set repetative variables up for smaller math equations.
            double ca = Math.Cos(axisRotationAngle);
            double sa = Math.Sin(axisRotationAngle);
            double t = 1 - ca;
            double xa = axisCrdntRotation[0];
            double ya = axisCrdntRotation[1];
            double za = axisCrdntRotation[2];

            // Formulas for each element of the 3x3 rotation matrix
            // This is axis angle represented as a rotation matrix.
            double r11 = (t * xa * xa) + ca;
            double r12 = (t * xa * ya) - (za * sa);
            double r13 = (t * xa * za) + (ya * sa);
            double r21 = (t * xa * ya) + (za * sa);
            double r22 = (t * ya * ya) + ca;
            double r23 = (t * ya * za) - (xa * sa);
            double r31 = (t * xa * za) - (ya * sa);
            double r32 = (t * ya * za) + (xa * sa);
            double r33 = (t * za * za) + ca;

            double[] row1 = { r11, r12, r13, 0 };
            double[] row2 = { r21, r22, r23, 0 };
            double[] row3 = { r31, r32, r33, 0 };

            double[] btmRowTransMat = { 0, 0, 0, 1 };

            double d = B0 + (planeNorm[0] * (z1Screw[0] + zOScrew[0]) + planeNorm[1] * (z1Screw[1] + zOScrew[1])) / planeNorm[2];

            // Create matrix that is a translation back to Z1 screw in printer coordinates.
            Matrix<double> transToZScrew = DenseMatrix.CreateIdentity(4);
            transToZScrew[0, 3] = -zOScrew[0];
            transToZScrew[1, 3] = -zOScrew[1];
            transToZScrew[2, 3] = d;

            // Create transform matrix based on the norm vector of the plane.
            Matrix<double> axisAngleTransform = DenseMatrix.OfRowArrays(row1, row2, row3, btmRowTransMat);
            axisAngleTransform = axisAngleTransform.Transpose(); // Used to get ransform in correct direction.

            // Create matrix that translates back to origin along the rotated axes.
            Matrix<double> transBackToOrigin = DenseMatrix.CreateIdentity(4);
            transBackToOrigin[0, 3] = zOScrew[0];
            transBackToOrigin[1, 3] = zOScrew[1];
            transBackToOrigin[2, 3] = 0;

            // Multiply transToZScrew*transMat
            Matrix<double> tempMat = transToZScrew.Multiply(axisAngleTransform);

            // Multiply transToZScrew*transMat*transBackToOrigin
            Matrix<double> fullTransform = tempMat.Multiply(transBackToOrigin);

            // Invert the transform to transform the points into the newly adjust(by ABL) frame.
            fullTransform = fullTransform.Inverse();

            Matrix<double> transformedPnts = fullTransform.Multiply(points);

            List<double[]> transPntsList = new List<double[]>();

            for (int i = 0; i < transformedPnts.ColumnCount; i++)
            {
                double[] tempPnt = { points[0, i], points[1, i], transformedPnts[2, i] };
                // Keep this line for future. It use the fully transformed data and is more accurate. However, it can only
                // be used with the error map can interpolate in shapes more than just grids.
                // ******  double[] tempPnt = { transformedPnts[0, i], transformedPnts[1, i], transformedPnts[2, i] };
                transPntsList.Add(tempPnt);
            }
            return transPntsList;
        }

        /// <summary>
        /// Bed map for given tool head in a grid based on config parameters.
        /// </summary>
        /// <param name="toolHead"></param>
        public virtual void BedMapping(int toolHead = 0)
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Bed Mapping";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return;
            }

            _mreCalibration.Set();

            double refTemp = UserParameters.ToolheadStanbyTemps[toolHead];
            

            // heat hozzle to reference temp to account for thermal expansion
            _toolHeads[toolHead]._heater.SetTemp(refTemp);
            _toolHeads[toolHead]._heater.Enable();
            _toolHeads[toolHead]._extruder.Disable();

            // wait for hozzle heat up or cool down
            while (Math.Abs(_toolHeads[toolHead].Heater.GetTemp() - _toolHeads[toolHead]._heater.GetSetPoint()) > 10.0)
            {
                if (!_mreCalibration.WaitOne(100))
                    return;
            }

            // Set X grid start parameter based on head
            double startX = ToolHeads[toolHead].MappingXStart;

            double startY = BedMappingParameters.MappingGridStartY;
            double startZ = BedMappingParameters.MappingGridStartZ;

            double minZ = BedMappingParameters.MappingMinZ;

            double xInc = BedMappingParameters.IncrementX;
            double yInc = BedMappingParameters.IncrementY;

            int xN = BedMappingParameters.GridNxM[0];
            int yN = BedMappingParameters.GridNxM[1];

            // Make sure mapping isnt applied while sampling
            TopoEnable = TopoState.Disabled;

            MoveToPoint(
            startX,
            startY,
           BedMappingParameters.SafeDistance, false);

            while (_currentToolhead.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            // Move Z to safe position.
            ToolHeads[toolHead].Z.MoveAbsolute(BedMappingParameters.SafeDistance, BedMappingParameters.RoutineZSpeed);
            while (Z1.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            // Start grid point aquisition.
            GridProbeResult gpResults = GridProbe((startX, startY, startZ), (xInc, yInc), (xN, yN), 1, minZ, toolHead, false, "", true);

            // Move Z down to avoid collision with calibration sensor.
            ToolHeads[toolHead].Z.MoveAbsolute(BedMappingParameters.SafeDistance, BedMappingParameters.RoutineZSpeed);
            while (Z1.IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            // Park before exiting
            Park();

            while (ToolHeads[0].IsInMotion || ToolHeads[1].IsInMotion)
            {
                if (_mreCalibration.WaitOne(100) == false)
                    return;
            }
            if (_mreCalibration.WaitOne(100) == false)
                return;

            // Reset position limits.
            SetDefaultLimits();

            // Write out Bed Map results to json object
            List<double[]> bmResults = new List<double[]>();
            double xVal;
            double yVal = startY; ;

            //gpResults.ProbeMatrix *= -1;

            for (int i = 0; i < gpResults.ProbeMatrix.RowCount; i++)
            {
                xVal = startX;
                for (int j = 0; j < gpResults.ProbeMatrix.ColumnCount; j++)
                {
                    double[] tempPnt = { xVal, yVal, (gpResults.ProbeMatrix[i, j] + _currentToolhead.TriggerDistance) };

                    bmResults.Add(tempPnt);
                    xVal += xInc;
                }
                yVal += yInc;
            }

            if (toolHead == 0)
                BedMapResults.BedMapResultsT0 = bmResults;
            else if (toolHead == 1)
                BedMapResults.BedMapResultsT1 = bmResults;
            else
            {
                Logger.WriteLine("Invalid toolhead input for writing output file. Contact Essentium");
                return;
            }

            // serialize JSON directly to a file
            string bedFineParamsPath = $"{HSEFilePaths.CONFIG_BASE_PATH}{HSEFilePaths.CONFIG_FOLDER}{HSEFileNames.BED_MAP_RESULTS}";
            File.WriteAllText(bedFineParamsPath, JsonConvert.SerializeObject(BedMapResults, Formatting.Indented));

            TopoDataWrite(toolHead); // Stores the new bed map data on the controller.
        }

        /// <summary>
        /// Reads bed map data from config file and writes to allocated memory on controller, if writeToErrMap is true it will directly write data to the err map too.
        /// </summary>
        public void TopoDataWrite(int toolHead = 0)
        {
            ErrorMapInputs ErrMapInptsXAxis = new ErrorMapInputs();
            ErrorMapInputs ErrMapInptsYAxis = new ErrorMapInputs();
            ErrorMapInputs ErrMapInptsZAxis = new ErrorMapInputs();

            // Deserialize Json to read any updated map values.
            BedMapResultsType currentBedMapValues = JsonConvert.DeserializeObject<BedMapResultsType>(File.ReadAllText($"{configFilePath}{HSEFileNames.BED_MAP_RESULTS}"));

            ErrMapInptsXAxis.PortID = _toolHeads[toolHead]._x.PortId;
            ErrMapInptsXAxis.MainorAux = MainOrAux.Main;
            ErrMapInptsXAxis.StartPos = _toolHeads[toolHead]._x.ConvertToCounts(_toolHeads[toolHead].MappingXStart);
            ErrMapInptsXAxis.NumberOfRows = BedMappingParameters.GridNxM[0];
            ErrMapInptsXAxis.Increment = _toolHeads[toolHead]._x.ConvertToCounts(BedMappingParameters.IncrementX);

            ErrMapInptsYAxis.PortID = _toolHeads[toolHead]._y.PortId;
            ErrMapInptsYAxis.MainorAux = MainOrAux.Main;
            ErrMapInptsYAxis.StartPos = _toolHeads[toolHead]._y.ConvertToCounts(BedMappingParameters.MappingGridStartY);
            ErrMapInptsYAxis.NumberOfRows = BedMappingParameters.GridNxM[1];
            ErrMapInptsYAxis.Increment = _toolHeads[toolHead]._y.ConvertToCounts(BedMappingParameters.IncrementY);

            ErrMapInptsZAxis.PortID = _toolHeads[toolHead]._z.PortId;
            ErrMapInptsZAxis.MainorAux = MainOrAux.Main;
            ErrMapInptsZAxis.StartPos = 0;
            ErrMapInptsZAxis.NumberOfRows = 2;
            ErrMapInptsZAxis.Increment = _toolHeads[toolHead]._z.ConvertToCounts(BedMappingParameters.ZTopoDisipationPosition);

            // Get the count of the full data table. Used to offset data index for Zeros tables.
            int mapCount = ((ErrMapInptsXAxis.NumberOfRows + 2) * ErrMapInptsYAxis.NumberOfRows) * ErrMapInptsZAxis.NumberOfRows;
            int Map0ZerosStartIndex = BedMappingParameters.ErrMapStartIndexes[0] + mapCount;
            int Map1ZerosStartIndex = BedMappingParameters.ErrMapStartIndexes[1] + mapCount;

            if (toolHead == 0)
            {
                Controller0.SetRegister<int>(Controller101_Registers.MAP0_ENCODER_1, (int)_currentToolhead._z.ErrorMap.GetEncoderFeedback(ErrMapInptsXAxis.PortID, MainOrAux.Main));
                Controller0.SetRegister<int>(Controller101_Registers.MAP0_ENCODER_2, (int)_currentToolhead._z.ErrorMap.GetEncoderFeedback(ErrMapInptsYAxis.PortID, MainOrAux.Main));
                Controller0.SetRegister<int>(Controller101_Registers.MAP0_ENCODER_3, (int)_currentToolhead._z.ErrorMap.GetEncoderFeedback(ErrMapInptsZAxis.PortID, MainOrAux.Main));

                Controller0.SetRegister<int>(Controller101_Registers.MAP0_START_POS_1, (ErrMapInptsXAxis.StartPos - ErrMapInptsXAxis.Increment));  // This is so we can set the initial row to zeros.
                Controller0.SetRegister<int>(Controller101_Registers.MAP0_START_POS_2, ErrMapInptsYAxis.StartPos);
                Controller0.SetRegister<int>(Controller101_Registers.MAP0_START_POS_3, ErrMapInptsZAxis.StartPos);

                Controller0.SetRegister<int>(Controller101_Registers.MAP0_NUM_ROWS_1, ErrMapInptsXAxis.NumberOfRows + 2); // This is to make room for the extra two rows of zeros.
                Controller0.SetRegister<int>(Controller101_Registers.MAP0_NUM_CLMNS_2, ErrMapInptsYAxis.NumberOfRows);
                Controller0.SetRegister<int>(Controller101_Registers.MAP0_NUM_LAYERS_3, ErrMapInptsZAxis.NumberOfRows);

                Controller0.SetRegister<int>(Controller101_Registers.MAP0_INCREMENT_1, ErrMapInptsXAxis.Increment);
                Controller0.SetRegister<int>(Controller101_Registers.MAP0_INCREMENT_2, ErrMapInptsYAxis.Increment);
                Controller0.SetRegister<int>(Controller101_Registers.MAP0_INCREMENT_3, ErrMapInptsZAxis.Increment);

                Controller0.SetRegister<int>(Controller101_Registers.MAP0_START_INDEX, BedMappingParameters.ErrMapStartIndexes[0]);

                // Set index for zero map at the end of where the current map is stored. 
                Controller0.SetRegister<int>(Controller101_Registers.MAP0_ZEROS_START_INDEX, Map0ZerosStartIndex);
            }
            else if (toolHead == 1)
            {
                Controller0.SetRegister<int>(Controller101_Registers.MAP1_ENCODER_1, (int)_currentToolhead._z.ErrorMap.GetEncoderFeedback(ErrMapInptsXAxis.PortID, MainOrAux.Main));
                Controller0.SetRegister<int>(Controller101_Registers.MAP1_ENCODER_2, (int)_currentToolhead._z.ErrorMap.GetEncoderFeedback(ErrMapInptsYAxis.PortID, MainOrAux.Main));
                Controller0.SetRegister<int>(Controller101_Registers.MAP1_ENCODER_3, (int)_currentToolhead._z.ErrorMap.GetEncoderFeedback(ErrMapInptsZAxis.PortID, MainOrAux.Main));

                Controller0.SetRegister<int>(Controller101_Registers.MAP1_START_POS_1, (ErrMapInptsXAxis.StartPos - ErrMapInptsXAxis.Increment));  // This is so we can set the initial row to zeros.
                Controller0.SetRegister<int>(Controller101_Registers.MAP1_START_POS_2, ErrMapInptsYAxis.StartPos);
                Controller0.SetRegister<int>(Controller101_Registers.MAP1_START_POS_3, ErrMapInptsZAxis.StartPos);

                Controller0.SetRegister<int>(Controller101_Registers.MAP1_NUM_ROWS_1, ErrMapInptsXAxis.NumberOfRows + 2); // This is to make room for the extra two rows of zeros.
                Controller0.SetRegister<int>(Controller101_Registers.MAP1_NUM_CLMNS_2, ErrMapInptsYAxis.NumberOfRows);
                Controller0.SetRegister<int>(Controller101_Registers.MAP1_NUM_LAYERS_3, ErrMapInptsZAxis.NumberOfRows);

                Controller0.SetRegister<int>(Controller101_Registers.MAP1_INCREMENT_1, ErrMapInptsXAxis.Increment);
                Controller0.SetRegister<int>(Controller101_Registers.MAP1_INCREMENT_2, ErrMapInptsYAxis.Increment);
                Controller0.SetRegister<int>(Controller101_Registers.MAP1_INCREMENT_3, ErrMapInptsZAxis.Increment);

                Controller0.SetRegister<int>(Controller101_Registers.MAP1_START_INDEX, BedMappingParameters.ErrMapStartIndexes[1]);

                // Set index for zero map at the end of where the current map is stored. 
                Controller0.SetRegister<int>(Controller101_Registers.MAP1_ZEROS_START_INDEX, Map1ZerosStartIndex);
            }
            else
            {
                Logger.WriteLine("Invalid head used for Topo Store Data. Data NOT stored");
                //(HAL_EventHandler as AgitoEventHandler).OnNonCriticalErrorEvent(new HAL_EventArgs(HSE_Events.ABL_ITERATIONS, message));
                return;
            }

            // Create zero map with same length as the actual bed map.
            List<double> fullBedMapDataTable = new List<double>(new double[mapCount]);
            int tableStartIndex;

            // First write zeros to data table on controller
            if (toolHead == 0)
                tableStartIndex = Map0ZerosStartIndex;
            else if (toolHead == 1)
                tableStartIndex = Map1ZerosStartIndex;
            else
            {
                Logger.WriteLine("Invalid head chosen for Topo write.");
                return;
            }

            // Send data to controller
            int errMapZerosWriteState = _currentToolhead._z.ErrorMap.ThreeD(ErrMapInptsXAxis, ErrMapInptsYAxis, ErrMapInptsZAxis, fullBedMapDataTable, tableStartIndex);

            if (errMapZerosWriteState == 0)
                Logger.WriteLine("In Writing Zeros Error Map data table: number of elements of error map grid do not match the set number of rows and columns for the grid");
            if (errMapZerosWriteState == 1)
                Logger.WriteLine("In Writing Zeros Error Map data table: All values for error map were not properly defined.");
            if (errMapZerosWriteState == 2)
                Logger.WriteLine("In Writing Zeros Error Map data table: Axis still in motion when trying to write parameters.");


            // Now write the actual bed map data to controller
            List<double[]> headMap;
            // The trigger distance was already taken care of when storing the map in the Json, do not reapply.
            // Read in the latest bed map data based on current head.
            if (toolHead == 0)
            {
                headMap = currentBedMapValues.BedMapResultsT0;
                tableStartIndex = BedMappingParameters.ErrMapStartIndexes[0];
            }
            else if (toolHead == 1)
            {
                headMap = currentBedMapValues.BedMapResultsT1;
                tableStartIndex = BedMappingParameters.ErrMapStartIndexes[1];
            }
            else
            {
                Logger.WriteLine("Invalid head chosen for Topo write.");
                return;
            }

            // Create list of Z component of bed map data. 
            List<double> bedMapGrid = new List<double>();
            foreach (double[] point in headMap)
            {
                bedMapGrid.Add(-point[2]); // Must be a negative to get correct comp direction. 
            }

            _currentToolhead._z.ErrorMap.currentHead = toolHead;

            // Create the full data set including row of padded zeros on both ends of the table in the X direction. As well as a second layer of zeros for decay. 
            fullBedMapDataTable = CreateBedMapDataTable(ErrMapInptsXAxis, ErrMapInptsYAxis, bedMapGrid);

            // Send the grid values to the controller. 
            int errMapWriteState = _currentToolhead._z.ErrorMap.ThreeD(ErrMapInptsXAxis, ErrMapInptsYAxis, ErrMapInptsZAxis, fullBedMapDataTable, tableStartIndex);
            if (errMapWriteState == 0)
                Logger.WriteLine("In Writing Error Map data table: Number of elements of error map grid do not match the set number of rows and columns for the grid");
            if (errMapWriteState == 1)
                Logger.WriteLine("In Writing Error Map data table: All values for error map were not properly defined.");
            if (errMapWriteState == 2)
                Logger.WriteLine("In Writing Error Map data table: Axis still in motion when trying to write parameters.");
        }

        /// <summary>
        /// Creates the full data set for bed mapping including row of padded zeros on both ends of the table in the X direction. 
        /// As well as a second layer of zeros for decay, if chosen.
        /// </summary>
        /// <param name="ErrMapEncoder1"></param>
        /// <param name="ErrMapEncoder2"></param>
        /// <param name="bedMapData"></param>
        /// <param name="decayThirdDim"></param>
        /// <returns></returns>
        List<double> CreateBedMapDataTable(ErrorMapInputs ErrMapEncoder1, ErrorMapInputs ErrMapEncoder2, List<double> bedMapData, bool decayThirdDim = true)
        {
            // Insert zeros on X axis edges so that during an err map swap there are no discontinuities. 
            List<double> errMapList = bedMapData.ToList();
            List<double> errMapZeroEdge = new List<double>();
            for (int i = 0; i < ErrMapEncoder2.NumberOfRows; i++)
            {
                errMapZeroEdge.Add(0);
                errMapZeroEdge.AddRange(errMapList.GetRange(0, ErrMapEncoder1.NumberOfRows));
                errMapZeroEdge.Add(0);
                errMapList.RemoveRange(0, ErrMapEncoder1.NumberOfRows);
            }

            if (decayThirdDim)
            {
                // Currently, this assumes there is only two layers of the 3D map.
                //  - First layer is the main 2D map.
                //  - Second layer is all zeros.
                //  - Any layer more than that will also be initialized t zeros.
                errMapZeroEdge.AddRange(Enumerable.Repeat(0.0, errMapZeroEdge.Count));
            }

            return errMapZeroEdge;
        }

        /// <summary>
        /// Probe space in a n*
        /// </summary>
        /// <param name="startCord">Initial coordinates for probe</param>
        /// <param name="increments">Tuple for x and y increment distance</param>
        /// <param name="nxn">Tuple for the number of probes in x and y</param>
        /// <param name="nSamples">integer for how many sample probes to take at each location and average</param>
        /// <param name="minZ">distance to end probe and return min height</param>
        /// <param name="toolHead">toolhead to perform probe on</param>
        /// <param name="dumpToCsv">if specified, a csv will be output to the LoggingData folder with the formatted data</param>
        /// <param name="filenamePrefix">a string which will be prepended to csv filename</param>
        /// <returns>Returns GridProbeResult containing matrix and list of sampled points</returns>
        public GridProbeResult GridProbe((double, double, double) startCord,
            (double, double) increments, (int, int) nxn, int nSamples = 1, double minZ = -1, int toolHead = -1,
            bool dumpToCsv = false, string filenamePrefix = "", bool isBedMapping = false)
        {
            (double startX, double startY, double startZ) = startCord;
            (double incX, double incY) = increments;
            (int numX, int numY) = nxn;

            List<(double, double, double, TriggerSourceType)> rawSamples = new List<(double, double, double, TriggerSourceType)>();
            List<(double, double, double, TriggerSourceType)> avgSamples = new List<(double, double, double, TriggerSourceType)>();

            Matrix<double> samples = new DenseMatrix(numY, numX);

            AgitoToolhead currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Grid Probe";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
            }

            _mreCalibration.Set();

            double safeDistance, routineZSpeed, routineXYSpeed;
            // Set safe minimum z to bottom trigger
            if (isBedMapping)
            {
                CalibrationMinZ = minZ;
                safeDistance    = BedMappingParameters.SafeDistance;
                routineXYSpeed  = BedMappingParameters.RoutineXYSpeed;
                routineZSpeed   = BedMappingParameters.RoutineZSpeed;
            }
            else
            {
                CalibrationMinZ = startZ - minZ;
                safeDistance    = CalibrationParameters.SafeDistance;
                routineXYSpeed  = CalibrationParameters.RoutineXYSpeed;
                routineZSpeed   = CalibrationParameters.RoutineZSpeed;
            }

            // If not called from bed mapping, move away in Z
            if (!isBedMapping)
            {
                currentToolhead.Z.MoveRelative(Directions.POSITIVE, safeDistance,
                routineZSpeed);

                while (currentToolhead.Z.IsInMotion)
                {
                    if (!_mreCalibration.WaitOne(100))
                        return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                }
            }
            else
            {
                // Setup information to hand to Thales
                BedMappingPoints.Edited = true;
                BedMappingPoints.Values.Clear();
                BedMappingResults.Values.Clear();
                for (int x = 0; x < numX; x++)
                {
                    for (int y = 0; y < numY; y++)
                    {
                        double xc = startX + incX * x;
                        double yc = startY + incY * y;

                        if (x % 2 != 0 && y < numY)
                        {
                            yc = startY + incY * (numY - y - 1);
                        }

                        BedMappingPoints.Values.Add(new GoToPoint()
                        {
                            X = (int)xc,
                            Y = (int)yc,
                            Z_Safe = (int)safeDistance,
                            Sample = false
                        });
                    }
                }
            }

            Logger.WriteLine($"Starting At: {startX} {startY}");

            // Move to first X Y position
            currentToolhead.X.MoveAbsolute(startX, routineXYSpeed);
            currentToolhead.Y.MoveAbsolute(startY, routineXYSpeed);

            while (currentToolhead.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
            }

            Thread.Sleep(500);

            // point count
            int n = 0;

            _currentProbeSample = 0;
            _totalProbeSamples = numX * numY * nSamples;
            OnRaiseCalibrationProgressUpdate();

            // Do X points slow
            for (int x = 0; x < numX; x++)
            {
                // Do Y points fast
                for (int y = 0; y < numY; y++)
                {
                    // Move to safe Z
                    currentToolhead.Z.MoveAbsolute(startZ, routineZSpeed);

                    while (currentToolhead._z.IsInMotion)
                    {
                        if (!_mreCalibration.WaitOne(100))
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                    }

                    // calculated coordinates to avoid noise from servo system
                    double xc = startX + incX * x;
                    double yc = startY + incY * y;

                    if (x % 2 != 0 && y < numY)
                    {
                        yc = startY + incY * (numY - y - 1);
                    }

                    double cumsum = 0.0;
                    TriggerSourceType source = default;
                    // multi-sample point
                    for (int s = 0; s < nSamples; s++)
                    {
                        n += 1;
                        _currentProbeSample = n;
                        OnRaiseCalibrationProgressUpdate();

                        Logger.WriteLine($"Sample {n} of {numX * numY * nSamples}");
                        // Start routine
                        StartCalibrationTouchRoutine();
                        Console.Write("Probing");

                        // Wait for routine
                        while (!IsCalibrationTouchActive)
                        {
                            if (!_mreCalibration.WaitOne(100))
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                            //Console.Write(".");
                        }

                        while (currentToolhead._z.IsInMotion)
                        {
                            if (!_mreCalibration.WaitOne(100))
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                        }

                        Console.WriteLine("Done");

                        double sample = GetCalibrationTouchSample();
                        source = GetCalibrationTouchSource();

                        Logger.WriteLine($"Sample @ ({xc:F3} {yc:F3}): {sample:F3} type: {source}");

                        // add to cumulative sum
                        cumsum += sample;

                        // add to sample list
                        rawSamples.Add((xc, yc, sample, source));

                        if (x % 2 == 0)
                        {

                            samples[y, x] = sample;
                        }
                        else
                        {
                            samples[numY - y - 1, x] = sample;
                        }

                        while (currentToolhead._z.IsInMotion)
                        {
                            if (!_mreCalibration.WaitOne(100))
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                        }

                        // Move to safe Z
                        currentToolhead.Z.MoveAbsolute(startZ, routineZSpeed);

                        while (currentToolhead._z.IsInMotion)
                        {
                            if (!_mreCalibration.WaitOne(100))
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                        }
                    }

                    if (isBedMapping)
                    {
                        BedMappingResults.Values.Add(new Point3D()
                        {
                            X = xc,
                            Y = yc,
                            Z = rawSamples.Last().Item3 + currentToolhead.TriggerDistance
                        });

                        BedMappingPoints.Values.First(p => p.X == xc && p.Y == yc).Sample = true;
                    }

                    avgSamples.Add((currentToolhead.X.Position, currentToolhead.Y.Position, cumsum / nSamples, source));

                    // Don't shift on last point
                    if (y < (numY - 1))
                    {
                        // Zigzag for minimal horizontal movement between points
                        currentToolhead.Y.MoveRelative(x % 2 == 0 ? Directions.POSITIVE : Directions.NEGATIVE,
                            incY, routineXYSpeed);
                    }

                    while (currentToolhead.IsInMotion)
                    {
                        if (!_mreCalibration.WaitOne(100))
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                    }
                }

                bool skipLastXMove = ((numX - x) <= 1);  //inPlanarization &&
                if (!skipLastXMove)
                {
                    // Move to next X row
                    currentToolhead.X.MoveRelative(Directions.POSITIVE, incX,
                        routineXYSpeed);

                    while (currentToolhead.X.IsInMotion || currentToolhead.Y.IsInMotion)
                    {
                        if (!_mreCalibration.WaitOne(100))
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                    }
                }
            }

            BedMappingResults.Edited = true;

            StringWriter results = new StringWriter();

            results.WriteLine("Results:");
            foreach ((double px, double py, double pz, TriggerSourceType s) in avgSamples)
            {
                results.WriteLine($"{px:F3},{py:F3},{pz:F3},{s}");
            }

            Logger.WriteLine(results.ToString());

            if (dumpToCsv)
            {
                Directory.CreateDirectory($@"C:\Essentium\LoggingData\{resultsDir}");
                string logPath = Path.Combine($@"C:\Essentium\LoggingData\{resultsDir}", $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}_{filenamePrefix}_{numX}x{numY}.csv");

                using (StreamWriter outputFile = new StreamWriter(logPath, true))
                {
                    outputFile.WriteLine("x,y,z,s");
                    foreach ((double px, double py, double pz, TriggerSourceType s) in avgSamples)
                    {
                        outputFile.WriteLine($"{px:F3},{py:F3},{pz:F3},{(int)s}");
                    }
                }
            }

            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = false };
        }

        /// <summary>
        /// Perform a calibration for hozzles with diameters greater than equal to 0.8mm from values in calibration settings
        /// </summary>
        /// <param name="toolHead">optional parameter specifying toolhead, defaults to current</param>
        /// <returns>triplet tuple of the center tip coordinate of the calibration button</returns>
        public (double, double, double) ToolHeadAutoCalibration(int toolHead = -1)
        {
            int useToolHead = toolHead < 0 ? ActiveToolHeadId : toolHead;

            double startX;
            double startY;
            double startZ;

            if (toolHead == 0)
            {
                startX = CalibrationParameters.T0StartX;
                startY = CalibrationParameters.T0StartY;
                startZ = CalibrationParameters.T0StartZ;
            }
            else
            {
                startX = CalibrationParameters.T1StartX;
                startY = CalibrationParameters.T1StartY;
                startZ = CalibrationParameters.T1StartZ;
            }

            double coarseInc = CalibrationParameters.CoarseIncrement;
            double fineInc = CalibrationParameters.FineIncrement;

            int coarseN = CalibrationParameters.CoastGridN;
            int fineN = CalibrationParameters.FineGridN;

            double minZ = CalibrationParameters.minZ;
            double refTemp = CalibrationParameters.refTemp;

            return ToolHeadAutoCalibration((startX, startY, startZ), (coarseInc, fineInc), (coarseN, fineN),
                refTemp, minZ, toolHead);
        }

        /// <summary>
        /// Perform a calibration for small diameter hozzles (less than 0.8mm) from values in calibration settings
        /// </summary>
        /// <param name="toolHead">optional parameter specifying toolhead, defaults to current</param>
        /// <returns>triplet tuple of the center tip coordinate of the calibration button</returns>
        public (double, double, double) ToolHeadSmallAutoCalibration(int toolHead = -1)
        {
            int useToolHead = toolHead < 0 ? ActiveToolHeadId : toolHead;

            double startX;
            double startY;
            double startZ;

            if (toolHead == 0)
            {
                startX = CalibrationParameters.T0StartX;
                startY = CalibrationParameters.T0StartY;
                startZ = CalibrationParameters.T0StartZ;
            }
            else
            {
                startX = CalibrationParameters.T1StartX;
                startY = CalibrationParameters.T1StartY;
                startZ = CalibrationParameters.T1StartZ;
            }

            double coarseInc = CalibrationParameters.CoarseIncrementSmall;
            double fineInc = CalibrationParameters.FineIncrementSmall;

            int coarseN = CalibrationParameters.CoastGridNSmall;
            int fineN = CalibrationParameters.FineGridNSmall;

            double minZ = CalibrationParameters.minZ;
            double refTemp = CalibrationParameters.refTemp;

            return ToolHeadSmallAutoCalibration((startX, startY, startZ), (coarseInc, fineInc), (coarseN, fineN),
                refTemp, minZ, toolHead);
        }

        /// <summary>
        /// Perform a calibration using a flat calibration sensor deriving the Y value from a single X measurement
        /// </summary>
        /// <param name="toolHead">optional parameter specifying toolhead, defaults to current</param>
        /// <returns>triplet tuple of the center tip coordinate of the calibration button</returns>
        public (double, double, double) ToolHeadFlatAutoCalibrationDeriveY(int toolHead = -1)
        {
            int useToolHead = toolHead < 0 ? ActiveToolHeadId : toolHead;

            double startX;
            double startY;
            double startZ;

            if (toolHead == 0)
            {
                startX = CalibrationParameters.T0StartX;
                startY = CalibrationParameters.T0StartY;
                startZ = CalibrationParameters.T0StartZ;
            }
            else
            {
                startX = CalibrationParameters.T1StartX;
                startY = CalibrationParameters.T1StartY;
                startZ = CalibrationParameters.T1StartZ;
            }

            double inc = CalibrationParameters.FlatIncrement;
            int n = CalibrationParameters.FlatN;

            double minZ = CalibrationParameters.minZ;
            double refTemp = CalibrationParameters.refTemp;

            return ToolHeadFlatAutoCalibrationDeriveY((startX, startY, startZ), inc, n, refTemp, minZ, toolHead);
        }

        /// <summary>
        /// Perform a calibration using a flat calibration sensor
        /// </summary>
        /// <param name="toolHead">optional parameter specifying toolhead, defaults to current</param>
        /// <returns>triplet tuple of the center tip coordinate of the calibration button</returns>
        public (double, double, double) ToolHeadFlatAutoCalibration(int toolHead = -1)
        {
            int useToolHead = toolHead < 0 ? ActiveToolHeadId : toolHead;

            double startX;
            double startY;
            double startZ;

            if (toolHead == 0)
            {
                startX = CalibrationParameters.T0StartX;
                startY = CalibrationParameters.T0StartY;
                startZ = CalibrationParameters.T0StartZ;
            }
            else
            {
                startX = CalibrationParameters.T1StartX;
                startY = CalibrationParameters.T1StartY;
                startZ = CalibrationParameters.T1StartZ;
            }

            double inc = CalibrationParameters.FlatIncrement;
            int n = CalibrationParameters.FlatN;

            double minZ = CalibrationParameters.minZ;
            double sensorDiameter = CalibrationParameters.FlatButtonDiameter;

            return ToolHeadFlatAutoCalibration((startX, startY, startZ), inc, n, sensorDiameter, minZ, toolHead);
        }

        /// <summary>
        /// Get the row, column, and value of the max sample in GridPointResult
        /// </summary>
        /// <param name="data">result of a grid probe</param>
        /// <param name="UseMean">instead of true max, take a mean of the rows and columns and use the intersection of the maxes</param>
        /// <returns>(row, column, max sample value)</returns>
        private (int, int, double) MaxPoint(GridProbeResult data, bool UseMean = false)
        {
            double maxSample = data.ProbeMatrix.AsColumnMajorArray().Max();
            if (UseMean)
            {
                MathNet.Numerics.LinearAlgebra.Vector<double> rowMeanV = CalibrationMath.rowMean(data.ProbeMatrix);
                MathNet.Numerics.LinearAlgebra.Vector<double> colMeanV = CalibrationMath.colMean(data.ProbeMatrix);

                double maxRowMean = rowMeanV.AsArray().Max();
                int maxRowMeanPos = Array.IndexOf(rowMeanV.AsArray(), maxRowMean);
                double maxColMean = colMeanV.AsArray().Max();
                int maxColMeanPos = Array.IndexOf(colMeanV.AsArray(), maxColMean);

                return (maxRowMeanPos, maxColMeanPos, maxSample);
            }
            else
            {
                int samplePos = Array.IndexOf(data.ProbeMatrix.Storage.AsColumnMajorArray(), maxSample);
                (int r, int c) = (samplePos % data.ProbeMatrix.RowCount, samplePos / data.ProbeMatrix.ColumnCount);

                return (r, c, maxSample);
            }
        }

        /// <summary>
        /// Get the row, column, and value of the min sample in GridPointResult
        /// </summary>
        /// <param name="data"></param>
        /// <returns>(row, column, min sample value)</returns>
        private (int, int, double) MinPoint(GridProbeResult data)
        {
            MathNet.Numerics.LinearAlgebra.Vector<double> rowMeanV = CalibrationMath.rowMean(data.ProbeMatrix);
            MathNet.Numerics.LinearAlgebra.Vector<double> colMeanV = CalibrationMath.colMean(data.ProbeMatrix);

            double minSample = data.ProbeMatrix.AsColumnMajorArray().Min();
            int samplePos = Array.IndexOf(data.ProbeMatrix.Storage.AsColumnMajorArray(), minSample);
            (int r, int c) = (samplePos % data.ProbeMatrix.RowCount, samplePos / data.ProbeMatrix.ColumnCount);

            return (r, c, minSample);
        }

        /// <summary>
        /// Perform a calibration for hozzles with diameters greater than equal to 0.8mm from values in calibration settings
        /// </summary>
        /// <param name="startCord">triplet tuple for starting point coordinate</param>
        /// <param name="increments">pair tuple for coarse and fine probe distance increments</param>
        /// <param name="nxn">pair of values for square grid length in the coarse and fine stages</param>
        /// <param name="refTemp">temperature to set hozzle to during calibration</param>
        /// <param name="minZ">optional parameter specifying the minimum Z height to probe to</param>
        /// <param name="toolHead">optional parameter specifying toolhead, defaults to current</param>
        /// <returns>triplet tuple of the center tip coordinate of the calibration button</returns>
        public (double, double, double) ToolHeadAutoCalibration((double, double, double) startCord,
            (double, double) increments, (int, int) nxn, double refTemp, double minZ = -1, int toolHead = -1)
        {
            (double startX, double startY, double startZ) = startCord;
            (double coarseInc, double fineInc) = increments;
            (int coarseN, int fineN) = nxn;

            double minSample, maxSample;
            int r, c;
            double minX, minY, maxX, maxY;

            AgitoToolhead currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            _totalCalibrationStages = 3;

            // T0 Coarse Probe
            _currentCalibrationStage = 0;

            GridProbeResult coarseResult = GridProbe((startX, startY, startZ), (coarseInc, coarseInc), (coarseN, coarseN), 1, minZ, toolHead, true, "LC");
            if (!_mreCalibration.WaitOne(100))
                return (-1, -1, -1);

            (r, c, maxSample) = MaxPoint(coarseResult, true); // for initial max use mean to account for noise
            (maxX, maxY) = (startX + coarseInc * c, startY + coarseInc * r);

            Console.WriteLine("Result Matrix");
            Console.WriteLine($"{coarseResult.ProbeMatrix.ToMatrixString()}");
            Console.WriteLine($"Maximum: {maxX} {maxY} {maxSample}");

            // T0 Fine Probe
            _currentCalibrationStage = 1;

            // calculate new probe point from prior results
            startX = maxX - fineInc * ((fineN - 1) / 2.0);
            startY = maxY - fineInc * ((fineN - 1) / 2.0);

            GridProbeResult fineResult = GridProbe((startX, startY, startZ), (fineInc, fineInc), (fineN, fineN), 1, minZ, toolHead, true, "LF");
            if (!_mreCalibration.WaitOne(100))
                return (-1, -1, -1);

            (r, c, minSample) = MinPoint(fineResult);
            (minX, minY) = (startX + fineInc * c, startY + fineInc * r);

            Console.WriteLine("Result Matrix");
            Console.WriteLine($"{fineResult.ProbeMatrix.ToMatrixString()}");
            Console.WriteLine($"Minimum: {minX} {minY} {minSample}");

            // T0 Validation Probe
            _currentCalibrationStage = 2;

            // calculate new probe point from prior results
            startX = minX - fineInc * ((fineN - 1) / 2.0);
            startY = minY - fineInc * ((fineN - 1) / 2.0);

            GridProbeResult validationResult = GridProbe((startX, startY, startZ), (fineInc, fineInc), (fineN, fineN), 1, minZ, toolHead, true, "LV");
            if (!_mreCalibration.WaitOne(100))
                return (-1, -1, -1);

            (r, c, minSample) = MinPoint(validationResult);
            (_, _, maxSample) = MaxPoint(validationResult); // update max for z offset
            (minX, minY) = (startX + fineInc * c, startY + fineInc * r);

            Console.WriteLine("Result Matrix");
            Console.WriteLine($"{validationResult.ProbeMatrix.ToMatrixString()}");
            Console.WriteLine($"Minimum: {minX} {minY} {minSample}");

            // Move Everything Back

            currentToolhead.Z.MoveAbsolute(CalibrationParameters.SafeDistance, CalibrationParameters.RoutineZSpeed);

            while (currentToolhead._z.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return (-1, -1, -1);
            }

            currentToolhead.X.MoveAbsolute(currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.X], CalibrationParameters.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y], CalibrationParameters.RoutineXYSpeed);

            while (currentToolhead.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return (-1, -1, -1);
            }

            return (minX, minY, maxSample);
        }

        /// <summary>
        /// Perform a calibration for small diameter hozzles (less than 0.8mm)
        /// </summary>
        /// <param name="startCord">triplet tuple for starting point coordinate</param>
        /// <param name="increments">pair tuple for coarse and fine probe distance increments</param>
        /// <param name="nxn">pair of values for square grid length in the coarse and fine stages</param>
        /// <param name="refTemp">temperature to set hozzle to during calibration</param>
        /// <param name="minZ">optional parameter specifying the minimum Z height to probe to</param>
        /// <param name="toolHead">optional parameter specifying toolhead, defaults to current</param>
        /// <returns>triplet tuple of the center tip coordinate of the calibration button</returns>
        public (double, double, double) ToolHeadSmallAutoCalibration((double, double, double) startCord,
            (double, double) increments, (int, int) nxn, double refTemp, double minZ = -1, int toolHead = -1)
        {
            (double startX, double startY, double startZ) = startCord;
            (double coarseInc, double fineInc) = increments;
            (int coarseN, int fineN) = nxn;

            double maxSample;
            int r, c;
            double maxX, maxY;

            AgitoToolhead currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            _totalCalibrationStages = 2;

            // T0 Coarse Probe
            _currentCalibrationStage = 0;

            GridProbeResult coarseResult = GridProbe((startX, startY, startZ), (coarseInc, coarseInc), (coarseN, coarseN), 1, minZ, toolHead, true, "SC");
            if (!_mreCalibration.WaitOne(100))
                return (-1, -1, -1);

            (r, c, maxSample) = MaxPoint(coarseResult);
            (maxX, maxY) = (startX + coarseInc * c, startY + coarseInc * r);

            Console.WriteLine("Result Matrix");
            Console.WriteLine($"{coarseResult.ProbeMatrix.ToMatrixString()}");
            Console.WriteLine($"Maximum: {maxX} {maxY} {maxSample}");

            // T0 Fine Probe
            _currentCalibrationStage = 1;

            // calculate new probe point from prior results
            startX = maxX - fineInc * ((fineN - 1) / 2.0);
            startY = maxY - fineInc * ((fineN - 1) / 2.0);

            GridProbeResult fineResult = GridProbe((startX, startY, startZ), (fineInc, fineInc), (fineN, fineN), 1, minZ, toolHead, true, "SF");
            if (!_mreCalibration.WaitOne(100))
                return (-1, -1, -1);

            (r, c, maxSample) = MaxPoint(fineResult);
            (maxX, maxY) = (startX + fineInc * c, startY + fineInc * r);
            (double bcx, double bcy) = CalibrationMath.FindBarycenter(fineResult.ProbeList, 0.2);

            Console.WriteLine("Result Matrix");
            Console.WriteLine($"{fineResult.ProbeMatrix.ToMatrixString()}");
            Console.WriteLine($"Maximum: {maxX} {maxY} {maxSample}");
            Console.WriteLine($"Barycenter: {bcx} {bcy}");

            // Move Everything Back

            currentToolhead.Z.MoveAbsolute(CalibrationParameters.SafeDistance, CalibrationParameters.RoutineZSpeed);

            while (currentToolhead._z.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return (-1, -1, -1);
            }

            currentToolhead.X.MoveAbsolute(currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.X], CalibrationParameters.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y], CalibrationParameters.RoutineXYSpeed);

            while (currentToolhead.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return (-1, -1, -1);
            }

            return (bcx, bcy, maxSample);
        }

        /// <summary>
        /// Perform a calibration using a flat calibration sensor
        /// </summary>
        /// <param name="startCord">triplet tuple for starting point coordinate (center button)</param>
        /// <param name="increment">distance between probes</param>
        /// <param name="n">number of points to probe</param>
        /// <param name="sensorDiameter">temperature to set hozzle to during calibration</param>
        /// <param name="minZ">optional parameter specifying the minimum Z height to probe to</param>
        /// <param name="toolHead">optional parameter specifying toolhead, defaults to current</param>
        /// <returns>triplet tuple of the center tip coordinate of the calibration button</returns>
        public (double, double, double) ToolHeadFlatAutoCalibration((double, double, double) startCord,
            double increment, int n, double sensorDiameter, double minZ = -1, int toolHead = -1)
        {
            (double startX, double startY, double startZ) = startCord;

            AgitoToolhead currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            _totalCalibrationStages = 2;

            currentToolhead.X.MoveAbsolute(startX, CalibrationParameters.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(startY, CalibrationParameters.RoutineXYSpeed);

            // Wait for move
            while (currentToolhead.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return (-1, -1, -1);
            }

            currentToolhead.Z.MoveAbsolute(10, CalibrationParameters.RoutineZSpeed);

            while (currentToolhead._z.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return (-1, -1, -1);
            }

            CalibrationMinZ = 0;

            StartCalibrationTouchRoutine();
            Console.Write("Finding StartZ");

            // Wait for routine
            while (!IsCalibrationTouchActive)
            {
                if (!_mreCalibration.WaitOne(100))
                    return (-1, -1, -1);
            }

            while (currentToolhead._z.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return (-1, -1, -1);
            }

            currentToolhead.Z.MoveAbsolute(10, CalibrationParameters.RoutineZSpeed);

            while (currentToolhead._z.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return (-1, -1, -1);
            }

            Console.WriteLine("Done");

            double sample = GetCalibrationTouchSample();
            TriggerSourceType source = GetCalibrationTouchSource();
            double newStartZ = startZ;

            if (source.HasFlag(TriggerSourceType.SOURCE_CALIBRATION))
            {
                newStartZ = Math.Round(sample + 0.5, 1);

                Console.WriteLine($"Hit Cal Button: Old StartZ: {startZ} New StartZ {newStartZ}");

                startZ = newStartZ;
            }
            else
            {
                newStartZ = Math.Round(sample + currentToolhead.TriggerDistance + 1.1, 1);

                Console.WriteLine($"Hit {source}: Old StartZ: {startZ} New StartZ {newStartZ}");

                startZ = newStartZ;
            }

            // X linear probe
            _currentCalibrationStage = 0;

            List<(double, double, double, TriggerSourceType)> xResult = GridProbe((startX - sensorDiameter, startY, startZ), (increment, 0), (n, 1), 1, minZ, toolHead, true, "X").ProbeList;
            if (!_mreCalibration.WaitOne(100))
                return (-1, -1, -1);

            // Y linear probe
            _currentCalibrationStage = 1;

            List<(double, double, double, TriggerSourceType)> yResult = GridProbe((startX, startY - sensorDiameter, startZ), (0, increment), (1, n), 1, minZ, toolHead, true, "Y").ProbeList;
            if (!_mreCalibration.WaitOne(100))
                return (-1, -1, -1);

            // calculate results

            double xMaxZ = xResult.Select(p => p.Item3).Max();
            double yMaxZ = yResult.Select(p => p.Item3).Max();
            double maxSample = Math.Max(xMaxZ, yMaxZ);

            double xc, yc;

            // search for edges
            List<(double, double, double, TriggerSourceType)> xButtonProbes = xResult.Where(p => p.Item4.HasFlag(TriggerSourceType.SOURCE_CALIBRATION)).ToList();
            List<(double, double, double, TriggerSourceType)> yButtonProbes = yResult.Where(p => p.Item4.HasFlag(TriggerSourceType.SOURCE_CALIBRATION)).ToList();

            if (xButtonProbes.Count >= 2 && yButtonProbes.Count >= 2)
            {
                double xWidth = xButtonProbes.Select(p => p.Item1).Max() - xButtonProbes.Select(p => p.Item1).Min();
                xc = xButtonProbes.Select(p => p.Item1).Min() + xWidth / 2.0;

                double yWidth = yButtonProbes.Select(p => p.Item2).Max() - yButtonProbes.Select(p => p.Item2).Min();
                yc = yButtonProbes.Select(p => p.Item2).Min() + yWidth / 2.0;
            }
            else
            {
                Logger.WriteLine("Calibration Failed to find sensor edge");
                xc = double.NaN;
                yc = double.NaN;
            }

            // Move Everything Back
            currentToolhead.Z.MoveAbsolute(CalibrationParameters.SafeDistance, CalibrationParameters.RoutineZSpeed);

            while (currentToolhead._z.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return (-1, -1, -1);
            }

            currentToolhead.X.MoveAbsolute(currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.X], CalibrationParameters.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y], CalibrationParameters.RoutineXYSpeed);

            while (currentToolhead.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return (-1, -1, -1);
            }

            return (xc, yc, maxSample);
        }

        /// <summary>
        /// Perform a calibration using a flat calibration sensor deriving the Y value from a single X measurement
        /// </summary>
        /// <param name="startCord">triplet tuple for starting point coordinate (left to button)</param>
        /// <param name="increment">distance between probes</param>
        /// <param name="n">number of points to probe</param>
        /// <param name="refTemp">temperature to set hozzle to during calibration</param>
        /// <param name="minZ">optional parameter specifying the minimum Z height to probe to</param>
        /// <param name="toolHead">optional parameter specifying toolhead, defaults to current</param>
        /// <returns>triplet tuple of the center tip coordinate of the calibration button</returns>
        public (double, double, double) ToolHeadFlatAutoCalibrationDeriveY((double, double, double) startCord,
            double increment, int n, double refTemp, double minZ = -1, int toolHead = -1)
        {
            (double startX, double startY, double startZ) = startCord;

            AgitoToolhead currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            _totalCalibrationStages = 2;

            // X linear probe
            _currentCalibrationStage = 0;

            List<(double, double, double, TriggerSourceType)> xResult = GridProbe((startX, startY - 0.25, startZ), (increment, 0), (n, 1), 1, minZ, toolHead, true, "X").ProbeList;
            if (!_mreCalibration.WaitOne(100))
                return (-1, -1, -1);

            // calculate results
            _currentCalibrationStage = 1;

            double sensorDiameter = CalibrationParameters.FlatButtonDiameter;
            double hozzleTipDiameter = CalibrationParameters.HozzleTipDiameter;
            double psuedoDiameter = sensorDiameter + hozzleTipDiameter;
            double psuedoRadius = psuedoDiameter / 2.0;
            double diffCutoff = 0.15;

            double xMaxZ = xResult.Select(p => p.Item3).Max();

            int risingIdx = -1;
            int fallingIdx = -1;
            double prev = xResult.First().Item3;
            for (int i = 0; i < xResult.Count; i++)
            {
                double current = xResult[i].Item3;

                // rising edge
                if ((current - prev) > diffCutoff && risingIdx == -1)
                {
                    risingIdx = i - 1;
                }

                // falling edge
                if ((prev - current) > diffCutoff && fallingIdx == -1)
                {
                    fallingIdx = i;
                }

                prev = current;
            }

            double xWidth = xResult[fallingIdx].Item1 - xResult[risingIdx].Item1;
            double xc = xResult[risingIdx].Item1 + xWidth / 2.0;
            double yc = startY + Math.Sqrt(Math.Pow(psuedoRadius, 2) - Math.Pow(xWidth / 2, 2));

            double maxSample = xMaxZ;

            // Move Everything Back

            currentToolhead.Z.MoveAbsolute(CalibrationParameters.SafeDistance, CalibrationParameters.RoutineZSpeed);

            while (currentToolhead._z.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return (-1, -1, -1);
            }

            currentToolhead.X.MoveAbsolute(currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.X], CalibrationParameters.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(currentToolhead.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y], CalibrationParameters.RoutineXYSpeed);

            while (currentToolhead.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return (-1, -1, -1);
            }

            return (xc, yc, maxSample);
        }

        /// <summary>
        /// Perform total machine hozzle calibration and return offsets
        /// </summary>
        /// <returns>(x, y,z) offsets</returns>
        public (double, double, double) OffsetsAutoCalibrationRoutine()
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Auto Cal Routine";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return (-1, -1, -1);
            }

            _mreCalibration.Set();
            try
            {
                // Load X starts for limits
                double startX0 = CalibrationParameters.T0StartX;
                double startX1 = CalibrationParameters.T0StartX;

                double xT0, yT0, zT0;
                double xT1, yT1, zT1;

                // time calibration routine
                Stopwatch sw = new Stopwatch();
                sw.Start();

                resultsDir = $"offcal{DateTime.Now:yyyy-MM-dd_HH-mm}";

                _totalHeadsCalibrating = 2;
                _currentProbeSample = 0;
                _currentCalibrationStage = 0;
                _currentHeadCalibrating = 0;
                OnRaiseCalibrationProgressUpdate();

                // Move Everything Back

                Console.WriteLine("Moving Z Down");
                Z1.MoveAbsolute(CalibrationParameters.SafeDistance, CalibrationParameters.RoutineZSpeed);

                while (Z1.IsInMotion)
                {
                    if (!_mreCalibration.WaitOne(100))
                        return (-1, -1, -1);
                }

                Console.WriteLine("Parking Heads");
                foreach (AgitoToolhead t in _toolHeads)
                {
                    t.X.MoveAbsolute(t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.X], CalibrationParameters.RoutineXYSpeed);
                    t.Y.MoveAbsolute(t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y], CalibrationParameters.RoutineXYSpeed);
                }

                while (_toolHeads.All(t => t.IsInMotion))
                {
                    if (!_mreCalibration.WaitOne(100))
                        return (-1, -1, -1);
                }

                Console.WriteLine("Heating T0");

                // heat hozzle to reference temp to account for thermal expansion
                _toolHeads[0]._heater.SetTemp(CalibrationParameters.refTemp);
                _toolHeads[0]._heater.Enable();
                _toolHeads[0]._extruder.Disable();

                // wait for hozzle heat up or cool down
                while (Math.Abs(_toolHeads[0].Heater.GetTemp() - _toolHeads[0]._heater.GetSetPoint()) > 10.0)
                {
                    if (!_mreCalibration.WaitOne(100))
                        return (-1, -1, -1);
                }

                Console.WriteLine("Setting Position Limits");
                // setup limits to allow free movement to button
                T0._x.SetPositionLimits(T0._x.MinPositionLimit, startX0 + 50);

                Console.WriteLine("Calibrating T0");
                switch (CalibrationParameters.T0CalibrationMethod)
                {
                    case CalibrationType.SmallToolhead:
                        (xT0, yT0, zT0) = ToolHeadSmallAutoCalibration(0);
                        break;
                    case CalibrationType.LargeToolhead:
                        (xT0, yT0, zT0) = ToolHeadAutoCalibration(0);
                        break;
                    case CalibrationType.FlatSensor:
                        (xT0, yT0, zT0) = ToolHeadFlatAutoCalibration(0);
                        break;
                    case CalibrationType.FlatSensorCalcY:
                        (xT0, yT0, zT0) = ToolHeadFlatAutoCalibrationDeriveY(0);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                Console.WriteLine($"Done Calibrating T0 {xT0} {yT0} {zT0}");

                if ((!double.IsNaN(xT0) && !double.IsNaN(yT0) && !double.IsNaN(zT0)) && (xT0 != -1 && yT0 != -1 && zT0 != -1))
                {
                    double T0TriggerDistance = TriggerDistanceCalibration((xT0, yT0, zT0 + 1), minZ: 2, toolHead: 0);
                    if (T0TriggerDistance > 0 && !double.IsNaN(T0TriggerDistance))
                    {
                        Logger.WriteLine($"Saving T0 Trigger Distance {T0TriggerDistance:F3}");
                        _toolHeads[0].TriggerDistance = T0TriggerDistance;
                        SaveTriggerDistance(0, T0TriggerDistance);
                    }

                    SaveStartingCenter(0, (xT0, yT0, zT0));
                }

                _toolHeads[0]._heater.Disable();

                Console.WriteLine("Setting Position Limits 2");
                // restore limits
                SetDefaultLimits();

                if (!_mreCalibration.WaitOne(100))
                {
                    Logger.WriteLine("Aborting");
                    return (-1, -1, -1);
                }

                Console.WriteLine("Setting Position Limits 3");
                // setup limits to allow free movement to button
                _toolHeads[1]._x.SetPositionLimits(startX1 - 50, _toolHeads[1]._x.MaxPositionLimit);

                _currentHeadCalibrating = 1;

                Console.WriteLine("Heating T1");

                // heat hozzle to reference temp to account for thermal expansion
                _toolHeads[1]._heater.SetTemp(CalibrationParameters.refTemp1);
                _toolHeads[1]._heater.Enable();
                _toolHeads[1]._extruder.Disable();

                // wait for hozzle heat up or cool down
                while (Math.Abs(_toolHeads[1].Heater.GetTemp() - _toolHeads[1]._heater.GetSetPoint()) > 10.0)
                {
                    if (!_mreCalibration.WaitOne(100))
                        return (-1, -1, -1);
                }

                Console.WriteLine("Calibrating T1");

                switch (CalibrationParameters.T1CalibrationMethod)
                {
                    case CalibrationType.SmallToolhead:
                        (xT1, yT1, zT1) = ToolHeadSmallAutoCalibration(1);
                        break;
                    case CalibrationType.LargeToolhead:
                        (xT1, yT1, zT1) = ToolHeadAutoCalibration(1);
                        break;
                    case CalibrationType.FlatSensor:
                        (xT1, yT1, zT1) = ToolHeadFlatAutoCalibration(1);
                        break;
                    case CalibrationType.FlatSensorCalcY:
                        (xT1, yT1, zT1) = ToolHeadFlatAutoCalibrationDeriveY(1);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                if ((!double.IsNaN(xT1) && !double.IsNaN(yT1) && !double.IsNaN(zT1)) && (xT1 != -1 && yT1 != -1 && zT1 != -1))
                {
                    double T1TriggerDistance = TriggerDistanceCalibration((xT1, yT1, zT1 + 1), minZ: 2, toolHead: 1);
                    if (T1TriggerDistance > 0 && !double.IsNaN(T1TriggerDistance))
                    {
                        Logger.WriteLine($"Saving T1 Trigger Distance {T1TriggerDistance:F3}");
                        _toolHeads[0].TriggerDistance = T1TriggerDistance;
                        SaveTriggerDistance(1, T1TriggerDistance);
                    }

                    SaveStartingCenter(1, (xT1, yT1, zT1));
                }

                _toolHeads[1]._heater.Disable();

                // restore limits
                SetDefaultLimits();

                if (!_mreCalibration.WaitOne(100))
                {
                    Logger.WriteLine("Aborting");
                    return (-1, -1, -1);
                }

                sw.Stop();

                // print info
                Console.WriteLine("Centers:");
                Console.WriteLine($"T0: {xT0:F3} {yT0:F3} {zT0:F3}");
                Console.WriteLine($"T1: {xT1:F3} {yT1:F3} {zT1:F3}");
                Console.WriteLine("Offsets (T1 - T0):");
                Console.WriteLine($"x: {xT1 - xT0}");
                Console.WriteLine($"y: {yT1 - yT0}");
                Console.WriteLine($"z: {zT1 - zT0}");
                Console.WriteLine($"Time to calibrate: {sw.Elapsed:g}");

                resultsDir = "";

                // return offsets
                // TODO: skolaut: save offsets into config file once we have a user flow determined
                return (xT1 - xT0, yT1 - yT0, zT1 - zT0);
            }
            catch (Exception ex)
            {
                Logger.WriteLine($"{ex}");
                Logger.WriteLine("Error");
                return (-1, -1, -1);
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

        /// <summary>
        /// Reloads the CalibrationParameters settings from JSON file
        /// </summary>
        public void ReloadCalibrationConfig()
        {
            CalibrationParameters = JsonConvert.DeserializeObject<CalibrationParametersType>(File.ReadAllText($"{configFilePath}{HSEFileNames.CALIBRATION_PARAMS}"));
        }

        /// <summary>
        /// Reloads the MachineParameters settings from JSON file
        /// </summary>
        public void ReloadBedParameters()
        {
            BedParameters = JsonConvert.DeserializeObject<BedParametersType>(File.ReadAllText($"{configFilePath}{HSEFileNames.BED_PARAMS}"));
            SyncBedParameters = JsonConvert.DeserializeObject<SyncBedParametersType>(File.ReadAllText($"{featuresPath}{HSEFileNames.SYNC_BED_PARAMS}"));
        }

        /// <summary>
        /// Reloads T1 offsets from Agito/T1.json
        /// </summary>
        public void ReloadOffsets()
        {
            ToolHeadParametersType toolHeadConfig = ConfigurationFileManager.LoadConfigurationFile<ToolHeadParametersType>($"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.TOOLHEAD_1}");
            _toolHeads[1].Offsets = toolHeadConfig.Offsets;
        }

        /// <summary>
        /// Save the offsets found by the offset calibration routine
        /// </summary>
        /// <param name="offsets"></param>
        public void SaveOffsets((double, double, double) offsets)
        {
            // serialize JSON directly to a file
            string configPath = $"{configFilePath}{HSEFilePaths.AGITO_FOLDER}{HSEFileNames.TOOLHEAD_1}";

            ToolHeadParametersType toolHeadConfig = ConfigurationFileManager.LoadConfigurationFile<ToolHeadParametersType>(configPath);

            toolHeadConfig.Offsets = new double[] { offsets.Item1, offsets.Item2, offsets.Item3, toolHeadConfig.Offsets[3] }; ;

            File.WriteAllText(configPath, JsonConvert.SerializeObject(toolHeadConfig, Formatting.Indented));
        }

        /// <summary>
        /// Save the center found by the offset calibration routine
        /// </summary>
        /// <param name="toolhead"></param>
        /// <param name="center"></param>
        public void SaveStartingCenter(int toolhead, (double, double, double) center)
        {
            // serialize JSON directly to a file
            string configPath = $"{configFilePath}{HSEFileNames.CALIBRATION_PARAMS}";

            CalibrationParametersType calibrationConfig = ConfigurationFileManager.LoadConfigurationFile<CalibrationParametersType>(configPath);

            switch (toolhead)
            {
                case 0:
                    calibrationConfig.T0StartX = center.Item1;
                    calibrationConfig.T0StartY = center.Item2;
                    calibrationConfig.T0StartZ = center.Item3;
                    break;
                case 1:
                    calibrationConfig.T1StartX = center.Item1;
                    calibrationConfig.T1StartY = center.Item2;
                    calibrationConfig.T1StartZ = center.Item3;
                    break;
                default:
                    break;
            }

            File.WriteAllText(configPath, JsonConvert.SerializeObject(calibrationConfig, Formatting.Indented));
        }

        /// <summary>
        /// Save the trigger distance found by the trigger distance calibration routine
        /// </summary>
        /// <param name="toolhead"></param>
        /// <param name="triggerDistance"></param>
        public void SaveTriggerDistance(int toolhead, double triggerDistance)
        {
            string configPath = $"{configFilePath}{HSEFilePaths.AGITO_FOLDER}T{toolhead}.json";

            ToolHeadParametersType toolHeadParameters = ConfigurationFileManager.LoadConfigurationFile<ToolHeadParametersType>(configPath);

            Console.WriteLine(configPath);

            toolHeadParameters.TriggerDistance = triggerDistance;

            File.WriteAllText(configPath, JsonConvert.SerializeObject(toolHeadParameters, Formatting.Indented));
        }

        /// <summary>
        ///
        /// </summary>
        public double TriggerDistanceCalibration((double, double, double) startCord, double minZ = -1, int toolHead = -1)
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Trigger Distance Calibration";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return 0;
            }

            _mreCalibration.Set();

            (double startX, double startY, double startZ) = startCord;

            CalibrationMinZ = startZ - minZ;

            AgitoToolhead currentToolhead = toolHead < 0 ? _currentToolhead : _toolHeads[toolHead];

            if (currentToolhead.ID == HSE_ToolHeadID.T0)
            {
                currentToolhead._x.SetPositionLimits(currentToolhead._x.MinPositionLimit, startX + 50);
            }
            else
            {
                currentToolhead._x.SetPositionLimits(startX - 50, currentToolhead._x.MaxPositionLimit);
            }

            // Move Everything to park
            Console.WriteLine($"Moving Z Down by {CalibrationParameters.SafeDistance:F2}");
            Z1.MoveRelative(Directions.POSITIVE, CalibrationParameters.SafeDistance, CalibrationParameters.RoutineZSpeed);

            while (Z1.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return double.NaN;
            }

            Console.WriteLine("Parking Heads");
            foreach (AgitoToolhead t in _toolHeads)
            {
                t.X.MoveAbsolute(t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.X], CalibrationParameters.RoutineXYSpeed);
                t.Y.MoveAbsolute(t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y], CalibrationParameters.RoutineXYSpeed);
            }

            while (_toolHeads.Any(t => t.IsInMotion))
            {
                if (!_mreCalibration.WaitOne(100))
                    return double.NaN;
            }

            Console.WriteLine($"Heating T{(int)currentToolhead.ID}");

            // heat hozzle to reference temp to account for thermal expansion
            currentToolhead._heater.SetTemp(CalibrationParameters.refTemp);
            currentToolhead._heater.Enable();

            // wait for hozzle heat up or cool down
            while (Math.Abs(currentToolhead.Heater.GetTemp() - currentToolhead._heater.GetSetPoint()) > 10.0)
            {
                if (!_mreCalibration.WaitOne(100))
                    return double.NaN;
            }

            currentToolhead.Extruder.Disable();

            Console.WriteLine($"Moving head to start {startX:F2} {startY:F2}");
            currentToolhead.X.MoveAbsolute(startX, CalibrationParameters.RoutineXYSpeed);
            currentToolhead.Y.MoveAbsolute(startY, CalibrationParameters.RoutineXYSpeed);

            while (currentToolhead.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return double.NaN;
            }

            Console.WriteLine($"Moving Z to start {startZ:F3}");
            Z1.MoveAbsolute(startZ, CalibrationParameters.RoutineZSpeed);

            while (Z1.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return double.NaN;
            }

            // Start cal routine
            Console.WriteLine("Start Cal Probe");
            StartCalibrationTouchRoutine();
            Console.Write("Probing");

            // Wait for routine
            while (!IsCalibrationTouchActive)
            {
                if (!_mreCalibration.WaitOne(100))
                    return double.NaN;
            }

            while (currentToolhead._z.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return double.NaN;
            }

            Console.WriteLine("Done");

            Thread.Sleep(50);

            double calSample = GetCalibrationTouchSample();
            var source = GetCalibrationTouchSource();

            _currentToolhead.TriggerDistance = 0;

            Console.WriteLine($"Moving Z to start {startZ:F3}");
            Z1.MoveAbsolute(startZ, CalibrationParameters.RoutineZSpeed);

            while (Z1.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return double.NaN;
            }

            // Start zprime routine
            Console.WriteLine("Start ZPrime Probe");
            StartTouchRoutine(toolHead = (int)currentToolhead.ID);
            Console.Write("Probing");

            // Wait for routine
            while (!GetIsTouchActive(toolHead))
            {
                if (!_mreCalibration.WaitOne(100))
                    return double.NaN;
            }
            
            while (currentToolhead._z.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return double.NaN;
            }

            Console.WriteLine("Done");

            Thread.Sleep(50);

            double touchSample = GetTouchSample();

            SetDefaultLimits();

            Console.WriteLine($"Moving Z to start {startZ:F3}");
            Z1.MoveAbsolute(startZ, CalibrationParameters.RoutineZSpeed);

            while (Z1.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return double.NaN;
            }

            // Move Everything to park
            Console.WriteLine($"Moving Z Down by {CalibrationParameters.SafeDistance:F2}");
            Z1.MoveRelative(Directions.POSITIVE, CalibrationParameters.SafeDistance, CalibrationParameters.RoutineZSpeed);

            while (Z1.IsInMotion)
            {
                if (!_mreCalibration.WaitOne(100))
                    return double.NaN;
            }

            Console.WriteLine("Parking Heads");
            foreach (AgitoToolhead t in _toolHeads)
            {
                t.X.MoveAbsolute(t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.X], CalibrationParameters.RoutineXYSpeed);
                t.Y.MoveAbsolute(t.ParkParameters[ParkOptions.Purge][(int)ParkArgs.Y], CalibrationParameters.RoutineXYSpeed);
            }

            while (_toolHeads.Any(t => t.IsInMotion))
            {
                if (!_mreCalibration.WaitOne(100))
                    return double.NaN;
            }

            Console.WriteLine($"Trigger Distance Calibration Done: {calSample:F3} - {touchSample:F3} = {calSample - touchSample - 0.15:F3} : {source}");

            return calSample - touchSample - 0.15;
        }

        /// <summary>
        ///
        /// </summary>
        public double TriggerDistanceCalibration(int toolHead = -1)
        {
            if (!IsSynchronized)
            {
                AbortCalibrationRoutine();

                string location = "Trigger Distance Calibration";
                string message = $"Z axis not syncronized.";
                (HAL_EventHandler as AgitoEventHandler).OnCriticalErrorEvent(new HAL_EventArgs(HSE_Events.SYNC_AXES_ERROR, location, message));
                return 0;
            }

            double startX;
            double startY;
            double startZ;

            int _toolHead = toolHead;

            if (_toolHead < 0)
                _toolHead = _currentToolhead.ID == HSE_ToolHeadID.T0 ? 0 : 1;

            if (_toolHead == 0)
            {
                startX = CalibrationParameters.T0StartX;
                startY = CalibrationParameters.T0StartY;
                startZ = CalibrationParameters.T0StartZ;
            }
            else
            {
                startX = CalibrationParameters.T1StartX;
                startY = CalibrationParameters.T1StartY;
                startZ = CalibrationParameters.T1StartZ;
            }
            return TriggerDistanceCalibration((startX, startY, startZ), CalibrationParameters.minZ, _toolHead);
        }
    }
}
