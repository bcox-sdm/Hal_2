using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static Essentium3D.Hse240.API.gRPC.AdvanceService;

namespace Essentium3D.Hse240.API.Services
{
    public class AdvanceService : AdvanceServiceBase
    {
        private readonly IAdvanceService _advanceService; 
        public AdvanceService(IAdvanceService advanceService)
        {
            _advanceService= advanceService;
        }

        public override async Task<Empty> Jog(JogRequest request, ServerCallContext context)
        {
            await _advanceService.Jog((JogDirection)(int)request.Direction, request.Distance);
            return new Empty();
        }
    }
}
