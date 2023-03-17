using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.Models.Observers;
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
        private readonly IObservable<Essentium3D.Internal.Domain.Model.PreHeatStatus> _observablePreHeatStatus;
        public PrintService(IPrintService service, ObserversList observablePreHeatStatus) {
            _service = service;
            _observablePreHeatStatus = observablePreHeatStatus.GetObservable<Essentium3D.Internal.Domain.Model.PreHeatStatus>();
        }
        public async override Task PreHeat(PreHeatConfiguration request, IServerStreamWriter<PreHeatStatus> responseStream, ServerCallContext context)
        {
            var subscription = _observablePreHeatStatus.Subscribe(async s =>
            {
                if (!context.CancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        await responseStream.WriteAsync(new PreHeatStatus
                        {
                          RemaningTimeMinutes = s.RemaningTimeMinutes,
                          StartTime= s.StartTime.ToTimestamp(),
                          TargetTemperature= s.TargetTemperature,
                        });
                    }
                    catch(Exception ex)
                    { }
                }
            });
            await _service.PreHeat(request.TargetTemperature, context.CancellationToken);
            subscription.Dispose();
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
    }
}
