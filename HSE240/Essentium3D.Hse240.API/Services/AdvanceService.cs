using Common.Events;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static Essentium3D.Hse240.API.gRPC.AdvanceService;
using HomeAxis = Essentium3D.Internal.Domain.Enums.HomeAxis;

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

        public override async Task<Empty> Home(HomeRequest request, ServerCallContext context)
        {
            await _advanceService.Home((HomeAxis)(int)request.Axis);
            return new Empty();
        }

        public override  async Task<Empty> Extrude(JogExtruderRequest request, ServerCallContext context)
        {
            await _advanceService.Extrude(request.Velocity,request.Distance,request.Toolhead);
            return new Empty();
        }

        public override async Task<Empty> Retract(JogExtruderRequest request, ServerCallContext context)
        {
            await _advanceService.Retract(request.Velocity, request.Distance, request.Toolhead);
            return new Empty();
        }

        public override async Task<Empty> MoveToPosition(Position request, ServerCallContext context)
        {
            await _advanceService.MoveToPosition(request.X, request.Y, request.Z);
            return new Empty();
        }

        public override async Task<Empty> UpdateT0Offset(UpdateOffset request, ServerCallContext context)
        {
            await _advanceService.UpdateT0Offset(request.Ammount,request.IsIncrement);
            return new Empty();
        }

        public override async Task<Empty> UpdateT1Offset(UpdateOffset request, ServerCallContext context)
        {
            await _advanceService.UpdateT1Offset(request.Ammount, request.IsIncrement);
            return new Empty();
        }

        public override async Task<Empty> ForceZPosition(ForceZPositionMessage request, ServerCallContext context)
        {
            await _advanceService.ForceZposition(request.NewPosition);
            return new Empty();
        }
    }
}
