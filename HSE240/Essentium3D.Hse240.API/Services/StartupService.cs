using Essentium3D.Hmi240.API.gRPC;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static Essentium3D.Hmi240.API.gRPC.StartupPrinterService;

namespace Essentium3D.Hse240.API.Services
{
    public class StartupService : StartupPrinterServiceBase
    {
        private readonly IPrinterStartupService _printerStartupService;
        public StartupService(IPrinterStartupService printerStartupService) {
            _printerStartupService = printerStartupService;
        }
        public async override Task<Empty> Connect(Empty request, ServerCallContext context)
        {
            _printerStartupService.Connect();
            return new Empty();
        }
    }
}
