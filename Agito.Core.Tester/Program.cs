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

            MessagingConfiguration configuration = new MessagingConfiguration()
            {
                AACommControllerType = ControllerType.CI_Master,
                IpAddress = "172.1.1.101"
            };
            Messenger messenger = new Messenger(configuration);
            messenger.MessageErrorEvent += _OnAgitoError;
            messenger.MessageMode = SyncMode.SYNC;
            Axis X = new Axis(PortId.A, messenger);
            Axis Y = new Axis(PortId.B, messenger);
            Axis Z = new Axis(PortId.C, messenger);
            List<Axis> axesList = new List<Axis> { X, Y, Z };
            Controller controller = new Controller(messenger, axesList);
            try
            {
                controller.Connect();

                if(messenger.IsConnected)
                    Task.Run(() => AllStatRead(controller));
                while (!Console.KeyAvailable)
                {
                    AAComm.Services.AACommEventArgs response = messenger.SendMessage(new AAComm.Services.AACommMessage("APosRef"));
                    if (response.IsError)
                    {
                        Logger.WriteLine($"Error on message {response.MsgReceived}");
                        break;
                    }
                    else
                    {

                        Logger.WriteLine($"Testing AllStat Mutex APosRef = {response.MsgReceived}");
                    }
                        
                }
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

        private static void _OnAgitoError(object sender, AgitoWrapperEventArgs e)
        {
            //Logger.WriteLine($"Error in Agito Message");
            throw new Exception(e.Module);
        }

        private static void AllStatRead(Controller controller)
        {
            for (int i = 0; i < 10; i++)
            {
                controller.RequestAllStat();
                Logger.WriteLine($": X Position = {controller.AllStat.A.Pos}");
                Logger.WriteLine($": Y Position = {controller.AllStat.B.Pos}");
                Logger.WriteLine($": Z Position = {controller.AllStat.C.Pos}");
                Thread.Sleep(100);
            }

        }
    }
}
