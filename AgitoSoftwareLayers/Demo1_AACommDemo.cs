using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AAComm;
using AAComm.Services;
using AAComm.Shared;

namespace AgitoSoftwareLayers
{
    public static class Demo1_AACommDemo
    {
        public static void Run()
        {
            CommAPI commAPI = new CommAPI();
            try
			{
                ConnectionData connectionData = new ConnectionData
                {
                    ControllerType = ControllerIdentityContainer.CiMa02Id,
                    CommChannelType = ChannelType.Ethernet,
                    ET_IP_1 = Convert.ToInt32(172),
                    ET_IP_2 = Convert.ToInt32(1),
                    ET_IP_3 = Convert.ToInt32(1),
                    ET_IP_4 = Convert.ToInt32(101),
                };

                commAPI.StartAACommServer();
                ConnectResult connectResult = commAPI.Connect(connectionData);

                if (connectResult != ConnectResult.Success)
                    throw new Exception("Connection Error");

                var response = commAPI.SendReceive(new AACommMessage("AHomingOn = 1"));
                Console.WriteLine($"{response.MsgSent}: {response.MsgReceived}");
                if (response.IsError)
                    throw new Exception("Homing On Error");

                int homingStat = 0;
                while (homingStat != 100 | homingStat < 0)
                {
                    response = commAPI.SendReceive(new AACommMessage("AHomingStat"));
                    Console.WriteLine($"{response.MsgSent}: {response.MsgReceived}");
                    if (response.IsError)
                        throw new Exception("HomingStat Error");
                    int.TryParse(response.MsgReceived, out homingStat);
                    Thread.Sleep(500);
                }

                response = commAPI.SendReceive(new AACommMessage("AMotorOn = 0"));
                Console.WriteLine($"{response.MsgSent}: {response.MsgReceived}");


            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.ToString());
            }
            finally
			{
                if (commAPI.IsConnected)
                    commAPI.Disconnect();
                commAPI.CloseAACommServer();
            }
            Console.ReadKey();
        }
    }
}
