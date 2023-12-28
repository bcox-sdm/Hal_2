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
            _advanceService = advanceService;
        
        }

        #region Jog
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

        #endregion Jog

        #region Offsets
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

        public override async Task<Empty> UpdateT1XOffset(UpdateOffset request, ServerCallContext context)
        {
            await _advanceService.UpdateT1XOffset(request.Ammount, request.IsIncrement);
            return new Empty();
        }
        public override async Task<Empty> UpdateT1YOffset(UpdateOffset request, ServerCallContext context)
        {
            await _advanceService.UpdateT1YOffset(request.Ammount, request.IsIncrement);
            return new Empty();
        }
        public override async Task<Empty> ForceZPosition(ForceZPositionMessage request, ServerCallContext context)
        {
            await _advanceService.ForceZposition(request.NewPosition);
            return new Empty();
        }

        #endregion Offsets

        #region Temperatures
        public override async Task<Empty> setChamberHeater1Temperature(SetTemperature request, ServerCallContext context)
        {
            await _advanceService.setChamberHeater1Temperature(request.NewTemperature);
            return new Empty();
        }

        public override async Task<Empty> setChamberHeater2Temperature(SetTemperature request, ServerCallContext context)
        {
            await _advanceService.setChamberHeater2Temperature(request.NewTemperature);
            return new Empty();
        }

        public override async Task<Empty> setInnerBedTemperature(SetTemperature request, ServerCallContext context)
        {
            await _advanceService.setInnerBedTemperature(request.NewTemperature);
            return new Empty();
        }

        public override async Task<Empty> setOuterBedTemperature(SetTemperature request, ServerCallContext context)
        {
            await _advanceService.setOuterBedTemperature(request.NewTemperature);
            return new Empty();
        }

        public override async Task<Empty> setT0Temperature(SetTemperature request, ServerCallContext context)
        {
            await _advanceService.setT0Temperature(request.NewTemperature);
            return new Empty();
        }

        public override async Task<Empty> setT1Temperature(SetTemperature request, ServerCallContext context)
        {
            await _advanceService.setT1Temperature(request.NewTemperature);
            return new Empty();
        }

        public override async Task<Empty> TurnChamberHeater1HeaterOnOff(TunrHeaterOnOff request, ServerCallContext context)
        {
            await _advanceService.TurnChamberHeater1HeaterOnOff(request.TurnOn);
            return new Empty();
        }

        public override async Task<Empty> TurnChamberHeater2HeaterOnOff(TunrHeaterOnOff request, ServerCallContext context)
        {
            await _advanceService.TurnChamberHeater2HeaterOnOff(request.TurnOn);
            return new Empty();
        }

        public override async Task<Empty> TurnInnerBedHeaterOnOff(TunrHeaterOnOff request, ServerCallContext context)
        {
            await _advanceService.TurnInnerBedHeaterOnOff(request.TurnOn);
            return new Empty();
        }

        public override async Task<Empty> TurnOuterBedHeaterOnOff(TunrHeaterOnOff request, ServerCallContext context)
        {
            await _advanceService.TurnOuterBedHeaterOnOff(request.TurnOn);
            return new Empty();
        }

        public override async Task<Empty> TurnT0HeaterOnOff(TunrHeaterOnOff request, ServerCallContext context)
        {
            await _advanceService.TurnT0HeaterOnOff(request.TurnOn);
            return new Empty();
        }

        public override async Task<Empty> TurnT1HeaterOnOff(TunrHeaterOnOff request, ServerCallContext context)
        {
            await _advanceService.TurnT1HeaterOnOff(request.TurnOn);
            return new Empty();
        }

        #endregion Temperatures

        #region Fans

        public override async Task<Empty> setT0FanDuty(SetDuty request, ServerCallContext context)
        {
            await _advanceService.setFanDutyPercentage(0,request.DutyPercentage);
            return new Empty();
        }

        public override async Task<Empty> setT1FanDuty(SetDuty request, ServerCallContext context)
        {
            await _advanceService.setFanDutyPercentage(1, request.DutyPercentage);
            return new Empty();
        }

        public override async Task<Empty> TurnT0FanOnOff(TunrHeaterOnOff request, ServerCallContext context)
        {
            await _advanceService.TurnToolHeadFanOnOff(0, request.TurnOn);
            return new Empty();
        }

        public override async Task<Empty> TurnT1FanOnOff(TunrHeaterOnOff request, ServerCallContext context)
        {
            await _advanceService.TurnToolHeadFanOnOff(1, request.TurnOn);
            return new Empty();
        }

        #endregion Fans

        #region Others

        public override async Task<Empty> TurnVacuumOnOff(TunrHeaterOnOff request, ServerCallContext context)
        {
            await _advanceService.TurnVacuumOnOff( request.TurnOn);
            return new Empty();
        }

        public override async Task<Empty> setVacuumDuty(SetDuty request, ServerCallContext context)
        {
            await _advanceService.setVacuumDutyPercentage(request.DutyPercentage);
            return new Empty();
        }

        public override async Task<Empty> TurnLightOnOff(TunrHeaterOnOff request, ServerCallContext context)
        {
            await _advanceService.TurnLightOnOff(request.TurnOn);
            return new Empty();
        }

        #endregion Others

        #region SwapToolhead

        public override async Task<Empty> SwapToolHead(SwapToolHeadMessage request, ServerCallContext context)
        {
            await _advanceService.SwapToolhead(request.ActiveToolhead,request.TouchMode);
            return new Empty();
        }

        public override async Task<Empty> Park(Empty request, ServerCallContext context)
        {
            await _advanceService.Park();
            return new Empty();
        }

        #endregion


        #region Feeder
        public override async Task<Empty> CanisterJog(CanisterRequest request, ServerCallContext context)
        {
            await _advanceService.CanisterJog(request.Id, request.BoolParam);
            return new Empty();
        }

        public override async Task<Empty> CanisterStop(CanisterRequest request, ServerCallContext context)
        {
            await _advanceService.CanisterStop(request.Id);
            return new Empty();
        }

        public override async Task<Empty> CanisterMoveSteps(CanisterRequest request, ServerCallContext context)
        {
            await _advanceService.CanisterMoveSteps(request.Id, request.IntParam);
            return new Empty();
        }

        public override async Task<Empty> CanisterAutoMode(CanisterRequest request, ServerCallContext context)
        {
            await _advanceService.CanisterAutoMode(request.Id, request.BoolParam);
            return new Empty();
        }

        public override async Task<Empty> CanisterReset(CanisterRequest request, ServerCallContext context)
        {
            await _advanceService.CanisterReset(request.Id);
            return new Empty();
        }

        public override async Task<Empty> CanisterRefresh(CanisterRequest request, ServerCallContext context)
        {
            await _advanceService.CanisterRefresh(request.Id);
            return new Empty();
        }

        public override async Task<Empty> CanisterDebug(CanisterRequest request, ServerCallContext context)
        {
            await _advanceService.CanisterRefresh(request.Id);
            return new Empty();
        }

        #endregion

        public override async Task<Empty> Wipe(WipeMessage request, ServerCallContext context)
        {
            await _advanceService.Wipe((int)request.Mode);
            return new Empty();
        }
    }
}
