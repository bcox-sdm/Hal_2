using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Agito.Core.Tester.Registers;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Corner;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;
using System.Numerics;
using Essentium3D.Algorithms.BedLeveling;
using Essentium3D.Agito.Domain.Keywords;

namespace Agito.Core.Tester
{
    static class Demo4_BedLevel
    {
        public static void Run()
        {
            Logger.WriteLine("DEMO 4 - Bed Level Routine ");
            Configurations.ConfigureMessenger0(out Messenger messenger0);
            Configurations.ConfigureAxesXYZ(out Axis X0, out Axis Y0, out Axis Z, messenger0);
            Configurations.ConfigureMessenger2(out Messenger messenger2);
            Configurations.ConfigureSyncAxes(out Axis Z2, out Axis Z3, messenger2);

            List<Axis> mainAxes = new List<Axis> { X0, Y0, Z };
            List<Axis> syncAxes = new List<Axis> { Z2, Z3 };
            //axesList.ForEach(axis => axis.ParameterLimitsEvent += Axis_ParameterLimitsEvent);
            //Controller Configuration
            Controller controller0 = new Controller(messenger0, new List<Axis> { X0, Y0, Z });
            Controller controller2 = new Controller(messenger2, syncAxes);

            //controller.AxesErrorEvent += Controller_AxesErrorEvent;

            try
            {
                if (!controller0.Connect(startAllStat: true) | !controller2.Connect(startAllStat: true))
                    throw new Exception("Not Possible to connect to controllers");

                if (controller0.AxesList.Any(a => !a.IsCommutated) | controller2.AxesList.Any(a => !a.IsCommutated))
                {
                    controller0.AxesList.ForEach(a => a.StartCommutation());
                    controller2.AxesList.ForEach(a => a.StartCommutation());
                }

                controller0.ResetAxes();
                controller2.SetRegister<bool>(Controller2_Registers.AXES_RESET_Z, true);
                controller2.SetRegister<bool>(Controller2_Registers.AXES_SYNCHRONIZE_Z, true);

                if (!controller0.CheckAxesConnected() | !controller2.CheckAxesConnected())
                    throw new Exception("One of the axis is not connected");

                //load initial configuration
                Logger.WriteLine($"Downloading Parameters to Axes...");
                controller0.AxesList.ForEach(axis => axis.DownloadParameters(axis.InitialConfiguration));
                

                Logger.WriteLine($"Checking Commutation..");
                if (!controller0.AxesList.All(axis => axis.IsCommutated))
                    throw new Exception("One of the axis is not commutated");

                Logger.WriteLine($"Reseting Axes..");
                controller0.ResetAxes();
                Logger.WriteLine($"Checking if all Axes are Ok..");
                if (!controller0.AxesList.All(axis => axis.NoFault))
                    throw new Exception("One of the axis has a fault");

                Logger.WriteLine($"Starting Homing...");

                controller2.SetRegister<bool>(Controller2_Registers.AXES_SYNCHRONIZE_Z, false);
                controller2.SetRegister<bool>(Controller2_Registers.AXES_HOME_Z, true);
                Z.Home();
                Logger.WriteLine($"Waiting for Z Homing...");
                while (Z.IsHomeInProgress | syncAxes.Any(axis => axis.IsHomeInProgress))
                {
                    Logger.WriteLine($" Z: {Z.HomingStat}, Z2: {Z2.HomingStat}, Z3: {Z3.HomingStat}");
                    Thread.Sleep(200);
                    Logger.ClearLastLine();
                }
                Logger.WriteLine($", Z: {Z.HomingStat}, Z2: {Z2.HomingStat}, Z3: {Z3.HomingStat}");
                if (Z.IsHomeError | syncAxes.Any(axis => axis.IsHomeError))
                    throw new Exception("One of the Z axes has home error");
                if (!Z.IsHomeSuccesful | !syncAxes.Any(axis => axis.IsHomeSuccesful))
                    throw new Exception("Unknown Z Home Error");


                X0.Home();
                Y0.Home();

                Logger.WriteLine($"Waiting for XY Homing...");
                while (mainAxes.Any(axis => axis.IsHomeInProgress) | syncAxes.Any(axis => axis.IsHomeInProgress))
                {
                    Logger.WriteLine($"X: {X0.HomingStat}, Y: {Y0.HomingStat}");
                    Thread.Sleep(200);
                    Logger.ClearLastLine();
                }
                Logger.WriteLine($"X: {X0.HomingStat}, Y: {Y0.HomingStat}");
                if (X0.IsHomeError | Y0.IsHomeError)
                    throw new Exception("One of the X Y axess has home error");
                if (!X0.IsHomeSuccesful | !Y0.IsHomeSuccesful)
                    throw new Exception("Unknown X Y Home Error");
                Logger.WriteLine($"Succesful Home");

                double[] homePositions = new double[] { 0, 0, 607.182 };
                Z.InitialConfiguration.HomePosition = homePositions[2];
                Z2.InitialConfiguration.HomePosition = homePositions[2];
                Z3.InitialConfiguration.HomePosition = homePositions[2];

                X0.Disable();
                Y0.Disable();
                Z.Disable();
                controller2.SetRegister<bool>(Controller2_Registers.AXES_SYNCHRONIZE_Z, false);
                Z2.Disable();
                Z3.Disable();
                X0.SetPositionLimits(X0.InitialConfiguration.MinPositionLimit, X0.InitialConfiguration.MaxPositionLimit);
                Y0.SetPositionLimits(Y0.InitialConfiguration.MinPositionLimit, Y0.InitialConfiguration.MaxPositionLimit);
                X0.SetPosition(X0.InitialConfiguration.HomePosition);
                Y0.SetPosition(Y0.InitialConfiguration.HomePosition);

                Z.SetPositionLimits(Z.InitialConfiguration.MinPositionLimit, Z.InitialConfiguration.MaxPositionLimit);
                Z2.SetPositionLimits(Z2.InitialConfiguration.MinPositionLimit, Z2.InitialConfiguration.MaxPositionLimit);
                Z3.SetPositionLimits(Z3.InitialConfiguration.MinPositionLimit, Z3.InitialConfiguration.MaxPositionLimit);
                Z.SetPosition(Z.InitialConfiguration.HomePosition);
                Z2.SetPosition(Z2.InitialConfiguration.HomePosition);
                Z3.SetPosition(Z3.InitialConfiguration.HomePosition);
                controller2.SetRegister<int>(Controller2_Registers.OFFSET_REFERENCE_Z2, Z2.ConvertToCounts(1.317));
                controller2.SetRegister<int>(Controller2_Registers.OFFSET_REFERENCE_Z3, Z3.ConvertToCounts(0.286));
                controller2.SetRegister<bool>(Controller2_Registers.AXES_RESET_Z, true);

                X0.Enable();
                Y0.Enable();
                Z.Enable();

                Vector3 point1 = new Vector3(90, 30, 25);
                Vector3 point2 = new Vector3(370, 480, 25);
                Vector3 point3 = new Vector3(650, 30, 25);


                List<Vector3> points = new List<Vector3> { point1, point2, point3 };

                double[] error = new double[] { 1000, 1000, 1000 };
                double error_limit = 0.05;
                while (error[0] > error_limit | error[1] > error_limit | error[2] > error_limit)
                {
                    List<Vector3> results = new List<Vector3>();

                    foreach (Vector3 point in points)
                    {
                        Logger.WriteLine($"Moving to Z:{point.Z}");
                        Z.MoveAbsolute(position: point.Z, speed: 10);
                        while (Z.IsInMotion)
                        {
                            Logger.WriteLine($"Z Pos:{Z.Position:00.00} Vel:{Z.Velocity:00.00}");
                            Thread.Sleep(500);
                            Logger.ClearLastLine();
                        }

                        Logger.WriteLine($"Moving to X:{point.X}, Y{point.Y}");
                        X0.MoveAbsolute(position: point.X, speed: 100);
                        Y0.MoveAbsolute(position: point.Y, speed: 100);
                        while (X0.IsInMotion || Y0.IsInMotion)
                        {
                            Logger.WriteLine($"X Pos:{X0.Position:00.00} Vel:{X0.Velocity:00.00}, Y Pos:{Y0.Position:00.00} Vel:{Y0.Velocity:00.00}");
                            Thread.Sleep(500);
                            Logger.ClearLastLine();
                        }

                        Logger.WriteLine($"Starting Touch Routine");
                        Z.Enable();
                        bool lastStartTouch = controller0.GetRegister<bool>(Controller0_Registers.LAST_START_TOUCH_ROUTINE);
                        controller0.SetRegister<int>(Controller0_Registers.FAST_SPEED, Z.ConvertToCounts(5));
                        controller0.SetRegister<bool>(Controller0_Registers.START_TOUCH_ROUTINE, !lastStartTouch);
                        Thread.Sleep(100); //Wait for subroutine to process

                        bool activeTouchRoutine = controller0.GetRegister<bool>(Controller0_Registers.TOUCH_ROUTINE_ACTIVE);
                        while (activeTouchRoutine)
                        {
                            bool sensor = X0.GetDigitalInput(8);
                            Logger.WriteLine($"Sensor Value: {sensor}");
                            Thread.Sleep(500);
                            activeTouchRoutine = controller0.GetRegister<bool>(Controller0_Registers.TOUCH_ROUTINE_ACTIVE);
                            Logger.ClearLastLine();
                        }

                        double sample = Z.ConvertToUserUnits(controller0.GetRegister<int>(Controller0_Registers.SAMPLE));
                        results.Add(new Vector3(point.X, point.Y, (float)sample));
                    }

                    Z.MoveAbsolute(25, 5);

                    while (Z.IsInMotion)
                    {
                        Logger.WriteLine($"Z Pos:{Z.Position:00.00} Vel:{Z.Velocity:00.00}");
                        Thread.Sleep(500);
                        Logger.ClearLastLine();
                    }

                    Logger.WriteLine("RESULTS = ");
                    int i = 0;
                    foreach (Vector3 result in results)
                    {
                        Logger.WriteLine($"{result.Z}");
                        error[i++] = Math.Abs(result.Z);
                    }

                    BedLeveler bedLeveler = new BedLeveler();
                    double[] z_offsets = bedLeveler.ThreePointBedLevel(results[0], results[1], results[2]);
                    Logger.WriteLine("Offsets = ");
                    foreach (double offset in z_offsets)
                    {
                        Logger.WriteLine($"{offset}");
                    }

                    Logger.WriteLine($"VALUES BEFORE COMPENSATION");
                    Logger.WriteLine($"Z1 Position: {Z.Position }");
                    double currentZ2offset = Z2.ConvertToUserUnits(controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z2));
                    double currentZ3offset = Z3.ConvertToUserUnits(controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z3));
                    Logger.WriteLine($"Z2 Offset: {currentZ2offset}");
                    Logger.WriteLine($"Z3 Offset: {currentZ3offset}");

                    Z.SetPosition(Z.Position + z_offsets[0]);
                    double newZ2offset = currentZ2offset + z_offsets[1];
                    double newZ3offset = currentZ3offset + z_offsets[2];
                    controller2.SetRegister<int>(Controller2_Registers.OFFSET_REFERENCE_Z2, Z2.ConvertToCounts(newZ2offset));
                    controller2.SetRegister<int>(Controller2_Registers.OFFSET_REFERENCE_Z3, Z3.ConvertToCounts(newZ3offset));

                    Thread.Sleep(1000);

                    Logger.WriteLine($"VALUES AFTER COMPENSATION");
                    currentZ2offset = Z2.ConvertToUserUnits(controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z2));
                    currentZ3offset = Z3.ConvertToUserUnits(controller2.GetRegister<int>(Controller2_Registers.OFFSET_Z3));

