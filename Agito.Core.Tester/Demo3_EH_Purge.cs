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

namespace Agito.Core.Tester
{
    static class Demo3_EH_Purge
    {
        private static System.Timers.Timer _axesErrorsTimer;

        public static void Run()
        {
            Logger.WriteLine("DEMO 3 - EH Purge Routine ");
            ConfigureMessenger0(out Messenger messenger0);
            ConfigureMessenger2(out Messenger messenger2);
            ConfigureAxesController0(out Axis E, messenger0);
            ConfigureAxesController2(out Axis H, messenger2);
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
                
                controller2.SetRegister<int>(Controller2_Registers.TEMPERATURE_REFERENCE_H0, tempRef*1000);
                int tempH0 = controller2.GetRegister<int>(Controller2_Registers.TEMPERATURE_H0);
                H.Enable();
                while (tempH0/1000 < tempRef-1)
                {
                    Logger.WriteLine($"H0 = {tempH0 / 1000.0:00.00}C");
                    Thread.Sleep(200);
                    tempH0 = controller2.GetRegister<int>(Controller2_Registers.TEMPERATURE_H0);
                    Logger.ClearLastLine();
                }
                Logger.WriteLine($"H0 = {tempH0 / 1000.0:00.00}C");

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
                H.Disable();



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
                E.Disable();
                H.Disable();

                if (controller0.IsConnected)
                {
                    Logger.WriteLine($"Disconnecting Controller 0..");
                    controller0.Disconnect();
                }
                if (controller2.IsConnected)
                {
                    Logger.WriteLine($"Disconnecting Controller 2..");
                    controller2.Disconnect();
                }
                Logger.WriteLine($"Finish Program");

            }
        }


        private static void ConfigureAxesController0(out Axis e, Messenger messenger)
        {
            e = new Axis(new AxisConfiguration
            {
                Port = "D",
                CNCName = "E",
                MaxAcceleration = 20000,
                MaxDeceleration = 20000,
                EmergencyDeceleration = 20000,
                MaxJerk = 55000,
                UserUnitsNumerator = 85678,
                UserUnitsDenominator = 10000000
            }
           , messenger);
        }


        private static void ConfigureAxesController2(out Axis h, Messenger messenger2)
        {
            h = new Axis(new AxisConfiguration
            {
                Port = "C",
                CNCName = "H1",
                MaxAcceleration = 1000,
                MaxDeceleration = 1000,
                EmergencyDeceleration = 1000,
                MaxJerk = 1000,
                UserUnitsNumerator = 5,
                UserUnitsDenominator = 10000
            }
            , messenger2);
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

        private static void Messenger_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent: {error}");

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
            //messenger.ConnectionErrorEvent += Messenger_ConnectionErrorEvent;
        }

        private static void Messenger1_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent_1: {error}");

        }


        private static void Messenger2_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent_2: {error}");

        }
        /*
        // Event Handlers
        private static void Controller_AxesErrorEvent(object sender, AgitoWrapperEventArgs e)
        {
            Logger.WriteLine($"Axes Error in Module: {e.Module} with Code: {e.Code}");
            switch (e.Code)
            {
                case AgitoWrapperErrorCodes.AXES_ERRORS:
                    break;
            }
        }

        private static void Messenger_MessageErrorEvent(object sender, AgitoWrapperEventArgs e)
        {
            Logger.WriteLine($"Connection Error in Module: {e.Module} with Code: {e.Code}");
            switch (e.Code)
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
        */


    }
}
