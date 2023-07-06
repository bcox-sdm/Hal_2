using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Model.Config;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static Essentium3D.Hse240.API.gRPC.RecoveryService;

namespace Essentium3D.Hse240.API.Services
{
    public class RecoveryService : RecoveryServiceBase
    {

        private readonly IRecoveryService _RecoveryService;

        public RecoveryService(IRecoveryService RecoveryService)
        {
            _RecoveryService = RecoveryService;
        }

        public async override Task<Empty> TryRecover(Empty request, ServerCallContext context)
        {

            await _RecoveryService.TryRecover(true);
            return new Empty();
        }

        public async override Task<Empty> TryRecoverWithOutChangeState(Empty request, ServerCallContext context)
        {
            await _RecoveryService.TryRecover(false);
            return new Empty();
        }

        public async override Task<Empty> ResetAxes(Empty request, ServerCallContext context)
        {
            await _RecoveryService.ResetAxes();
            return new Empty();
        }
    }
}