                    Logger.WriteLine($"Z1 Position: {Z.Position }");
                    Logger.WriteLine($"Z2 Offset: {currentZ2offset}");
                    Logger.WriteLine($"Z3 Offset: {currentZ3offset}");

                    Logger.WriteLine($"Z Home Should be: {homePositions[2] + z_offsets[0]}");

                }



                X0.Disable();
                Y0.Disable();
                Z.Disable();



                Logger.WriteLine($"Finished");

                while (!Console.KeyAvailable)
                {
                    Thread.Sleep(500);
                }
            }
            catch (AgitoException ex)
            {
                Logger.WriteLine("Agito Core Error" + ex.ToString());
            }
            catch (Exception ex)
            {
                Logger.WriteLine("Unhandled Error" + ex.ToString());
            }
            finally
            {
                

                if (controller0.IsConnected)
                {
                    Z.Disable();
                    Logger.WriteLine($"Disconnecting Controller 0..");
                    controller0.Disconnect();
                }
                Logger.WriteLine($"Finish Program");

            }
            Console.ReadLine();
        }


        private static void ConfigureAxesController0(out Axis x0, out Axis y0, out Axis z, Messenger messenger)
        {
            x0 = new Axis(new AxisConfiguration
            {
                Port = "A",
                CNCName = "X",
                MaxAcceleration = 20000,
                MaxDeceleration = 20000,
                EmergencyDeceleration = 20000,
                MaxJerk = 55000,
                UserUnitsNumerator = 1,
                UserUnitsDenominator = 1000
            }
            , messenger);

            y0 = new Axis(new AxisConfiguration
            {
                Port = "B",
                CNCName = "Y",
                MaxAcceleration = 20000,
                MaxDeceleration = 20000,
                EmergencyDeceleration = 20000,
                MaxJerk = 55000,
                UserUnitsNumerator = 1,
                UserUnitsDenominator = 1000
            }
            , messenger);

            z = new Axis(new AxisConfiguration
            {
                Port = "C",
                CNCName = "Z",
                MaxAcceleration = 1000,
                MaxDeceleration = 1000,
                EmergencyDeceleration = 1000,
                MaxJerk = 1000,
                UserUnitsNumerator = 5,
                UserUnitsDenominator = 10000
            }
            , messenger);
        }


        private static void ConfigureAxesController2(out Axis z2, out Axis z3, Messenger messenger)
        {
            z2 = new Axis(new AxisConfiguration
            {
                Port = "A",
                CNCName = "Z2",
                MaxAcceleration = 1000,
                MaxDeceleration = 1000,
                EmergencyDeceleration = 1000,
                MaxJerk = 1000,
                UserUnitsNumerator = 5,
                UserUnitsDenominator = 10000
            }
            , messenger);
            z3 = new Axis(new AxisConfiguration
            {
                Port = "B",
                CNCName = "Z3",
                MaxAcceleration = 1000,
                MaxDeceleration = 1000,
                EmergencyDeceleration = 1000,
                MaxJerk = 1000,
                UserUnitsNumerator = 5,
                UserUnitsDenominator = 10000
            }
            , messenger);
        }

        private static void ConfigureMessenger0(out Messenger messenger)
        {
            MessagingConfiguration configuration = new MessagingConfiguration()
            {
                AACommControllerType = ControllerType.AGM800,
                IpAddress = "172.1.1.101"
            };
            messenger = new Messenger(configuration);
            messenger.MessageMode = SyncMode.SYNC;
            //messenger.MessageErrorEvent += Messenger_MessageErrorEvent;
            //messenger.ConnectionErrorEvent += Messenger_ConnectionErrorEvent;
            messenger.MessageErrorEvent += Messenger1_MessageErrorEvent;
            //messenger.ConnectionErrorEvent += Messenger_ConnectionErrorEvent;
        }

        private static void ConfigureMessenger2(out Messenger messenger)
        {
            MessagingConfiguration configuration = new MessagingConfiguration()
            {
                AACommControllerType = ControllerType.CI_Master,
                IpAddress = "172.1.1.103"
            };
            messenger = new Messenger(configuration);
            messenger.MessageMode = SyncMode.SYNC;
            //messenger.MessageErrorEvent += Messenger_MessageErrorEvent;
            //messenger.ConnectionErrorEvent += Messenger_ConnectionErrorEvent;
            messenger.MessageErrorEvent += Messenger2_MessageErrorEvent;
        }


        private static void Messenger1_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent_1: {error}");

        }


        private static void Messenger2_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent_2: {error}");

        }
    }
}
