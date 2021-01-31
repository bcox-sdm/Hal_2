using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Corner;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;
using Essentium3D.Agito.Core.Segments;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Core;

namespace Agito.Core.Tester
{
    static class Demo6_CNC_Segments
    {
        public static void Run()
        {
            Logger.WriteLine("DEMO 6 - CNC Segments");
            Configurations.ConfigureMessenger0(out Messenger messenger);
            Configurations.ConfigureAxesXY(out Axis X0, out Axis Y0, messenger);
            List<Axis> axesList = new List<Axis> { X0, Y0 };
            //axesList.ForEach(axis => axis.ParameterLimitsEvent += Axis_ParameterLimitsEvent);
            //Controller Configuration
            Controller controller = new Controller(messenger, axesList);




            try
            {

                //Main Program

                if (!controller.Connect())
                    throw new Exception("Not Possible to connect to controllers");

                controller.ResetAxes();
                if (!controller.CheckAxesConnected())
                    throw new Exception("One of the axis is not connected");

                //ConfigureLogger(controller);
                //controller.DataLogger.LogFileName = Environment.CurrentDirectory + $"\\LogFile_{DateTime.Now.ToString("yyyy-dd-M--HH-mm")}.txt";
                //controller.DataLogger.StartUploadTimer();
                //load initial configuration
                Logger.WriteLine($"Downloading Parameters to Axes...");
                controller.AxesList.ForEach(axis => axis.DownloadParameters(axis.InitialConfiguration));


                Logger.WriteLine($"Checking Commutation..");
                if (!controller.AxesList.All(axis => axis.IsCommutated))
                    throw new Exception("One of the axis is not commutated");

                Logger.WriteLine($"Reseting Axes..");
                controller.ResetAxes();
                Logger.WriteLine($"Checking if all Axes are Ok..");
                if (!controller.AxesList.All(axis => axis.NoFault))
                    throw new Exception("One of the axis has a fault");

                Logger.WriteLine($"Starting Homing...");
                X0.Home();
                Y0.Home();
                Logger.WriteLine($"Waiting for Homing...");
                while (controller.AxesList.Any(axis => axis.IsHomeInProgress))
                {
                    Logger.WriteLine($"X: {X0.HomingStat}, Y: {Y0.HomingStat}");
                    Thread.Sleep(200);
                    Logger.ClearLastLine();
                }
                Logger.WriteLine($"X: {X0.HomingStat}, Y: {Y0.HomingStat}");
                if (controller.AxesList.Any(axis => axis.IsHomeError))
                    throw new Exception("One of the axis has home error");
                if (!controller.AxesList.Any(axis => axis.IsHomeSuccesful))
                    throw new Exception("Unknown Home Error");
                Logger.WriteLine($"Succesful Home");

                X0.Disable();
                Y0.Disable();
                X0.SetPositionLimits(X0.InitialConfiguration.MinPositionLimit, X0.InitialConfiguration.MaxPositionLimit);
                Y0.SetPositionLimits(Y0.InitialConfiguration.MinPositionLimit, Y0.InitialConfiguration.MaxPositionLimit);
                X0.SetPosition(X0.InitialConfiguration.HomePosition);
                Y0.SetPosition(Y0.InitialConfiguration.HomePosition);


                //*****************************************************************************************
                // Configure CNC 
                //*****************************************************************************************
                ConfigureCNC(controller, new List<Axis> { X0, Y0 }); //cnc axis is usually a subset of controller 0 axes

                //*****************************************************************************************
                // Create List of Segments to preload CNC buffer and preload with initial configuration
                //*****************************************************************************************
                List<CNCSegment> segmentsList = new List<CNCSegment>();
                LoadPathConfiguration(segmentsList, controller, X0, Y0);

                //*****************************************************************************************
                // Load CNC Motions
                //*****************************************************************************************
                LoadCNCMotion(segmentsList, controller, X0, Y0);

                //*****************************************************************************************
                // Save Segments as UserProgram format
                //*****************************************************************************************
                string fullFileName = "Demo6-CNC-Segments-Code.pup";
                File.Delete(fullFileName);
                using (StreamWriter w = File.AppendText(fullFileName))
                {
                    w.WriteLine(CNCSegmentTypes.Get_T7_SetInitialPositions(controller.CNCA.GetPortIds(),
                                                                           new int[] { 0, 0 }).ToUserProgram());
                    w.WriteLine(UserProgram.ConvertToUserProgram(segmentsList));
                }

                //*****************************************************************************************
                // Clear and Preload CNC
                //*****************************************************************************************
                controller.CNCA.Clear();
                controller.CNCA.InvolvedAxes.ForEach(a => a.Enable());
                Logger.WriteLine($"Initial Buffer size: {controller.CNCA.FreeSpace}");
                int[] initialPositions = controller.CNCA.PushInitialPosition();
                controller.CNCA.PushMultipleSegments(segmentsList);
                Logger.WriteLine($"Final Buffer size after loading: {controller.CNCA.FreeSpace}");


                //*****************************************************************************************
                // Start CNC
                //*************************************************************************************
                int i = 0;
                controller.CNCA.InvolvedAxes.ForEach(a => a.SetPosition(initialPositions[i++], true));
                controller.CNCA.Start();

                //*****************************************************************************************
                // Monitor CNC Status
                //*************************************************************************************
                while (X0.IsInMotion || Y0.IsInMotion || controller.CNCA.CNC_FIFO_MotionStatus == CNCFIFOMotionStatus.IN_MOTION)
                {
                    Logger.WriteLine($"X Pos:{X0.Position:00.00} Vel:{X0.Velocity:00.00}, Y Pos:{Y0.Position:00.00} Vel:{Y0.Velocity:00.00}");
                    Logger.WriteLine($"Buffer Size: {controller.CNCA.FreeSpace}");
                    Thread.Sleep(100);
                    Logger.ClearLastLine();
                    Logger.ClearLastLine();
                }
                Logger.WriteLine($"X Pos:{X0.Position:00.00} Vel:{X0.Velocity:00.00}, Y Pos:{Y0.Position:00.00} Vel:{Y0.Velocity:00.00}");
                Logger.WriteLine($"Buffer Size: {controller.CNCA.FreeSpace}");
                // Uncomment to see the UserProgram
                //Process.Start("notepad.exe", fullFileName);

                Logger.WriteLine($"Finished");
                //Process.Start("notepad.exe", controller.DataLogger.LogFileName);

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
                if (controller.IsConnected)
                {
                    controller.AxesList.ForEach(a => a.Disable());
                    Logger.WriteLine($"Disconnecting..");
                    controller.Disconnect();
                }
                Logger.WriteLine($"Finish Program Press Enter to End");

                Console.ReadLine();

            }

        }

