using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Corner;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Agito.Core.Tester.Registers;
using Essentium3D.Agito.Core;

namespace Agito.Core.Tester
{
    static class Demo2_XYZ_Motion
    {
        public static void Run()
        {
            Logger.WriteLine("DEMO 2 - XYZ Home-Jog-Move Relative");
            Configurations.ConfigureMessenger0(out Messenger messenger0);
            Configurations.ConfigureMessenger2(out Messenger messenger2);
            Configurations.ConfigureAxesXYZ(out Axis X, out Axis Y, out Axis Z, messenger0);
            Configurations.ConfigureSyncAxes(out Axis Z2, out Axis Z3, messenger2);
            List<Axis> mainAxes = new List<Axis> { X, Y, Z};
            List<Axis> syncAxes = new List<Axis> { Z2, Z3 };
            //axesList.ForEach(axis => axis.ParameterLimitsEvent += Axis_ParameterLimitsEvent);
            //Controller Configuration
            Controller controller0 = new Controller(messenger0, mainAxes);
            Controller controller2 = new Controller(messenger2, syncAxes);

            //controller.AxesErrorEvent += Controller_AxesErrorEvent;



            try
            {

                //Main Program

                if (!controller0.Connect() | !controller2.Connect())
                    throw new Exception("Not Possible to connect to controllers");

                controller0.ResetAxes();
                controller2.SetRegister<bool>(Controller2_Registers.AXES_RESET_Z, true);
                
                if (!controller0.CheckAxesConnected())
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
                Logger.WriteLine( $", Z: {Z.HomingStat}, Z2: {Z2.HomingStat}, Z3: {Z3.HomingStat}");
                if (Z.IsHomeError | syncAxes.Any(axis => axis.IsHomeError))
                    throw new Exception("One of the Z axes has home error");
                if (!Z.IsHomeSuccesful | !syncAxes.Any(axis => axis.IsHomeSuccesful))
                    throw new Exception("Unknown Z Home Error");

                X.Home();
                Y.Home();
                
                Logger.WriteLine($"Waiting for XY Homing...");
                while (mainAxes.Any(axis => axis.IsHomeInProgress) | syncAxes.Any(axis => axis.IsHomeInProgress))
                {
                    Logger.WriteLine($"X: {X.HomingStat}, Y: {Y.HomingStat}");
                    Thread.Sleep(200);
                    Logger.ClearLastLine();
                }
                Logger.WriteLine($"X: {X.HomingStat}, Y: {Y.HomingStat}" );
                if (X.IsHomeError | Y.IsHomeError)
                    throw new Exception("One of the X Y axess has home error");
                if (!X.IsHomeSuccesful | !Y.IsHomeSuccesful)
                    throw new Exception("Unknown X Y Home Error");
                Logger.WriteLine($"Succesful Home");

                X.Disable();
                Y.Disable();
                Z.Disable();
                controller2.SetRegister<bool>(Controller2_Registers.AXES_SYNCHRONIZE_Z, false);
                Z2.Disable();
                Z3.Disable();
                X.SetPositionLimits(X.InitialConfiguration.MinPositionLimit, X.InitialConfiguration.MaxPositionLimit);
                Y.SetPositionLimits(Y.InitialConfiguration.MinPositionLimit, Y.InitialConfiguration.MaxPositionLimit);
                X.SetPosition(X.InitialConfiguration.HomePosition);
                Y.SetPosition(Y.InitialConfiguration.HomePosition);

                Z.SetPositionLimits(Z.InitialConfiguration.MinPositionLimit, Z.InitialConfiguration.MaxPositionLimit);
                Z2.SetPositionLimits(Z2.InitialConfiguration.MinPositionLimit, Z2.InitialConfiguration.MaxPositionLimit);
                Z3.SetPositionLimits(Z3.InitialConfiguration.MinPositionLimit, Z3.InitialConfiguration.MaxPositionLimit);
                Z.SetPosition(Z.InitialConfiguration.HomePosition);
                Z2.SetPosition(Z2.InitialConfiguration.HomePosition);
                Z3.SetPosition(Z3.InitialConfiguration.HomePosition);
                controller2.SetRegister<bool>(Controller2_Registers.AXES_RESET_Z, true);

                Logger.WriteLine($"Starting Jogging on X:10mm/s, Y:5mm/s, Z:5mm/s");
                X.JogVelocity(Directions.POSITIVE, speed: 10);
                //Y.JogVelocity(Directions.POSITIVE, speed: 5);
                Z.JogVelocity(Directions.NEGATIVE, speed: 5);
                for (int i = 0; i < 5; ++i)
                {
                    Logger.WriteLine($"X Pos:{X.Position:00.00} Vel:{X.Velocity:00.00}, Y Pos:{Y.Position:00.00} Vel:{Y.Velocity:00.00}, Z Pos:{Z.Position:00.00} Vel:{Z.Velocity:00.00}, Z2 Pos:{Z2.Position:00.00}");
                    Thread.Sleep(1000);
                    Logger.ClearLastLine();
                }
                X.Stop();
                Y.Stop();
                Z.Stop();
                Logger.WriteLine($"X Pos:{X.Position:00.00} Vel:{X.Velocity:00.00}, Y Pos:{Y.Position:00.00} Vel:{Y.Velocity:00.00}, Z Pos:{Z.Position:00.00} Vel:{Z.Velocity:00.00}, Z2 Pos:{Z2.Position:00.00}");
                while (X.IsInMotion || Y.IsInMotion || Z.IsInMotion)
                {
                    Thread.Sleep(100);
                }

                Logger.WriteLine($"Starting X Abs Move to 10mm, Y 20mm, Z 50mm");
                X.MoveAbsolute(position: 10, speed: 10);
                //Y.MoveAbsolute(position: 20, speed: 10);
                Z.MoveAbsolute(position: Z.InitialConfiguration.HomePosition, speed: 5);
                while (X.IsInMotion || Y.IsInMotion || Z.IsInMotion)
                {
                    Logger.WriteLine($"X Pos:{X.Position:00.00} Vel:{X.Velocity:00.00}, Y Pos:{Y.Position:00.00} Vel:{Y.Velocity:00.00}, Z Pos:{Z.Position:00.00} Vel:{Z.Velocity:00.00}, Z2 Pos:{Z2.Position:00.00}");
                    Thread.Sleep(500);
                    Logger.ClearLastLine();
                }

                Logger.WriteLine($"X Pos:{X.Position:00.00} Vel:{X.Velocity:00.00}, Y Pos:{Y.Position:00.00} Vel:{Y.Velocity:00.00}, Z Pos:{Z.Position:00.00} Vel:{Z.Velocity:00.00}, Z2 Pos:{Z2.Position:00.00}");
                X.Disable();
                Y.Disable();
                Z.Disable();
                Logger.WriteLine($"Finished Press Enter to Disconnect");

                Console.ReadKey();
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
                    controller0.AxesList.ForEach(a => a.Disable());
                    Logger.WriteLine($"Disconnecting Controller 0..");
                    controller0.Disconnect();
                }
                if (controller2.IsConnected)
                {
                    controller2.SetRegister<bool>(Controller2_Registers.AXES_SYNCHRONIZE_Z, false);
                    Logger.WriteLine($"Disconnecting Controller 2..");
                    controller2.Disconnect();
                }
                Logger.WriteLine($"Finish Program Press Enter to End");

            }
            Console.ReadLine();
        }




    }
}
