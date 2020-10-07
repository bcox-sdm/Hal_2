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
using System.Timers;
using Essentium3D.Agito.Core;

namespace Agito.Core.Tester
{
    static class Demo3_EH_Purge
    {
        private static System.Timers.Timer _axesErrorsTimer;

        public static void Run()
        {
            Logger.WriteLine("DEMO 3 - EH Purge Routine ");
            Configurations.ConfigureMessenger0(out Messenger messenger0);
            Configurations.ConfigureMessenger2(out Messenger messenger2);
            Configurations.ConfigureExtruder0(out Axis E, messenger0);
            Configurations.ConfigureHozzle0(out Axis H, messenger2);
            //axesList.ForEach(axis => axis.ParameterLimitsEvent += Axis_ParameterLimitsEvent);
            //Controller Configuration
            Controller controller0 = new Controller(messenger0, new List<Axis> { E });
            Controller controller2 = new Controller(messenger2, new List<Axis> { H });

            //controller.AxesErrorEvent += Controller_AxesErrorEvent;

            try
            {

                //Main Program

                if (!controller0.Connect() | !controller2.Connect())
                    throw new Exception("Not Possible to connect to controllers");


                if (!controller0.CheckAxesConnected() | !controller2.CheckAxesConnected())
                    throw new Exception("One of the axis is not connected");


                controller0.ResetAxes();
                controller0.StartAllStatTimer();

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


                // Initial Temp Control
                int tempRef = 280;

                Logger.WriteLine($"Setting Temperature to {tempRef}");
                
                controller2.SetRegister<int>(Controller2_Registers.TEMPERATURE_REFERENCE_H0, tempRef * AuxiliaryConstants.C_TO_milliC_MULTIPLIER);
                int tempH0 = controller2.GetRegister<int>(Controller2_Registers.TEMPERATURE_H0);
                H.Enable();
                while (tempH0/1000 < tempRef-1)
                {
                    Logger.WriteLine($"H0 = {(double)tempH0 * AuxiliaryConstants.milliC_TO_C_MULTIPLIER:00.00}C");
                    Thread.Sleep(200);
                    tempH0 = controller2.GetRegister<int>(Controller2_Registers.TEMPERATURE_H0);
                    Logger.ClearLastLine();
                }
                Logger.WriteLine($"H0 = {(double)tempH0 * AuxiliaryConstants.milliC_TO_C_MULTIPLIER:00.00}C");

                Logger.WriteLine($"Starting Jogging on E:10mm/s,");
                E.Disable();
                E.SetPosition(0);
                E.JogVelocity(Directions.NEGATIVE, speed: 10);
                for (int i = 0; i < 2; ++i)
                {
                    Logger.WriteLine($"E Pos:{E.Position:00.00} Vel:{E.Velocity:00.00}");
                    Thread.Sleep(1000);
                    Logger.ClearLastLine();
                }
                E.Stop();
                Logger.WriteLine($"E Pos:{E.Position:00.00} Vel:{E.Velocity:00.00}");
                while (E.IsInMotion)
                {
                    Thread.Sleep(100);
                }

                Logger.WriteLine($"Starting E Rel Move 100mm, 10mm/s");
                E.MoveRelative(Directions.POSITIVE, distance: 200, speed: 10);
                while (E.IsInMotion )
                {
                    Logger.WriteLine($"E Pos:{E.Position:00.00} Vel:{E.Velocity:00.00}");
                    Thread.Sleep(500);
                    Logger.ClearLastLine();
                }

                Logger.WriteLine($"E Pos:{E.Position:00.00} Vel:{E.Velocity:00.00}");


                Logger.WriteLine($"Disabling Temperature");
                Logger.WriteLine($"Finished");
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
                    E.Disable();
                    Logger.WriteLine($"Disconnecting Controller 0..");
                    controller0.Disconnect();
                }
                if (controller2.IsConnected)
                {
                    H.Disable();
                    Logger.WriteLine($"Disconnecting Controller 2..");
                    controller2.Disconnect();
                }
                Logger.WriteLine($"Finish Program");

            }
        }


    }
}
