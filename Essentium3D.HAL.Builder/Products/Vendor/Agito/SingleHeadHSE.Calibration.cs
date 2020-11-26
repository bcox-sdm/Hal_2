using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Algorithms.BedLeveling;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain.Parameters;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class SingleHeadHSE : IProduct
    {

        private ManualResetEvent _mreABL = new ManualResetEvent(true);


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

        /// <summary>
        /// Triggers the Auto Bed Level routine
        /// </summary>
        public async virtual void StartABL()
        {

            IsABLActive = true;
            ActiveToolHead = 0;
            _mreABL.Set();
            X0.Enable();
            Y0.Enable();
            Z1.Enable();
            E0.Disable();
            
            this.SetHeaterTemp(UserParameters.StanbyTemp_H0);

            //TODO: Replace to read from file
            Vector3 point1 = new Vector3(90, 30, 25);
            Vector3 point2 = new Vector3(370, 480, 25);
            Vector3 point3 = new Vector3(650, 30, 25);

            List<Vector3> points = new List<Vector3> { point1, point2, point3 };

            double[] error = new double[] { 1000, 1000, 1000 };
            double error_limit = MachineParameters.BedLevelingErrorLimit;

            //TODO: Change While for For Loop based on max iterations
            //TODO: Change Error Criteria to Phase and offset Convegency
            //TODO: Change to NPoint Bed Level
            while (_mreABL.WaitOne(1) && (error[0] > error_limit | error[1] > error_limit | error[2] > error_limit))
            {
                if (_mreABL.WaitOne(1) == false)
                    break;

                List<Vector3> results = new List<Vector3>();

                foreach (Vector3 point in points)
                {

                    if (_mreABL.WaitOne(1) == false)
                        break;

                    Logger.WriteLine($"Moving to Z:{point.Z}");
                    Z1.MoveAbsolute(position: point.Z, speed: MachineParameters.BedLevelingZSpeed);
                    while (Z1.IsInMotion)
                    {
                        if (_mreABL.WaitOne(1) == false)
                            break;
                        Thread.Sleep(500);
                    }

                    Thread.Sleep(100); // Extra sleep for safety

                    Logger.WriteLine($"Moving to X:{point.X}, Y{point.Y}");
                    _currentToolhead.X.MoveAbsolute(position: point.X, speed: MachineParameters.BedLevelingXYSpeed);
                    _currentToolhead.Y.MoveAbsolute(position: point.Y, speed: MachineParameters.BedLevelingXYSpeed);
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


                    Logger.WriteLine($"Starting Touch Routine");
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
                }

                Thread.Sleep(100); // Extra sleep for safety

                Z1.MoveAbsolute(MachineParameters.BedLevelingZSafeDistance, MachineParameters.BedLevelingZSpeed);

                while (Z1.IsInMotion)
                {
                    if (_mreABL.WaitOne(1) == false)
                        break;
                    Thread.Sleep(500);
                }
                if (_mreABL.WaitOne(1) == false)
                    break;

                Thread.Sleep(100); // Extra sleep for safety

                double xPos = _currentToolhead.X.InitialConfiguration.HomePosition;
                double yPos = _currentToolhead.Y.InitialConfiguration.HomePosition;
                Logger.WriteLine($"Moving to X:{xPos}, Y{yPos}");
                _currentToolhead.X.MoveAbsolute(position: xPos, speed: MachineParameters.BedLevelingXYSpeed);
                _currentToolhead.Y.MoveAbsolute(position: yPos, speed: MachineParameters.BedLevelingXYSpeed);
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

                //Get Error Criteria
                foreach (Vector3 result in results)
                {
                    if (_mreABL.WaitOne(1) == false)
                        break;
                    Logger.WriteLine($"{result.Z}");
                    error[i++] = Math.Abs(result.Z);
                }

                if (_mreABL.WaitOne(1) == false)
                    break;

                BedLeveler bedLeveler = new BedLeveler();
                double[] z_offsets = bedLeveler.ThreePointBedLevel(results[0], results[1], results[2]);

                if(Math.Abs(z_offsets[0]) > MachineParameters.MaxZOffsetLimit || 
                    Math.Abs(z_offsets[1]) > MachineParameters.MaxPhaseLimit || 
                    Math.Abs(z_offsets[2]) > MachineParameters.MaxPhaseLimit)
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
            }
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

    }
}
