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
            Axis X = new Axis(PortId.A, messenger);
            Axis Y = new Axis(PortId.B, messenger);
            Axis Z = new Axis(PortId.C, messenger);
            List<Axis> axesList = new List<Axis> { X, Y, Z };
            foreach (Axis axis in axesList)
            {
                axis.ParameterLimitsEvent += Axis_ParameterLimitsEvent;
            }

            //Controller Configuration
            Controller controller = new Controller(messenger, axesList);

            //Main Program
            try
            {
                controller.Connect();
                Logger.WriteLine("Starting AllStat");
                controller.StartAllStatTimer();
                Logger.WriteLine("AllStat Running...");
                Console.ReadLine();
            }
            catch(Exception ex)
            {
                Logger.WriteLine(ex.ToString());
            }
            finally
            {
                if(messenger.IsConnected)
                    controller.Disconnect();
            }
            Console.ReadLine();
        }


        // Event Handlers
        private static void Messenger_MessageErrorEvent(object sender, AgitoWrapperEventArgs e)
        {
            Logger.WriteLine($"Connection Error in Module: {e.Module} with Code: {e.Code}");
        }

        private static void Axis_ParameterLimitsEvent(object sender, EventArgs e)
        {
            Logger.WriteLine($"Parameters List Error: {e}");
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
