using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Agito.Core.Tester.Registers;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Enum;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;
using System.Numerics;

namespace Agito.Core.Tester
{
    static class Demo4_BedLevel
    {
        public static void Run()
        {
            Logger.WriteLine("DEMO 4 - Bed Level Routine ");
            ConfigureMessenger0(out Messenger messenger0);
            ConfigureAxesController0(out Axis X0, out Axis Y0, out Axis Z, messenger0);
            //ConfigureMessenger2(out Messenger messenger2);
            //ConfigureAxesController2(out Axis Z2, out Axis Z3, messenger2);
            //axesList.ForEach(axis => axis.ParameterLimitsEvent += Axis_ParameterLimitsEvent);
            //Controller Configuration
            Controller controller0 = new Controller(messenger0, new List<Axis> { Z });

            //controller.AxesErrorEvent += Controller_AxesErrorEvent;

            try
            {

                //Main Program

                if (!controller0.Connect())
                    throw new Exception("Not Possible to connect to controllers");


                if (!controller0.CheckAxesConnected())
                    throw new Exception("One of the axis is not connected");


                controller0.ResetAxes();
                //controller0.StartAllStatTimer();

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

                Vector3 point1 = new Vector3(50, 50, 25);
                Vector3 point2 = new Vector3(200, 400, 25);
                Vector3 point3 = new Vector3(350, 50, 25);

                List<Vector3> points = new List<Vector3> { point1, point2, point3 };
                X0.Enable();
                Y0.Enable();
                Z.Enable();

                List<Vector3> results = new List<Vector3>(); 

                foreach(Vector3 point in points)
                {
                    Logger.WriteLine($"Moving to Z:{point.Z}");
                    Z.MoveAbsolute(position: point.Z, speed: 5);
                    while (Z.IsInMotion)
                    {
                        Logger.WriteLine($"Z Pos:{Z.Position:00.00} Vel:{Z.Velocity:00.00}");
                        Thread.Sleep(500);
                        Logger.ClearLastLine();
                    }

                    Logger.WriteLine($"Moving to X:{point.X}, Y{point.Y}");
                    X0.MoveAbsolute(position: point.X, speed: 10);
                    Y0.MoveAbsolute(position: point.Y, speed: 10);
                    while (X0.IsInMotion || Y0.IsInMotion)
                    {
                        Logger.WriteLine($"X Pos:{X0.Position:00.00} Vel:{X0.Velocity:00.00}, Y Pos:{Y0.Position:00.00} Vel:{Y0.Velocity:00.00}");
                        Thread.Sleep(500);
                        Logger.ClearLastLine();
                    }

                    Logger.WriteLine($"Starting Touch Routine");
                    Z.Enable();
                    bool lastStartTouch = controller0.GetRegister<bool>(Controller0_Registers.LAST_START_TOUCH_ROUTINE);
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

                Logger.WriteLine("RESULTS = ");
                foreach (Vector3 result in results)
                {
                    Logger.WriteLine($"{result.Z}");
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
                Z.Disable();

                if (controller0.IsConnected)
                {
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
                UserUnitsDenominator = 10000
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
                UserUnitsDenominator = 10000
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
        }
    }
}
