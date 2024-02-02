using Common.Events;
using Essentium3D.Hse240.API.gRPC;
using static Essentium3D.Hse240.API.gRPC.StartupPrinterService;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Model;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Essentium3D.Internal.Domain.Enums;
using Model_gRPC_Event_Bridge;

namespace Essentium3D.Hse240.API.Services
{
    public class StartupService : StartupPrinterServiceBase
    {
        private readonly IPrinterStartupService _printerStartupService;
        private readonly IObservable<StatusUpdate> _observableStatus;
        private readonly IObservable<EventsMsg> _observableEventMessages;

        public StartupService(IPrinterStartupService printerStartupService, ObserversList observableStatus)
        {
            _printerStartupService = printerStartupService;
            _observableStatus = observableStatus.GetObservable<StatusUpdate>();
            _observableEventMessages = observableStatus.GetObservable<EventsMsg>();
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
            var subscription = _observableStatus.Subscribe(async s =>
            {
                try
                {
                    if (!context.CancellationToken.IsCancellationRequested)
                    {

                        await responseStream.WriteAsync(new StatusTransicion
                        {
                            EventDate = s.EventDate.ToTimestamp(),
                            CurrentStatus = s.NewState,
                            LastStatus = s.PreviousState
                        });

                    }
                }
                catch { }
            });
            var currentStatus = _printerStartupService.GetCurrentStatus();
            await responseStream.WriteAsync(new StatusTransicion
            {
                EventDate = DateTime.UtcNow.ToTimestamp(),
                CurrentStatus = currentStatus,
                LastStatus = 0
            });

            try
            {
                while (!context.CancellationToken.IsCancellationRequested)
                {
                    await Task.Delay(1000);
                }
            }
            finally
            {

                subscription.Dispose();
            }
        }

        public async override Task EventsStream(IAsyncStreamReader<EventsMsg> requestStream, IServerStreamWriter<EventsMsg> responseStream, ServerCallContext context)
        {
            var cancelationToken = CancellationTokenSource.CreateLinkedTokenSource(context.CancellationToken);

            /* Thread thread = new Thread(() => SendProcess(responseStream, context));
             thread.Name = "BridgeProcessEvents";
             thread.Start();*/

            var subscription = _observableEventMessages.Subscribe(async s =>
            {
                if (context.Status.StatusCode == StatusCode.Unknown)
                {
                    cancelationToken.Cancel();
                    return;
                }

                if (!cancelationToken.Token.IsCancellationRequested)
                {
                    try
                    {
                        if (gRPCEventBridge.LogBridgeTraffic)
                            Common.Logger.WriteDebug($"Msg: Observer write, {s}");
                        await responseStream.WriteAsync(s);
                    }
                    catch
                    {

                    }
                }
            });

            try
            {
                await foreach (var request in requestStream.ReadAllAsync(cancellationToken: cancelationToken.Token))
                {
                    if (gRPCEventBridge.LogBridgeTraffic)
                        Common.Logger.WriteDebug($"Msg: EventsStream Read, Msg: {request}");
                    Hse240.Models.Hse240.Bridge.Process(request);
                }
            }
            finally
            {
                subscription.Dispose();
            }
        }

        private void SendProcess(IServerStreamWriter<EventsMsg> responseStream, ServerCallContext context)
        {

            /*while (!Hse240.Models.Hse240.Bridge.EventQueue.IsCompleted && !context.CancellationToken.IsCancellationRequested)
            try
            {
                while (!Hse240.Models.Hse240.Bridge.EventQueue.IsCompleted && !context.CancellationToken.IsCancellationRequested)
                {
                    EventsMsg Msg = Hse240.Models.Hse240.Bridge.EventQueue.Take();
                    // Blocking method will wait until data available or terminated

                    if (Msg != null)
                        responseStream.WriteAsync(Msg);
                }
            }
            catch (InvalidOperationException ex) 
            {
                System.Diagnostics.Debug.WriteLine($"StartupService Bridge exiting");
            }*/

        }
    }
}