        private static void LoadCNCMotion(List<CNCSegment> segmentsList, Controller controller, Axis x0, Axis y0)
        {
            List<int[]> positions = new List<int[]>
            {
                new int[]{ x0.ConvertToCounts(300), y0.ConvertToCounts(0)},
                new int[]{ x0.ConvertToCounts(300), y0.ConvertToCounts(300)},
                new int[]{ x0.ConvertToCounts(0), y0.ConvertToCounts(300)},
                new int[]{ x0.ConvertToCounts(0), y0.ConvertToCounts(0)}
            };
            List<PortId> x0y0PortIds = controller.CNCA.GetPortIds();
            int feedrate = x0.ConvertToCounts(500);
            int endVelocity = 0;
            foreach (int[] pos in positions)
            {
                segmentsList.Add(CNCSegmentTypes.Get_T1_LinearMotion(x0y0PortIds, pos, feedrate, endVelocity));
            }

        }

        /// <summary>
        /// https://itexico.atlassian.net/wiki/spaces/E3/pages/906592502/CNC-+Gcode+to+Segments+Conversion#Initialization-of-CNC-segments-before-conversion
        /// </summary>
        /// <param name="segmentsList"></param>
        /// <param name="controller"></param>
        /// <param name="x0"></param>
        /// <param name="y0"></param>
        private static void LoadPathConfiguration(List<CNCSegment> segmentsList, Controller controller, Axis x0, Axis y0)
        {
            if (segmentsList == null)
                segmentsList = new List<CNCSegment>();
            int accelDecel = x0.ConvertToCounts(x0.Acceleration); // On CNC everything is counts, use X0 for conversion units for vector configurations
            segmentsList.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(speedPercentInternal: 100, vectorAccel: accelDecel, vectorDecel: accelDecel, vectorJerk: JerkType.No_Jerk));
            segmentsList.Add(CNCSegmentTypes.Get_T6_SetCornerParameter(type: CornerType.ARC, radiusMethod: RadiusMethod.Direcly,
                                                                       radiusOrError: RadiusOrError.MaximalError, axisAccel: 0,
                                                                       minimalAngleForCorner: 5, axisAccelLimitType: AxisAccelerationLimitType.Avoid));

