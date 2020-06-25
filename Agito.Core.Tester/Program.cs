using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Core.Enum;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;

namespace Essentium3D.Agito.Core.ConsoleTester
{
    class Program
    {
        
        static void Main(string[] args)
        {
            //Messenger Configuration
            MessagingConfiguration configuration = new MessagingConfiguration()
            {
                AACommControllerType = ControllerType.CI_Master,
                IpAddress = "172.1.1.101"
            };
            Messenger messenger = new Messenger(configuration);
            messenger.MessageMode = SyncMode.SYNC;
            messenger.MessageErrorEvent += Messenger_MessageErrorEvent;
            messenger.ConnectionErrorEvent += Messenger_ConnectionErrorEvent;

            //Axes Configuration
            Axis X = new Axis(new AxisConfiguration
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
            Axis Y = new Axis(new AxisConfiguration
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
            //Do not use Z yet
            Axis Z = new Axis(new AxisConfiguration
            {
                Port = "C",
                CNCName = "Z",
                MaxAcceleration = 2000,
                MaxDeceleration = 2000,
                EmergencyDeceleration = 2000,
                MaxJerk = 5000,
                UserUnitsNumerator = 5,
                UserUnitsDenominator = 10000
            }
            , messenger);

            List<Axis> axesList = new List<Axis> { X, Y};
            axesList.ForEach(axis => axis.ParameterLimitsEvent += Axis_ParameterLimitsEvent);

            //Controller Configuration
            Controller controller = new Controller(messenger, axesList);
            controller.AxesErrorEvent += Controller_AxesErrorEvent;

            //Main Program
            try
            {
                controller.Connect();
                //load initial configuration
                Logger.WriteLine($"Downloading Parameters to Axes...");
                controller.AxesList.ForEach(axis => axis.DownloadParameters(axis.InitialConfiguration));
                Logger.WriteLine($"Waiting for AllStat..");
                while (!controller.IsAllStatValid)
                    Thread.Sleep(500);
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

                Thread.Sleep(500); //Wait to clear previous HomeStat

                Logger.WriteLine($"Waiting for Homing...");
                while(controller.AxesList.Any(axis => axis.IsHomeInProgress))
                {
                    controller.AxesList.ForEach(axis => Logger.WriteLine($"{axis.CNCName} homming step {System.Enum.GetName(typeof(HomingStatType), axis.StatusParams.HomingStat)}"));
                    Thread.Sleep(500);
                }
                if(controller.AxesList.Any(axis => axis.IsHomeError))
                    throw new Exception("One of the axis has home error");
                if (!controller.AxesList.Any(axis => axis.IsHomeSuccesful))
                    throw new Exception("Unknown Home Error");
                Logger.WriteLine($"Succesful Home");
                X.Disable();
                Y.Disable();
                X.SetPosition(0);
                Y.SetPosition(0);


            }
            catch(Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
            finally
            {

                
                if (messenger.IsConnected)
                {
                    Logger.WriteLine($"Disconnecting..");
                    controller.Disconnect();
                }
                Logger.WriteLine($"Finish Program");

            }
            Console.ReadLine();
        }

        private static void Controller_AxesErrorEvent(object sender, AgitoWrapperEventArgs e)
        {
            Logger.WriteLine($"Axes Error in Module: {e.Module} with Code: {e.Code}");
            if (e.Code == AgitoWrapperErrorCodes.AXES_CONNECTION_ERROR)
                throw new Exception("Critical Error one of the Axis is disconnected from the CI controller");
        }


        // Event Handlers
        private static void Messenger_MessageErrorEvent(object sender, AgitoWrapperEventArgs e)
        {
            Logger.WriteLine($"Connection Error in Module: {e.Module} with Code: {e.Code}");
        }

        private static void Axis_ParameterLimitsEvent(object sender, AgitoWrapperEventArgs e)
        {
            Logger.WriteLine($"Parameters Limits Error in Module: {e.Module} with Code: {e.Code}");
        }

        private static void Messenger_ConnectionErrorEvent(object sender, AgitoWrapperEventArgs e)
        {
            Logger.WriteLine($"Connection Error in Module: {e.Module} with Code: {e.Code}");
        }

        private static void _OnAgitoError(object sender, AgitoWrapperEventArgs e)
        {
            //Logger.WriteLine($"Error in Agito Message");
            throw new Exception(e.Module);
        }



    }
}
