using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Model;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Stateless;
using Model_gRPC_Event_Bridge;
using static Essentium3D.Hse240.API.gRPC.StartupPrinterService;
using System.Collections.Concurrent;

using Common;
using CommonApp;
using System.Diagnostics;

namespace Essentium3D.Hse240.API.Services
{
    public class StartupService : StartupPrinterServiceBase
    {
        private readonly IPrinterStartupService _printerStartupService;
        private readonly IObservable<StatusUpdate> _observableStatus;
        private static InitEventProcessor initEventProcessor;
        private static gRPCEventBridge Bridge;

        public StartupService(IPrinterStartupService printerStartupService, ObserversList observableStatus)
        {
            _printerStartupService = printerStartupService;
            _observableStatus = observableStatus.GetObservable<StatusUpdate>();

            initEventProcessor = new InitEventProcessor();

            Bridge = new gRPCEventBridge("Hse240");
            Bridge.RestoreSettings();

            initEventProcessor.DoSoftInit();
        }
        public async override Task<Empty> Connect(Empty request, ServerCallContext context)
        {
            _printerStartupService.Connect();
            return new Empty();
        }

        public async override Task<Empty> ContinueConnecting(Empty request, ServerCallContext context)
        {
            _printerStartupService.ContinueConnecting();
            return new Empty();
        }

        public async override Task<Empty> EnableHV(AutomaticProcessDecisions request, ServerCallContext context)
        {
            if (request.GoToStandBy is null)
                request.GoToStandBy = false;
            _printerStartupService.EnableHV(request.GoToStandBy.Value);
            return new Empty();
        }

        public async override Task<Empty> Commute(AutomaticProcessDecisions request, ServerCallContext context)
        {
            if (request.GoToStandBy is null)
                request.GoToStandBy = false;
            _printerStartupService.Commute(request.GoToStandBy.Value);
            return new Empty();
        }

        public async override Task<Empty> Home(Empty request, ServerCallContext context)
        {
            _printerStartupService.Home();
            return new Empty();
        }

        public async override Task StateChange(Empty request, IServerStreamWriter<StatusTransicion> responseStream, ServerCallContext context)
        {
            var subscription=  _observableStatus.Subscribe(async s =>
            {
                if (!context.CancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        await responseStream.WriteAsync(new StatusTransicion
                        {
                            EventDate = s.EventDate.ToTimestamp(),
                            CurrentStatus = s.NewState,
                            LastStatus = s.PreviousState
                        });
                    }
                    catch { }
                }
            });
            var currentStatus = _printerStartupService.GetCurrentStatus();
            await responseStream.WriteAsync(new StatusTransicion
            {
                EventDate = DateTime.UtcNow.ToTimestamp(),
                CurrentStatus = currentStatus,
                LastStatus = 0
            });

            while (!context.CancellationToken.IsCancellationRequested)
            {
                await Task.Delay(1000);
            }

            subscription.Dispose();
        }

        public async override Task EventsStream(IAsyncStreamReader<EventsMsg> requestStream, IServerStreamWriter<EventsMsg> responseStream, ServerCallContext context)
        {
            Thread thread = new Thread(() => SendProcess(responseStream, context));
            thread.Name = "BridgeProcessEvents";
            thread.Start();

            await foreach (var request in requestStream.ReadAllAsync())
            {
                Bridge.Process(request);
            }
        }

        private void SendProcess(IServerStreamWriter<EventsMsg> responseStream, ServerCallContext context)
        {
            while (!Bridge.EventQueue.IsCompleted && !context.CancellationToken.IsCancellationRequested)
            {
                EventsMsg Msg = Bridge.EventQueue.Take();           // Blocking method will wait until data available or terminated

                if (Msg != null)
                    responseStream.WriteAsync(Msg);
            }
        }
    }
}
