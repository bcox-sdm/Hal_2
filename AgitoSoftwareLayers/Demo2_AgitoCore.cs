using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Core;

namespace AgitoSoftwareLayers
{
    public static class Demo2_AgitoCore
    {
        public static void Run()
        {
            Messenger messenger = new Messenger();
            Axis x, y;
            Controller controller;

            messenger.MessageMode = SyncMode.SYNC;
            messenger.AACommControllerType = ControllerType.AGM800;
            messenger.IpAddress = "172.1.1.101";

            x = new Axis(new AxisConfiguration
            {
                Port = "A",
                CNCName = "X",
                MaxAcceleration = 20000,
                MaxDeceleration = 20000,
                EmergencyDeceleration = 20000,
                MaxJerk = 55000,
                UserUnitsNumerator = 1,
                UserUnitsDenominator = 1000,
                HomePosition = 0,
                MinPositionLimit = 0,
                MaxPositionLimit = 400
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
                UserUnitsDenominator = 1000,
                HomePosition = 0,
                MinPositionLimit = 0,
                MaxPositionLimit = 500
            }
            , messenger);

            List<Axis> axesList = new List<Axis> { x, y };
            controller = new Controller(messenger, axesList);

            try
			{
                controller.Connect();
                x.Home();
                y.Home();
                while (x.IsHomeInProgress | y.IsHomeInProgress)
                {
                    Console.WriteLine($"x: {x.HomingStat}, y:{y.HomingStat}");
                    Thread.Sleep(500);
                }
                x.Disable();
                y.Disable();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
			{
                if (controller.IsConnected)
                    controller.Disconnect();
            }
            Console.ReadKey();
        }
    }
}
