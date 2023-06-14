using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using static Essentium3D.Hse240.API.gRPC.StartupPrinterService;
using CommonApp;
using Model_gRPC_Event_Bridge;
using Grpc.Core;
using System.Threading;

namespace Essentium3D.Hse240.TestHMI.Models
{
    public class Hse240gRPC
    {
        AsyncDuplexStreamingCall<EventsMsg, EventsMsg> Call;
        private gRPCEventBridge Bridge;

        public Hse240gRPC(StartupPrinterServiceClient client, gRPCEventBridge bridge)
        {
            Call = client.EventsStream();
            if (Call != null)
            {
                Bridge = bridge;

                InitgRPC();
            }
        }

        private void InitgRPC()
        { 
            Console.WriteLine("Starting background task to receive messages");

            var ReadThread = new Thread(async () =>
            {
               
                System.Diagnostics.Debug.WriteLine($"InitgRPC");
                while (true)
                {
                    try
                    {
                        while (await Call.ResponseStream.MoveNext())
                        {
                            var msg = Call.ResponseStream.Current;
                            System.Diagnostics.Debug.WriteLine($"InitgRPC, msg");
                            if (msg != null)
                            {
                                Bridge.Process(msg);
                            }
                        }
                    }catch(Exception e)
                    {
                        await Task.Delay(1000);
                        //TODO: Log the client error 

                    }

                }
            });
            ReadThread.Name = "HMIReceive";
            ReadThread.Start();

            Console.WriteLine("Starting to send messages");

            var WriteThread = new Thread(async () =>
            {
                try
                {
                    while (!Bridge.EventQueue.IsCompleted)      //todo need to complete blocking queue when exiting
                    {
                        EventsMsg Msg = Bridge.EventQueue.Take();           // Blocking method will wait until data available or terminated

                        if (Msg != null)
                            await Call.RequestStream.WriteAsync(Msg);
                    }
                }
                catch (InvalidOperationException) 
                {
                    System.Diagnostics.Debug.WriteLine("Bridge InvalidOperationException");
                }

                Console.WriteLine("Disconnecting");
                await Call.RequestStream.CompleteAsync();
                ReadThread.Join();
            });
            WriteThread.Name = "HMISend";
            WriteThread.Start();
        }
    }
}
