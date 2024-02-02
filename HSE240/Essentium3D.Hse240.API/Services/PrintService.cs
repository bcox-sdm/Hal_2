using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static Essentium3D.Hse240.API.gRPC.PrintService;

namespace Essentium3D.Hse240.API.Services
{
    public class PrintService : PrintServiceBase
    {
        private readonly IPrintService _service;
        private readonly IMaintenanceService _MaintenanceserviceHandler;
        private readonly IObservable<Essentium3D.Internal.Domain.Model.PreHeatStatus> _observablePreHeatStatus;
        private readonly IObservable<Essentium3D.Internal.Domain.Model.PrintStatus> _observablePrintStatus;
        private readonly TokenHandler _cancellationTokenSource;
        public PrintService(IPrintService service, ObserversList observableList, IMaintenanceService MaintenanceserviceHandler, TokenHandler cancellationTokenSource)
        {
            _service = service;
            _observablePreHeatStatus = observableList.GetObservable<Essentium3D.Internal.Domain.Model.PreHeatStatus>();
            _observablePrintStatus = observableList.GetObservable<Essentium3D.Internal.Domain.Model.PrintStatus>();
            _MaintenanceserviceHandler = MaintenanceserviceHandler;
            _cancellationTokenSource = cancellationTokenSource;
        }
        public async override Task PreHeat(PreHeatConfiguration request, IServerStreamWriter<PreHeatStatus> responseStream, ServerCallContext context)
        {
            var subscription = _observablePreHeatStatus.Subscribe(async s =>
            {
                try
                {
                    if (!context.CancellationToken.IsCancellationRequested)
                {
                    
                        await responseStream.WriteAsync(new PreHeatStatus
                        {
                            RemaningTimeMinutes = s.RemaningTimeMinutes,
                            StartTime = s.StartTime.ToTimestamp(),
                            TargetTemperature = s.TargetTemperature,
                        });
                    }
                   
                }
                catch (Exception ex)
                { }
            });
            try
            {
                await _service.PreHeat(request.TargetTemperature, context.CancellationToken);
            }
            finally
            {
                subscription.Dispose();
            }
        }
        public async override Task<Empty> IsBedOk(TurnOnOFFFlag request, ServerCallContext context)
        {
            if (request.IsOn is null)
                request.IsOn = false;
            _service.IsBedOk(request.IsOn.Value);

            return new Empty();
        }

        public async override Task<Empty> IsMaterialOk(TurnOnOFFFlag request, ServerCallContext context)
        {
            if (request.IsOn is null)
                request.IsOn = false;
            _service.IsMaterialOk(request.IsOn.Value);
            return new Empty();
        }

        public async override Task<Empty> IsNozzlesOk(TurnOnOFFFlag request, ServerCallContext context)
        {
            if (request.IsOn is null)
                request.IsOn = false;
            _service.IsNozzlesOk(request.IsOn.Value);
            return new Empty();
        }

        public async override Task<Empty> Pause(Empty request, ServerCallContext context)
        {
            await _service.Pause();
            return new Empty();
        }

        public async override Task StartPrinting(StartPrintingMessage request, IServerStreamWriter<PrintStatus> responseStream, ServerCallContext context)
        {
            var subscription = _observablePrintStatus.Subscribe(async s =>
            {
                try
                {
                    await responseStream.WriteAsync(new PrintStatus
                    {
                        TotalLines = s.TotalLines,
                        CurrentLine = s.CurrentLine,
                        File = s.File,
                        Percentage = s.Percentage,
                        ElapsedTime = s.ElapsedTime.ToDuration(),
                        StartTime = s.StartTime.ToTimestamp(),

                    });
                }
                catch (Exception ex)
                { }

            });
            try
            {
                await _service.StartPrinting(request.File);
            }
            finally
            {
                subscription.Dispose();
            }
        }

        public async override Task<Empty> Abort(Empty request, ServerCallContext context)
        {
            await _service.Abort();
            return new Empty();
        }

        public async override Task<Empty> Cancel(Empty request, ServerCallContext context)
        {
            using CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(context.CancellationToken, _cancellationTokenSource.GetValidToken().Token);
            await _MaintenanceserviceHandler.Enter(Internal.Domain.Model.MaintenanceModes.General, linkedCts.Token);
            await _service.Cancel();
            return new Empty();
        }

        public async override Task ResumePrinting(Empty request, IServerStreamWriter<PrintStatus> responseStream, ServerCallContext context)
        {
            var subscription = _observablePrintStatus.Subscribe(async s =>
            {
                try
                {
                    await responseStream.WriteAsync(new PrintStatus
                    {
                        TotalLines = s.TotalLines,
                        CurrentLine = s.CurrentLine,
                        File = s.File,
                        Percentage = s.Percentage,
                        ElapsedTime = s.ElapsedTime.ToDuration(),
                        StartTime = s.StartTime.ToTimestamp(),

                    });
                }
                catch (Exception ex)
                { }

            });
            try
            {
                await _service.ResumePrinting();
            }
            finally
            {
                subscription.Dispose();
            }
        }
    }
}
