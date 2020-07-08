using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Enum;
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

namespace Agito.Core.Tester
{
    static class Demo1_XY_Motion
    {
        private static Task mainLoopTask;
        private static CancellationTokenSource source = new CancellationTokenSource();
        private static CancellationToken cancellationToken;



        public static void Run()
        {
            Logger.WriteLine("DEMO 1 - XY Home-Jog-Move Relative");
            ConfigureMessenger(out Messenger messenger);
            ConfigureAxes(out Axis X, out Axis Y, messenger);
            List<Axis> axesList = new List<Axis> { X, Y };
            axesList.ForEach(axis => axis.ParameterLimitsEvent += Axis_ParameterLimitsEvent);
            //Controller Configuration
            Controller controller = new Controller(messenger, axesList);
            controller.AxesErrorEvent += Controller_AxesErrorEvent;



            try
            {
                cancellationToken = source.Token;
                Action p = () =>
                   {
                    //Main Program

                    if (!controller.Connect())
                           throw new Exception("Not Possible to connect to controllers");
                       controller.WaitNewAllStat();

                       if (!controller.CheckAxesConnected())
                           throw new Exception("One of the axis is not connected");

                    //load initial configuration
                    Logger.WriteLine($"Downloading Parameters to Axes...");
                       controller.AxesList.ForEach(axis => axis.DownloadParameters(axis.InitialConfiguration));
                       Logger.WriteLine($"Waiting for AllStat..");

                       controller.WaitNewAllStat();
                       Logger.WriteLine($"Checking Commutation..");
                       if (!controller.AxesList.All(axis => axis.IsCommutated))
                           throw new Exception("One of the axis is not commutated");

                       Logger.WriteLine($"Reseting Axes..");
                       controller.ResetAxes();
                       Logger.WriteLine($"Checking if all Axes are Ok..");
                       if (!controller.AxesList.All(axis => axis.NoFault))
                           throw new Exception("One of the axis has a fault");

                       Logger.WriteLine($"Starting Homing...");
                       X.Home();
                       Y.Home();
                       Logger.WriteLine($"Waiting for Homing...");
                       while (controller.AxesList.Any(axis => axis.IsHomeInProgress))
                       {
                           Logger.WriteLine($"X: {X.StatusParams.HomingStat}, Y: {Y.StatusParams.HomingStat}");
                           Thread.Sleep(200);
                           Logger.ClearLastLine();
                       }
                       Logger.WriteLine($"X: {X.StatusParams.HomingStat}, Y: {Y.StatusParams.HomingStat}");
                       if (controller.AxesList.Any(axis => axis.IsHomeError))
                           throw new Exception("One of the axis has home error");
                       if (!controller.AxesList.Any(axis => axis.IsHomeSuccesful))
                           throw new Exception("Unknown Home Error");
                       Logger.WriteLine($"Succesful Home");

                       X.Disable();
                       Y.Disable();
                       X.SetPosition(0);
                       Y.SetPosition(0);
                       X.SetPositionLimits(0, 100.0);
                       Y.SetPositionLimits(0, 100.0);

                       Logger.WriteLine($"Starting Jogging on X:10mm/s and Y:5mm/s");
                       X.JogVelocity(Directions.POSITIVE, speed: 5);
                       Y.JogVelocity(Directions.POSITIVE, speed: 5);
                       for (int i = 0; i < 5; ++i)
                       {
                           Logger.WriteLine($"X Pos:{X.Position:00.00} Vel:{X.Velocity:00.00}, Y Pos:{Y.Position:00.00} Vel:{Y.Velocity:00.00}");
                           Thread.Sleep(1000);
                           Logger.ClearLastLine();
                       }
                       X.Stop();
                       Y.Stop();
                       Logger.WriteLine($"X Pos:{X.Position:00.00} Vel:{X.Velocity:00.00}, Y Pos:{Y.Position:00.00} Vel:{Y.Velocity:00.00}");
                       controller.WaitNewAllStat();
                       while (X.IsInMotion || Y.IsInMotion)
                       {
                           Thread.Sleep(100);
                       }

                       Logger.WriteLine($"Starting X Abs Move to 10mm and Y 20mm");
                       X.MoveAbsolute(position: 10, speed: 10);
                       Y.MoveAbsolute(position: 20, speed: 10);
                       controller.WaitNewAllStat();
                       while (X.IsInMotion || Y.IsInMotion)
                       {
                           Logger.WriteLine($"X Pos:{X.Position:00.00} Vel:{X.Velocity:00.00}, Y Pos:{Y.Position:00.00} Vel:{Y.Velocity:00.00}");
                           Thread.Sleep(500);
                           Logger.ClearLastLine();
                       }

                       Logger.WriteLine($"X Pos:{X.Position:00.00} Vel:{X.Velocity:00.00}, Y Pos:{Y.Position:00.00} Vel:{Y.Velocity:00.00}");
                       Logger.WriteLine($"Finished");

                   };
                mainLoopTask = Task.Run(p, cancellationToken);
                while(!Console.KeyAvailable)
                {
                    Thread.Sleep(500);
                }
                source.Cancel();
            }
            catch (Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
            finally
            {
                controller.AxesList.ForEach(a => a.Disable());
                if (messenger.IsConnected)
                {
                    Logger.WriteLine($"Disconnecting..");
                    controller.Disconnect();
                }
                Logger.WriteLine($"Finish Program");

            }
            Console.ReadLine();
        }


        private static void ConfigureAxes(out Axis x, out Axis y, Messenger messenger)
        {
            x = new Axis(new AxisConfiguration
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
            y = new Axis(new AxisConfiguration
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
        }

        private static void ConfigureMessenger(out Messenger messenger)
        {
            MessagingConfiguration configuration = new MessagingConfiguration()
            {
                AACommControllerType = ControllerType.CI_Master,
                IpAddress = "172.1.1.101"
            };
            messenger = new Messenger(configuration);
            messenger.MessageMode = SyncMode.SYNC;
            messenger.MessageErrorEvent += Messenger_MessageErrorEvent;
            messenger.ConnectionErrorEvent += Messenger_ConnectionErrorEvent;
        }



        // Event Handlers
        private static void Controller_AxesErrorEvent(object sender, AgitoWrapperEventArgs e)
        {
            Logger.WriteLine($"Axes Error in Module: {e.Module} with Code: {e.Code}");
            switch (e.Code)
            {
                case AgitoWrapperErrorCodes.AXES_ERRORS:
                    source.Cancel();
                    break;
            }
        }

        private static void Messenger_MessageErrorEvent(object sender, AgitoWrapperEventArgs e)
        {
            Logger.WriteLine($"Connection Error in Module: {e.Module} with Code: {e.Code}");
            switch(e.Code)
            {
                case AgitoWrapperErrorCodes.MESSAGE_ERROR:
                    source.Cancel();
                    break;
            }
        }

        private static void Axis_ParameterLimitsEvent(object sender, AgitoWrapperEventArgs e)
        {
            Logger.WriteLine($"Parameters Limits Error in Module: {e.Module} with Code: {e.Code}");
        }

        private static void Messenger_ConnectionErrorEvent(object sender, AgitoWrapperEventArgs e)
        {
            Logger.WriteLine($"Connection Error in Module: {e.Module} with Code: {e.Code}");
        }


    }
}
