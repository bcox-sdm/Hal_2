using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Algorithms.BedLeveling;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class SingleHeadHSE : IProduct
    {

        public void StartTouchRoutine()
        {
            Logger.WriteLine($"Starting Touch Routine");
            Z1.Enable();
            Controller0.SetRegister<int>(Controller0_Registers.FAST_SPEED, Z1.ConvertToCounts(5));
            Controller0.SetRegister<bool>(_currentToolhead.Reg_StartTouchRoutine.ToString(), true);
            Thread.Sleep(100); //Wait for subroutine to process
        }

        public double GetTouchSample() => Z1.ConvertToUserUnits(Controller0.GetRegister<int>(_currentToolhead.Reg_TouchSample.ToString())) + _currentToolhead.TriggerDistance;

        /// <summary>
        /// Triggers the Auto Bed Level routine
        /// </summary>
        public async virtual void StartABL()
        {
            ActiveToolHead = 0;
            mre.Set();
            X0.Enable();
            Y0.Enable();
            Z1.Enable();
            E0.Disable();
            
            this.SetHeaterTemp(220);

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

                        this.MoveToPoint(point.X, point.Y, point.Z, true);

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
                        StartTouchRoutine();

                        bool activeTouchRoutine = Controller0.GetRegister<bool>(Controller0_Registers.START_TOUCH_ROUTINE_T0);
                        Logger.WriteLine("########### Active Touch Routine: " + activeTouchRoutine.ToString());
                        if (ToolHeads[0].TouchSensor.Get())
                        {
                            Logger.WriteLine("Sensor is already pressed please check");
                            break;
                        }

                        while (Controller0.GetRegister<bool>(Controller0_Registers.START_TOUCH_ROUTINE_T0))
                        {
                            if (mre.WaitOne(1) == false)
                                break;
                            Logger.WriteLine($"Sensor Value: {ToolHeads[0].TouchSensor.Get()}");
                            Thread.Sleep(500);
                        }


                        if (mre.WaitOne(1) == false)
                            break;

                        double sample = GetTouchSample();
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

    }
}