            int[] maxJumpVels = new int[] { x0.ConvertToCounts(x0.InitialConfiguration.JumpVelocity), y0.ConvertToCounts(y0.InitialConfiguration.JumpVelocity) };
            //segmentsList.Add(CNCSegmentTypes.Get_T15_SetMaximalVelocityJumpParameters(involvedAxes: controller.CNCA.GetPortIds(), maxVel: maxJumpVels, jumpMode: VelocityJumpMode.ApplyJumpMode));

            int[] maxAxesAccel = new int[] { x0.ConvertToCounts(y0.MaxAcceleration), y0.ConvertToCounts(y0.MaxAcceleration) };
            segmentsList.Add(CNCSegmentTypes.Get_T16_SetAxesMaximalAcceleration(involvedAxes: controller.CNCA.GetPortIds(), maxAccel: maxAxesAccel));
        }

        private static void ConfigureCNC(Controller controller, List<Axis> cncAxes)
        {
            controller.CNCA.InvolvedAxes = cncAxes; // Always Set Involved Axes
            controller.CNCA.StepMode = ON_OFF.OFF;
            controller.CNCA.Percents = 100;
        }

        private static void ConfigureLogger(Controller controller)
        {
            controller.DataLogger.Gap = 10;
            controller.DataLogger.LogMode = LoggerMode.FULL_PAUSE;
            controller.DataLogger.UploadRefreshPeriod = 100;
            controller.DataLogger.ConfigureLoggerDefault(controller.AxesList);
        }

        private static void ConfigureAxes(out Axis x, out Axis y, Messenger messenger)
        {
            x = new Axis(new AxisConfiguration
            {
                Port = "A",
                CNCName = "X",
                MaxAcceleration = 22000,
                MaxDeceleration = 22000,
                EmergencyDeceleration = 20000,
                MaxJerk = 55000,
                UserUnitsNumerator = 1,
                UserUnitsDenominator = 1000
            }
           , messenger);
            x.JumpVelocity = 15;
            y = new Axis(new AxisConfiguration
            {
                Port = "B",
                CNCName = "Y",
                MaxAcceleration = 22000,
                MaxDeceleration = 22000,
                EmergencyDeceleration = 20000,
                MaxJerk = 55000,
                UserUnitsNumerator = 1,
                UserUnitsDenominator = 1000
            }
            , messenger);
            y.JumpVelocity = 15;
        }

        private static void ConfigureMessenger(out Messenger messenger)
        {
            MessagingConfiguration configuration = new MessagingConfiguration()
            {
                AACommControllerType = ControllerType.AGM800,
                IpAddress = "172.1.1.101"
            };
            messenger = new Messenger(configuration);
            messenger.MessageMode = SyncMode.SYNC;
            messenger.MessageErrorEvent += Messenger_MessageErrorEvent;
            //messenger.ConnectionErrorEvent += Messenger_ConnectionErrorEvent;
        }

        private static void Messenger_MessageErrorEvent(object sender, string error)
        {
            Logger.WriteLine($"MessageErrorEvent: {error}");

        }
    }
}
