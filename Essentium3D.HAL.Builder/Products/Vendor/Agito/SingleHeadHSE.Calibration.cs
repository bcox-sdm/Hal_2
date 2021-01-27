using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Algorithms.BedLeveling;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading;
using Essentium3D.Agito.Domain;
using Essentium3D.ModelLibrary.Printer.Client;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;
using Essentium3D.ModelLibrary;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class SingleHeadHSE : IProduct
    {

        private ManualResetEvent _mreABL = new ManualResetEvent(true);
        private ManualResetEvent _mreEvent = new ManualResetEvent(true);

        public event EventHandler<double> RaiseCalibrationProgressUpdate;

        public void AbortABL()
        {
            _mreABL.Reset();
        }

        public void StartTouchRoutine()
        {
            Logger.WriteLine($"Starting Touch Routine");
            Z1.Enable();
            Controller0.SetRegister<int>(Controller0_Registers.FAST_SPEED, Z1.ConvertToCounts(MachineParameters.TouchFastSpeed));
            Controller0.SetRegister<int>(Controller0_Registers.LOW_SPEED, Z1.ConvertToCounts(MachineParameters.TouchLowSpeed));
            Controller0.SetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString(), true);
            Thread.Sleep(100); //Wait for subroutine to process
        }

        public double GetTouchSample() => Z1.ConvertToUserUnits(Controller0.GetRegister<int>(_currentToolhead.Reg_TouchSample.ToString())) + _currentToolhead.TriggerDistance;

        public void StartCalibrationTouchRoutine()
        {
            Logger.WriteLine($"Starting Touch Routine");
            Z1.Enable();
            Controller0.SetRegister<int>(Controller0_Registers.FAST_SPEED, Z1.ConvertToCounts(MachineParameters.TouchFastSpeed));
            Controller0.SetRegister<int>(Controller0_Registers.LOW_SPEED, Z1.ConvertToCounts(MachineParameters.TouchLowSpeed));
            Controller0.SetRegister<bool>(Controller0_Registers.START_TOUCH_ROUTINE_CAL, true);
            Thread.Sleep(100); //Wait for subroutine to process
        }

        public double GetCalibrationTouchSample() => Z1.ConvertToUserUnits(Controller0.GetRegister<int>(Controller0_Registers.SAMPLE_CAL));

        public TriggerSourceType GetCalibrationTouchSource() => (TriggerSourceType)(object)Controller0.GetRegister<int>(Controller0_Registers.PROBE_SOURCE_CAL);

        public int ABLIndex;

        public double ABLLastSample;

        public FileWatcherList<GoToPoint> ABLPoints = new FileWatcherList<GoToPoint>();

        public FileWatcherList<Iteration> ABLIterations = new FileWatcherList<Iteration>();

        /// <summary>
        /// Triggers the Auto Bed Level routine
        /// </summary>
        public virtual void StartABL()
        {
            IsABLActive = true;
            ActiveToolHead = 0;
            _mreABL.Set();
            X0.Enable();
            Y0.Enable();
            Z1.Enable();
            E0.Disable();

            // Notify HMI to update view
            ABLIterations = new FileWatcherList<Iteration>() { Edited = true };
            ABLPoints.Edited = true;

            this.SetHeaterTemp(UserParameters.StanbyTemp_H0);

            List<Vector3> points = new List<Vector3>();

            string fp = BedFindParameters.BedLevelPointsFilePath;

            using (StreamReader inputFile = new StreamReader(fp))
            {
                string header = inputFile.ReadLine();
                string line;

                while ((line = inputFile.ReadLine()) != null)
                {
                    string[] pos = line.Split('|');
                    if (pos.Length >= 3)
                        Logger.WriteLine("Auto Bed Level Points file formating issue");

                    Vector3 tempPnt = new Vector3(Convert.ToInt32(pos[0]), Convert.ToInt32(pos[1]), Convert.ToInt32(pos[2]));
                    points.Add(tempPnt);
                }
            }


            ABLPoints.Values.Clear();

            // Construct ABLPoints
            foreach (Vector3 point in points)
            {
                ABLPoints.Values.Add(
                    new GoToPoint()
                    {
                        X = (int) point.X,
                        Y = (int) point.Y,
                        Z_Safe = (int) point.Z,
                        Measure = 0,
                        Sample = false,
                        Sampling = false
                    });
            }

            //double[] error = new double[] { 1000, 1000, 1000 };
            //double error_limit = BedFindParameters.BedLevelingErrorLimit;
            bool isZPhaseChangeGTErr = true;

            int iteration = 0;

            while (_mreABL.WaitOne(1) && (iteration < BedFindParameters.MaxBedLevelingIterations) && isZPhaseChangeGTErr)//(error[0] > error_limit | error[1] > error_limit | error[2] > error_limit))
            {
                if (_mreABL.WaitOne(1) == false)
                    break;

                List<Vector3> results = new List<Vector3>();


                foreach (Vector3 point in points)
                {
                    if (_mreABL.WaitOne(1) == false)
                        break;

                    Logger.WriteLine($"Moving to Z:{point.Z}");
                    Z1.MoveAbsolute(position: point.Z, speed: BedFindParameters.BedLevelingZSpeed);
                    while (Z1.IsInMotion)
                    {
                        if (_mreABL.WaitOne(1) == false)
                            break;
                        Thread.Sleep(500);
                    }

                    Thread.Sleep(100); // Extra sleep for safety


                    Logger.WriteLine($"Moving to X:{point.X}, Y{point.Y}");
                    _currentToolhead.X.MoveAbsolute(position: point.X, speed: BedFindParameters.BedLevelingXYSpeed);
                    _currentToolhead.Y.MoveAbsolute(position: point.Y, speed: BedFindParameters.BedLevelingXYSpeed);
                    while (_currentToolhead.X.IsInMotion || _currentToolhead.Y.IsInMotion)
                    {
                        if (_mreABL.WaitOne(1) == false)
                            break;
                        Thread.Sleep(500);
                    }
                    if (_mreABL.WaitOne(1) == false)
                        break;


                    Thread.Sleep(100); // Extra sleep for safety


                    if (_currentToolhead.TouchSensor.Get())
                    {
                        Logger.WriteLine("Sensor is already pressed please check the system");
                        AbortABL();
                        break;
                    }


                    // DELETE, Logger.WriteLine($"Starting Touch Routine"); - Alexi

                    // Sets the fast and slow speeds on the controller registers.
                    StartTouchRoutine();


                    while (Controller0.GetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString()))
                    {
                        if (_mreABL.WaitOne(1) == false)
                            break;
                        Logger.WriteLine($"Sensor Value: {_currentToolhead.TouchSensor.Get()}");
                        Thread.Sleep(500);
                    }

                    if (_mreABL.WaitOne(1) == false)
                        break;

                    double sample = GetTouchSample();
                    results.Add(new Vector3(point.X, point.Y, (float)sample));

                    ABLLastSample = sample; // Why do we need this?  - Alexi
                    ABLPoints.Values[ABLIndex].Measure = sample;
                    ABLPoints.Values[ABLIndex].Sample = true;

                    // Take a look at what this is and consider moved this out of loop and got rid of modulus - Alexi
                    ABLIndex = (ABLIndex + 1) % ABLPoints.Values.Count;

                    string fpRes = BedFindParameters.BedLevelResultsFilePath; ; // How do we want to input this? String in BedFindParameters.json?

                    using (StreamWriter outputFile = new StreamWriter(fpRes, false))
                    {
                        outputFile.WriteLine("x|y|z");

                        for (int k = 0; k < ABLPoints.Values.Count; k++)
                        {
                            string xVal2S = ABLPoints.Values[k].X.ToString();
                            string yVal2S = ABLPoints.Values[k].Y.ToString();
                            string zVal2S = ABLPoints.Values[k].Measure.ToString();
                            outputFile.WriteLine(xVal2S + "|" + yVal2S + "|" + zVal2S);
                        }
                    }
                }


                Thread.Sleep(100); // Extra sleep for safety

                // - Alexi
                // Z1.MoveAbsolute(MachineParameters.BedLevelingZSafeDistance, MachineParameters.BedLevelingZSpeed); 
                Z1.MoveAbsolute(points[0].Z, BedFindParameters.BedLevelingZSpeed);

                while (Z1.IsInMotion)
                {
                    if (_mreABL.WaitOne(1) == false)
                        break;
                    Thread.Sleep(500);
                }
                if (_mreABL.WaitOne(1) == false)
                    break;

                Thread.Sleep(100); // Extra sleep for safety


                // Consider getting rid of this move back home and only do it if its the last iteration - Alexi
                double xPos = _currentToolhead.X.InitialConfiguration.HomePosition;
                double yPos = _currentToolhead.Y.InitialConfiguration.HomePosition;
                Logger.WriteLine($"Moving to X:{xPos}, Y{yPos}");
                _currentToolhead.X.MoveAbsolute(position: xPos, speed: BedFindParameters.BedLevelingXYSpeed);
                _currentToolhead.Y.MoveAbsolute(position: yPos, speed: BedFindParameters.BedLevelingXYSpeed);
                while (_currentToolhead.X.IsInMotion || _currentToolhead.Y.IsInMotion)
                {
                    if (_mreABL.WaitOne(1) == false)
                        break;
                    Thread.Sleep(500);
                }
                if (_mreABL.WaitOne(1) == false)
                    break;

                Thread.Sleep(100); // Extra sleep for safety

                Logger.WriteLine("RESULTS = ");
                int i = 0;

                //Get Error Criteria - Replaced by phase change error check below DELET - Alexi
                //foreach (Vector3 result in results)
                //{
                //    if (_mreABL.WaitOne(1) == false)
                //        break;
                //    Logger.WriteLine($"{result.Z}");
                //    error[i++] = Math.Abs(result.Z);
                //}

                if (_mreABL.WaitOne(1) == false)
                    break;

                BedLeveler bedLeveler = new BedLeveler();

                // This needs to change to be read from a config file - Alexi
                // Also needs to consider reading different parameters from different heads - Alexi
                float[] z1Crnts = BedFindParameters.z1ScrewCrdnts;
                float[] z2Crnts = BedFindParameters.z2ScrewCrdnts;
                float[] z3Crnts = BedFindParameters.z3ScrewCrdnts;
                float[] zOCrnts = BedFindParameters.h0inScrewCrdnts;
                Vector3 z1CrntsV = new Vector3(z1Crnts[0], z1Crnts[1], z1Crnts[2]);//(0, 0, 0);
                Vector3 z2CrntsV = new Vector3(z2Crnts[0], z2Crnts[1], z2Crnts[2]);//(719.2f, 902.3f, 0);
                Vector3 z3CrntsV = new Vector3(z3Crnts[0], z3Crnts[1], z3Crnts[2]);//(1438.5f, 0, 0);
                Vector3 zOCrntsV = new Vector3(zOCrnts[0], zOCrnts[1], zOCrnts[2]);//(280.9f, 59.1f, 0);

                List<Vector3> screwCrdnts = new List<Vector3>();
                screwCrdnts.Add(z1CrntsV);
                screwCrdnts.Add(z2CrntsV);
                screwCrdnts.Add(z3CrntsV);
                screwCrdnts.Add(zOCrntsV);

                //double[] z_offsets = bedLeveler.ThreePointBedLevel(results[0], results[1], results[2]); - old 3pointleveling, delete line Alexi
                double[] z_offsets = bedLeveler.NPointBedLevel(results, screwCrdnts);

                // Check if any of the calculated phase (or Z1) change is greater than error limit. 
                isZPhaseChangeGTErr = Math.Abs(z_offsets[0]) > BedFindParameters.BedLevelingErrorLimit ||
                                      Math.Abs(z_offsets[1]) > BedFindParameters.BedLevelingErrorLimit ||
                                      Math.Abs(z_offsets[2]) > BedFindParameters.BedLevelingErrorLimit;

                if (Math.Abs(z_offsets[0]) > BedFindParameters.MaxZOffsetLimit || 
                    Math.Abs(z_offsets[1]) > BedFindParameters.MaxPhaseLimit || 
                    Math.Abs(z_offsets[2]) > BedFindParameters.MaxPhaseLimit)
                {
                    Logger.WriteLine($"ABL Error: Offsets exceed limits: Z1:{z_offsets[0]:00.00}, Z2:{z_offsets[1]:00.00}, Z3:{z_offsets[2]:00.00}");
                    AbortABL();
                    break;
                }

                Logger.WriteLine($"VALUES BEFORE COMPENSATION:");
                this.ReportZOffsets();

                ApplyZOffsets(z_offsets);

                Logger.WriteLine($"VALUES AFTER COMPENSATION:");
                this.ReportZOffsets();
                Logger.WriteLine($"Z Home Changed to : {MachineParameters.ZHomePosition}");

                ABLIterations.Values.Add(new Iteration()
                {
                    Num = iteration,
                    Points = results.Select(v => (double)v.Z).ToList()
                });

                iteration += 1;
            }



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
            Logger.WriteLine($"Z2 Offset: {Z2.ConvertToUserUnits(Controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z2))}");
            Logger.WriteLine($"Z3 Offset: {Z3.ConvertToUserUnits(Controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z3))}");
        }

        public void ApplyZOffsets(double[] z_offsets)
        {
            double currentZ2offset = Z2.ConvertToUserUnits(Controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z2));
            double currentZ3offset = Z3.ConvertToUserUnits(Controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z3));

            Z1.Disable();
            Z1.SetPosition(Z1.Position + z_offsets[0]);
            Z1.Enable();
            double newZ2offset = currentZ2offset + z_offsets[1];
            double newZ3offset = currentZ3offset + z_offsets[2];
            SyncAxes_SetOffsets(newZ2offset, newZ3offset);

            //Update Machine Parameters
            MachineParameters.ZHomePosition += z_offsets[0];
            MachineParameters.PhaseZ2 += z_offsets[1];
            MachineParameters.PhaseZ3 += z_offsets[2];
            //TODO: Write to JsonFile MachineParameters
            
        }

        private double _totalProbeSamples = 1;
        private double _currentProbeSample = 0;
        private double _totalCalibrationStages = 1;
        private double _currentCalibrationStage = 0;
        private double _totalHeadsCalibrating = 1;
        private double _currentHeadCalibrating = 0;

        //public virtual void Planarization((double, double, double) startCord,
        //    (double, double) increments, (int, int) nxn, int nSamples = 1, double minZ = -1, int toolHead = 0)
        public virtual void Planarization(int toolHead = 0)
        {

            GridProbeInputs sco = new GridProbeInputs(); // Do you want to change to inputing a class into GridPoints? you ALREAD HAVE IT IN DOMAIN NOW!!!!!!


            //(double startX, double startY, double startZ) = startCord;
            //(double xInc, double yInc) = increments;
            //(int xN, int yN) = nxn;
            
            double startX = 0;
            double startY = 0;
            double startZ = 25;

            if (toolHead == 0)
            {
                startX = BedFindParameters.T0StartX;
                startY = BedFindParameters.T0StartY;
                startZ = BedFindParameters.T0StartZ;
            }
            else if(toolHead == 1)
            {
                startX = BedFindParameters.T1StartX;
                startY = BedFindParameters.T1StartY;
                startZ = BedFindParameters.T1StartZ;
            }

            double minZ = BedFindParameters.minZ;

            double xInc = BedFindParameters.IncrementX;
            double yInc = BedFindParameters.IncrementY;

            int xN = BedFindParameters.GridN[0];
            int yN = BedFindParameters.GridN[1];


            ToolHead currentToolhead = ToolHeads[ActiveToolHead];

            currentToolhead.Z.MoveAbsolute(BedFindParameters.BedLevelingZSafeDistance, BedFindParameters.BedLevelingZSpeed);

            GridProbeResult gpResults = GridProbe((startX, startY, startZ), (xInc, yInc), (xN, yN), 1, minZ, toolHead, false,"",true);

            string fp = BedFindParameters.BedPlaneResultsFilePath; ;

            using (StreamWriter outputFile = new StreamWriter(fp, false))
            {
                outputFile.WriteLine("x|y|z");
                double xVal = startX;
                double yVal = startY;

                for (int i = 0; i < gpResults.ProbeMatrix.ColumnCount; i++)
                {
                    yVal = startY;
                    for (int j = 0; j < gpResults.ProbeMatrix.RowCount; j++)
                    {
                        string xVal2S = xVal.ToString();
                        string yVal2S = yVal.ToString();
                        string zVal2S = gpResults.ProbeMatrix[j, i].ToString();
                        outputFile.WriteLine(xVal2S + "|" + yVal2S + "|" + zVal2S);

                        yVal += yInc;
                    }
                    xVal += xInc;
                }
            }

            //Still need to write the matrix of Z points to the controller some how. 
        }

        //public GridProbeResult GridProbe(GridProbeInputs gpInputs)
        public GridProbeResult GridProbe((double, double, double) startCord,
            (double, double) increments, (int, int) nxn, int nSamples = 1, double minZ = -1, int toolHead = -1,
            bool dumpToCsv = false, string filenamePrefix = "", bool inPlanarization = false)
        {
            (double startX, double startY, double startZ) = startCord;
            (double incX, double incY) = increments;
            (int numX, int numY) = nxn;

            List<(double, double, double)> rawSamples = new List<(double, double, double)>();
            List<(double, double, double)> avgSamples = new List<(double, double, double)>();

            Matrix<double> samples = new DenseMatrix(numY, numX);

            ToolHead currentToolhead = toolHead < 0 ? ToolHeads[ActiveToolHead] : ToolHeads[toolHead];

            _mreEvent.Set();

            // Set safe minimum z to bottom trigger
            CalibrationMinZ = minZ;

            // If not called from planarization, move away in Z
            if (!inPlanarization)
            {
                currentToolhead.Z.MoveRelative(Directions.POSITIVE, BedFindParameters.BedLevelingZSafeDistance,
                BedFindParameters.BedLevelingZSpeed);

                while (currentToolhead.Z.IsInMotion)
                {
                    if (!_mreEvent.WaitOne(100))
                        return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                }
            }

            Logger.WriteLine($"Starting At: {startX} {startY}");

            // Move to first X Y position
            currentToolhead.X.MoveAbsolute(startX, BedFindParameters.BedLevelingXYSpeed);
            currentToolhead.Y.MoveAbsolute(startY, BedFindParameters.BedLevelingXYSpeed);

            while (currentToolhead.X.IsInMotion || currentToolhead.Y.IsInMotion)
            {
                if (!_mreEvent.WaitOne(100))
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
                    currentToolhead.Z.MoveAbsolute(startZ, BedFindParameters.BedLevelingZSpeed);

                    while (currentToolhead.Z.IsInMotion)
                    {
                        if (!_mreEvent.WaitOne(100))
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                    }

                    double cumsum = 0.0;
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
                            if (!_mreEvent.WaitOne(100))
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                            //Console.Write(".");
                        }

                        while (currentToolhead.Z.IsInMotion)
                        {
                            if (!_mreEvent.WaitOne(100))
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                        }

                        Console.WriteLine("Done");

                        double sample = GetCalibrationTouchSample();

                        Logger.WriteLine($"Sample @ ({startX + incX * x:F3} {startY + incY * y:F3}): {sample:F3}");

                        // add to cumulative sum
                        cumsum += sample;

                        // add to sample list
                        rawSamples.Add((startX + incX * x, startY + incY * y, sample));

                        if (x % 2 == 0)
                        {

                            samples[y, x] = sample;
                        }
                        else
                        {
                            samples[numY - y - 1, x] = sample;
                        }

                        while (currentToolhead.Z.IsInMotion)
                        {
                            if (!_mreEvent.WaitOne(100))
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                        }

                        // Move to safe Z
                        currentToolhead.Z.MoveAbsolute(startZ, BedFindParameters.BedLevelingZSpeed);

                        while (currentToolhead.Z.IsInMotion)
                        {
                            if (!_mreEvent.WaitOne(100))
                                return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                        }
                    }

                    avgSamples.Add((currentToolhead.X.Position, currentToolhead.Y.Position, cumsum / nSamples));

                    // Don't shift on last point
                    if (y < (numY - 1))
                    {
                        // Zigzag for minimal horizontal movement between points
                        currentToolhead.Y.MoveRelative(x % 2 == 0 ? Directions.POSITIVE : Directions.NEGATIVE,
                            incY, BedFindParameters.BedLevelingXYSpeed);
                    }

                    while (currentToolhead.X.IsInMotion || currentToolhead.Y.IsInMotion)
                    {
                        if (!_mreEvent.WaitOne(100))
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                    }
                }

                bool skipLastXMove = inPlanarization && ((numX - x) <= 1);
                if (!skipLastXMove)
                {
                    // Move to next X row
                    currentToolhead.X.MoveRelative(Directions.POSITIVE, incX,
                        BedFindParameters.BedLevelingXYSpeed);

                    while (currentToolhead.X.IsInMotion || currentToolhead.Y.IsInMotion)
                    {
                        if (!_mreEvent.WaitOne(100))
                            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = true };
                    }
                }
            }

            StringWriter results = new StringWriter();

            results.WriteLine("Results:");
            foreach ((double px, double py, double pz) in avgSamples)
            {
                results.WriteLine($"{px:F3},{py:F3},{pz:F3}");
            }

            Logger.WriteLine(results.ToString());

            if (dumpToCsv)
            {
                string logPath = Path.Combine(@"C:\Essentium\LoggingData\", $"{filenamePrefix}{DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}{numX}x{numY}.csv");

                using (StreamWriter outputFile = new StreamWriter(logPath, true))
                {
                    outputFile.WriteLine("x,y,z");
                    foreach ((double px, double py, double pz) in avgSamples)
                    {
                        outputFile.WriteLine($"{px:F3},{py:F3},{pz:F3}");
                    }
                }
            }

            return new GridProbeResult { ProbeMatrix = samples, ProbeList = rawSamples, Aborted = false };
        }


        /// <summary>
        /// Returns the current progress of 
        /// </summary>
        public double CalibrationProgress => ((_currentCalibrationStage + (_currentProbeSample / _totalProbeSamples)) / _totalCalibrationStages + _currentHeadCalibrating) / _totalHeadsCalibrating;

        /// <summary>
        /// Perform a calibration for hozzles with diameters greater than equal to 0.8mm from values in calibration settings
        /// </summary>
        /// <param name="toolHead">optional parameter specifying toolhead, defaults to current</param>
        /// <returns>triplet tuple of the center tip coordinate of the calibration button</returns>
        public (double, double, double) ToolHeadAutoCalibration(int toolHead = -1)
        {
            int useToolHead = toolHead < 0 ? ActiveToolHead : toolHead;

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
            int useToolHead = toolHead < 0 ? ActiveToolHead : toolHead;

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
        /// Get the row, column, and value of the max sample in GridPointResult
        /// </summary>
        /// <param name="data">result of a grid probe</param>
        /// <param name="UseMean">instead of true max, take a mean of the rows and columns and use the intersection of the maxes</param>
        /// <returns>(row, column, max sample value)</returns>
        private (int, int, double) MaxPoint(GridProbeResult data, bool UseMean=false)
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

            ToolHead currentToolhead = toolHead < 0 ? ToolHeads[ActiveToolHead] : ToolHeads[toolHead];

            // heat hozzle to reference temp to account for thermal expansion
            int tmpTool = ActiveToolHead;
            ActiveToolHead = toolHead < 0 ? ActiveToolHead : toolHead;
            SetHeaterTemp(refTemp);
            EnableHeater();
            ActiveToolHead = tmpTool;
            
            _totalCalibrationStages = 3;

            // T0 Coarse Probe
            _currentCalibrationStage = 0;

            GridProbeResult coarseResult = GridProbe((startX, startY, startZ), (coarseInc, coarseInc), (coarseN, coarseN), 1, minZ, toolHead, true);
            if (!_mreEvent.WaitOne(1))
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

            GridProbeResult fineResult = GridProbe((startX, startY, startZ), (fineInc, fineInc), (fineN, fineN), 1, minZ, toolHead, true);
            if (!_mreEvent.WaitOne(1))
                return (-1, -1, -1);

            (r, c, minSample) = MinPoint(coarseResult);
            (minX, minY) = (startX + fineInc * c, startY + fineInc * r);

            Console.WriteLine("Result Matrix");
            Console.WriteLine($"{fineResult.ProbeMatrix.ToMatrixString()}");
            Console.WriteLine($"Minimum: {minX} {minY} {minSample}");

            // T0 Validation Probe
            _currentCalibrationStage = 2;

            // calculate new probe point from prior results
            startX = minX - fineInc * ((fineN - 1) / 2.0);
            startY = minY - fineInc * ((fineN - 1) / 2.0);

            GridProbeResult validationResult = GridProbe((startX, startY, startZ), (fineInc, fineInc), (fineN, fineN), 1, minZ, toolHead, true);
            if (!_mreEvent.WaitOne(1))
                return (-1, -1, -1);

            (r, c, minSample) = MinPoint(coarseResult);
            (minX, minY) = (startX + fineInc * c, startY + fineInc * r);

            Console.WriteLine("Result Matrix");
            Console.WriteLine($"{validationResult.ProbeMatrix.ToMatrixString()}");
            Console.WriteLine($"Minimum: {minX} {minY} {minSample}");

            // Move Everything Back

            currentToolhead.Z.MoveAbsolute(BedFindParameters.BedLevelingZSafeDistance, BedFindParameters.BedLevelingZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mreEvent.WaitOne(100))
                    return (-1, -1, -1);
            }

            currentToolhead.X.MoveAbsolute(currentToolhead.DefaultConfiguration.Park_X, BedFindParameters.BedLevelingXYSpeed);
            currentToolhead.Y.MoveAbsolute(currentToolhead.DefaultConfiguration.Park_Y, BedFindParameters.BedLevelingXYSpeed);

            while (currentToolhead.X.IsInMotion || currentToolhead.Y.IsInMotion)
            {
                if (!_mreEvent.WaitOne(100))
                    return (-1, -1, -1);
            }

            // cooldown
            tmpTool = ActiveToolHead;
            ActiveToolHead = toolHead < 0 ? ActiveToolHead : toolHead;
            SetHeaterTemp(0);
            DisableHeater();
            ActiveToolHead = tmpTool;

            return (minX, minY, minSample);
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

            ToolHead currentToolhead = toolHead < 0 ? ToolHeads[ActiveToolHead] : ToolHeads[toolHead];

            // heat hozzle to reference temp to account for thermal expansion
            int tmpTool = ActiveToolHead;
            ActiveToolHead = toolHead < 0 ? ActiveToolHead : toolHead;
            SetHeaterTemp(refTemp);
            EnableHeater();
            ActiveToolHead = tmpTool;

            _totalCalibrationStages = 2;

            // T0 Coarse Probe
            _currentCalibrationStage = 0;

            GridProbeResult coarseResult = GridProbe((startX, startY, startZ), (coarseInc, coarseInc), (coarseN, coarseN), 1, minZ, toolHead, true);
            if (!_mreEvent.WaitOne(1))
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

            GridProbeResult fineResult = GridProbe((startX, startY, startZ), (fineInc, fineInc), (fineN, fineN), 1, minZ, toolHead, true);
            if (!_mreEvent.WaitOne(1))
                return (-1, -1, -1);

            (r, c, maxSample) = MaxPoint(fineResult);
            (maxX, maxY) = (startX + coarseInc * c, startY + coarseInc * r);
            (double bcx, double bcy) = CalibrationMath.FindBarycenter(coarseResult.ProbeList, 0.2);

            Console.WriteLine("Result Matrix");
            Console.WriteLine($"{coarseResult.ProbeMatrix.ToMatrixString()}");
            Console.WriteLine($"Maximum: {maxX} {maxY} {maxSample}");
            Console.WriteLine($"Barycenter: {bcx} {bcy}");

            // Move Everything Back

            currentToolhead.Z.MoveAbsolute(BedFindParameters.BedLevelingZSafeDistance, BedFindParameters.BedLevelingZSpeed);

            while (currentToolhead.Z.IsInMotion)
            {
                if (!_mreEvent.WaitOne(100))
                    return (-1, -1, -1);
            }

            currentToolhead.X.MoveAbsolute(currentToolhead.DefaultConfiguration.Park_X, BedFindParameters.BedLevelingXYSpeed);
            currentToolhead.Y.MoveAbsolute(currentToolhead.DefaultConfiguration.Park_Y, BedFindParameters.BedLevelingXYSpeed);

            while (currentToolhead.X.IsInMotion || currentToolhead.Y.IsInMotion)
            {
                if (!_mreEvent.WaitOne(100))
                    return (-1, -1, -1);
            }
            
            // cool down hozzle
            tmpTool = ActiveToolHead;
            ActiveToolHead = toolHead < 0 ? ActiveToolHead : toolHead;
            SetHeaterTemp(0);
            DisableHeater();
            ActiveToolHead = tmpTool;

            return (bcx, bcy, maxSample);
        }

        /// <summary>
        /// Perform total machine hozzle calibration and return offsets
        /// </summary>
        /// <returns>(x, y,z) offsets</returns>
        public (double, double, double) OffsetsAutoCalibrationRoutine()
        {
            // Load X starts for limits
            double startX0 = CalibrationParameters.T0StartX;
            double startX1 = CalibrationParameters.T0StartX;

            double xT0, yT0, zT0;
            double xT1, yT1, zT1;

            // time calibration routine
            Stopwatch sw = new Stopwatch();
            sw.Start();

            // setup limits to allow free movement to button
            ToolHeads[0].X.SetPositionLimits(ToolHeads[0].X.InitialConfiguration.MinPositionLimit, startX0 + 50);

            _totalHeadsCalibrating = 2;
            _currentProbeSample = 0;
            _currentCalibrationStage = 0;
            _currentHeadCalibrating = 0;
            OnRaiseCalibrationProgressUpdate();

            // Do calibration based on toolhead diameter
            if (CalibrationParameters.T0IsSmallToolhead)
            {
                (xT0, yT0, zT0) = ToolHeadSmallAutoCalibration(0);
            }
            else
            {
                (xT0, yT0, zT0) = ToolHeadAutoCalibration(0);
            }

            // restore limits
            ToolHeads[0].X.SetPositionLimits(ToolHeads[0].X.InitialConfiguration.MinPositionLimit, ToolHeads[0].X.InitialConfiguration.MaxPositionLimit);


            // setup limits to allow free movement to button
            ToolHeads[1].X.SetPositionLimits(startX1 - 50, ToolHeads[1].X.InitialConfiguration.MaxPositionLimit);

            _currentHeadCalibrating = 1;

            // Do calibration based on toolhead diameter
            if (CalibrationParameters.T1IsSmallToolhead)
            {
                (xT1, yT1, zT1) = ToolHeadSmallAutoCalibration(1);
            }
            else
            {
                (xT1, yT1, zT1) = ToolHeadAutoCalibration( 1);
            }

            // restore limits
            ToolHeads[1].X.SetPositionLimits(ToolHeads[1].X.InitialConfiguration.MinPositionLimit, ToolHeads[1].X.InitialConfiguration.MaxPositionLimit);

            sw.Stop();

            // print info
            Console.WriteLine("Offsets:");
            Console.WriteLine($"x: {xT1 - xT0}");
            Console.WriteLine($"y: {yT1 - yT0}");
            Console.WriteLine($"z: {zT0 - zT1}");
            Console.WriteLine($"Time to calibrate: {sw.Elapsed:g}");

            // return offsets
            // TODO: skolaut: save offsets into config file once we have a user flow determined
            return (xT1 - xT0, yT1 - yT0, zT0 - zT1);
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
    }
}
