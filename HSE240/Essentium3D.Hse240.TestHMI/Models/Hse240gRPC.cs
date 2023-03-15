using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Essentium3D.Hse240.API.gRPC.StartupPrinterService;
using Model_gRPC_Event_Bridge;
using CommonApp;
using Grpc.Core;
using System.Threading;

namespace Essentium3D.Hse240.TestHMI.Models
{
    public class Hse240gRPC
    {
        StartupPrinterServiceClient Client;
        private gRPCEventBridge Bridge;

        private static InitEventProcessor initEventProcessor;

        public Hse240gRPC(StartupPrinterServiceClient client)
        {
            Client = client;

            initEventProcessor = new InitEventProcessor();          // Use temporarily until event processor set up as a service

            Bridge = new gRPCEventBridge("TestHMI");
            Bridge.RestoreSettings();

            InitgRPC();

            initEventProcessor.DoSoftInit();

        }

        private async void InitgRPC()
        { 
            using var call = Client.EventsStream();

            Console.WriteLine("Starting background task to receive messages");
            var readTask = Task.Run(async () =>
            {
                await foreach (var msg in call.ResponseStream.ReadAllAsync())
                {
                    if (msg != null)
                    {
                        Bridge.Process(msg);
                    }
                }
            });

            Console.WriteLine("Starting to send messages");
            while (!Bridge.EventQueue.IsCompleted)      //todo need to complete blocking queue when exiting
            {
                EventsMsg Msg = Bridge.EventQueue.Take();           // Blocking method will wait until data available or terminated

                if (Msg != null)
                    await call.RequestStream.WriteAsync(Msg);
            }

            Console.WriteLine("Disconnecting");
            await call.RequestStream.CompleteAsync();
            await readTask;
        }
    }
}
