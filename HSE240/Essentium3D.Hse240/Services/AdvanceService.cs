using Common;
using Common.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Domain;
using Essentium3D.Hardware.Models;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model.MaterialManagment;
using Microsoft.EntityFrameworkCore;
using Essentium3D.SmartFeeder.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Canister = Essentium3D.Hardware.Models.Canister;
using DB = Essentium3D.Storage.Model.MaterialManagment;
using Stateless;
using Essentium3D.Hse240.Error;
using System.Reactive;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Hse240.Models.Observers;

namespace Essentium3D.Hse240.Services
{
    public class AdvanceService : ServiceValidator, IAdvanceService, IDescribe
    {
        private readonly IHse240 _controller;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMaterialConfigurationService _materialConfigurationService;
        private readonly IRepository<DB.PrinterModel> _repositoryPrinterModel;

        public AdvanceService(IHse240 controller, IServiceProvider serviceProvider,
                                IMaterialConfigurationService materialConfigurationService, 
                                IRepository<DB.PrinterModel> repositoryPrinterModel,
                                StateMachine<MainState, MainTrigger> stateMachine, IRepository<LastExecutedStatus> repository
                                , ObserversList observer)

        : base(stateMachine, repository, observer)
        {
            _controller = controller;
            _materialConfigurationService= materialConfigurationService;
            _repositoryPrinterModel= repositoryPrinterModel;
        }

        public string Describe(string Preface = "")
        {
            return $"{Preface}_Advance Service";
        }

        #region Jog
        public async Task Extrude(double Velocity, double Distance, int toolHeadID)
        {
            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }

            var hse240 = _controller as IHse240;

            if (_controller.ActiveToolHeadId != toolHeadID)
            {
                hse240.SwapToolhead(toolHeadID, SwapToolheadMode.PRINT_MODE);
            }
            _controller.MoveDexExtruder(Velocity, Directions.POSITIVE, Distance);
            while (_controller.ToolHeads[toolHeadID].Extruder.IsInMotion)
            {
                await Task.Delay(500);
            }
        }

        private AxisId getAgisxID(JogDirection jogDirection)
        {

            switch (jogDirection)
            {
                case JogDirection.XLess:
                case JogDirection.Xplus:
                    return AxisId.X0;
                case JogDirection.YLess:
                case JogDirection.YPlus:
                    return AxisId.Y0;
                case JogDirection.ZLess:
                case JogDirection.ZPlus:
                    return AxisId.Z1;
            }
            return AxisId.X1;
        }

        private Directions getDirections(JogDirection jogDirection)
        {

            switch (jogDirection)
            {
                case JogDirection.YPlus:
                case JogDirection.Xplus:
                case JogDirection.ZPlus:
                    return Directions.POSITIVE;
                case JogDirection.YLess:
                case JogDirection.XLess:
                case JogDirection.ZLess:
                    return Directions.NEGATIVE;
            }
            return Directions.POSITIVE;
        }

        public async Task Jog(JogDirection jogDirection, double Distance)
        {

            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }

            AxisId id = getAgisxID(jogDirection);
            Directions direction = getDirections(jogDirection);
            await _controller.JogDistance(id, direction, Distance);
        }
        public async Task Home(HomeAxis homeAxis)
        {

            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }

            switch (homeAxis)
            {
                case HomeAxis.X:
                    await _controller.HomeAxis(new List<AxisId>() { AxisId.X0 });
                    break;
                case HomeAxis.Y:
                    await _controller.HomeAxis(new List<AxisId>() { AxisId.Y0 });
                    break;
                case HomeAxis.Z:
                    await _controller.HomeAxis(new List<AxisId>() { AxisId.Z1 });
                    break;
                case HomeAxis.XY:
                    await _controller.HomeAxis(new List<AxisId>() { AxisId.X0, AxisId.Y0 });
                    break;
                case HomeAxis.All:
                    _controller.HomeAll();
                    break;
            }
        }
        public async Task MoveToPosition(double X, double Y, double Z)
        {

            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }
            _controller.MoveToPoint(X, Y, Z);
            while (_controller.ToolHeads[0].IsInMotion)
            {
                await Task.Delay(500);
            }
        }

        public async Task Retract(double Velocity, double Distance, int toolHeadID)
        {

            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }
            var hse240 = _controller as IHse240;
            if (_controller.ActiveToolHeadId != toolHeadID)
            {
                hse240.SwapToolhead(toolHeadID, SwapToolheadMode.PRINT_MODE);
            }
            _controller.MoveDexExtruder(Velocity, Directions.NEGATIVE, Distance);
            while (_controller.ToolHeads[toolHeadID].Extruder.IsInMotion)
            {
                await Task.Delay(500);
            }
        }
        #endregion Jog

        #region Offset
        public async Task UpdateT0Offset(double ammount, bool isIncrement)
        {
            var offset = _controller.DynamicZOffset;
            offset = isIncrement ? offset + ammount : offset - ammount;
            _controller.DynamicZOffset = offset;
        }

        public async Task UpdateT1Offset(double ammount, bool isIncrement)
        {

            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }
            var offset = _controller.ToolHeads[1].Offsets[2];
            offset = isIncrement ? offset + ammount : offset - ammount;
            _controller.ToolHeads[1].Offsets[2] = offset;
            _controller.SaveOffsets((_controller.ToolHeads[1].Offsets[0], _controller.ToolHeads[1].Offsets[1], _controller.ToolHeads[1].Offsets[2]));
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.T1ZOffset, new DoubleArgs() { D = offset }));
        }

        public async Task UpdateT1YOffset(double ammount, bool isIncrement)
        {

            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }
            var offset = _controller.ToolHeads[1].Offsets[1];
            offset = isIncrement ? offset + ammount : offset - ammount;
            _controller.ToolHeads[1].Offsets[1] = offset;
            _controller.SaveOffsets((_controller.ToolHeads[1].Offsets[0], _controller.ToolHeads[1].Offsets[1], _controller.ToolHeads[1].Offsets[2]));
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.T1YOffset, new DoubleArgs() { D = offset }));
        }

        public async Task UpdateT1XOffset(double ammount, bool isIncrement)
        {

            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }
            var offset = _controller.ToolHeads[1].Offsets[0];
            offset = isIncrement ? offset + ammount : offset - ammount;
            _controller.ToolHeads[1].Offsets[0] = offset;
            _controller.SaveOffsets((_controller.ToolHeads[1].Offsets[0], _controller.ToolHeads[1].Offsets[1], _controller.ToolHeads[1].Offsets[2]));
            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, CommonEvents.T1XOffset, new DoubleArgs() { D = offset }));
        }

        public async Task ForceZposition(double newPosition)
        {

            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }
            if (_controller.IsConnected)
            {
                var z = _controller.CurrentToolHead.Z;
                var currentPosition = z.Position;
                z.Disable();
                z.SetPosition(newPosition);
                z.SetPositionLimits(z.MinPositionLimit, z.MaxPositionLimit - currentPosition + newPosition);
                z.Enable();
            }
        }

        #endregion Offset

        #region Temperatures
        public async Task TurnT0HeaterOnOff(bool TunrHeaterOnOff)
        {
            if (TunrHeaterOnOff)
                _controller.ToolHeads[0].Heater.Enable = true;
            else
                _controller.ToolHeads[0].Heater.Enable = false;
        }

        public async Task TurnT1HeaterOnOff(bool TunrHeaterOnOff)
        {
            if (TunrHeaterOnOff)
                _controller.ToolHeads[1].Heater.Enable = true;
            else
                _controller.ToolHeads[1].Heater.Enable = false;
        }

        public async Task TurnInnerBedHeaterOnOff(bool TunrHeaterOnOff)
        {
            var heater = _controller.HardwareDevices.Single<InnerBedHeater>();
            heater.Enable = TunrHeaterOnOff;
        }

        public async Task TurnOuterBedHeaterOnOff(bool TunrHeaterOnOff)
        {
            var heater = _controller.HardwareDevices.Single<OuterBedHeater>();
            heater.Enable = TunrHeaterOnOff;
        }

        public async Task TurnChamberHeater1HeaterOnOff(bool TunrHeaterOnOff)
        {
            var heater = _controller.HardwareDevices.Single<InfraredHeater1>();
            heater.Enable = TunrHeaterOnOff;
        }

        public async Task TurnChamberHeater2HeaterOnOff(bool TunrHeaterOnOff)
        {
            var heater = _controller.HardwareDevices.Single<InfraredHeater2>();
            heater.Enable = TunrHeaterOnOff;
        }

        public async Task setT0Temperature(double SetTemperature)
        {
            _controller.ToolHeads[0].Heater.Setpoint = (SetTemperature);
        }

        public async Task setT1Temperature(double SetTemperature)
        {
            _controller.ToolHeads[1].Heater.Setpoint = (SetTemperature);
        }

        public async Task setInnerBedTemperature(double SetTemperature)
        {
            var heater = _controller.HardwareDevices.Single<InnerBedHeater>();
            heater.Setpoint = SetTemperature;
        }

        public async Task setOuterBedTemperature(double SetTemperature)
        {
            if (_controller is IHse240)
            {
                _controller.SetChamberTemperature(SetTemperature);
                return;
            }
            var heater = _controller.HardwareDevices.Single<OuterBedHeater>();
            heater.Setpoint = SetTemperature;
        }

        public async Task setChamberHeater1Temperature(double SetTemperature)
        {

            // Bypass call if HSE 240
            if (_controller is IHse240)
                return;
            var heater = _controller.HardwareDevices.Single<InfraredHeater1>();
            heater.Setpoint = SetTemperature;
        }

        public async Task setChamberHeater2Temperature(double SetTemperature)
        {
            // Bypass call if HSE 240
            if (_controller is IHse240)
                return;
            var heater = _controller.HardwareDevices.Single<InfraredHeater2>();
            heater.Setpoint = SetTemperature;
        }

        #endregion Temperatures

        #region Fans

        public async Task TurnToolHeadFanOnOff(int ToolHead, bool OnOff)
        {
            _controller.ToolHeads[ToolHead].PartFan.Enable = OnOff;
        }

        public async Task setFanDutyPercentage(int ToolHead, double Duty)
        {
            _controller.ToolHeads[ToolHead].PartFan.DutyCycle = Duty;
        }

        #endregion Fans

        #region Others

        public async Task TurnVacuumOnOff( bool OnOff)
        {
            var vacuum = _controller.HardwareDevices.Single<PwmFan5>();
            vacuum.Enable = OnOff;
        }

        public async Task setVacuumDutyPercentage(  double Duty)
        {
            var vacuum = _controller.HardwareDevices.Single<PwmFan5>();
            vacuum.DutyCycle = (int)Duty;
        }


        public async Task TurnLightOnOff(bool OnOff)
        {
            var Light1 = _controller.HardwareDevices.Single<PwmLight1>();
            var Light2 = _controller.HardwareDevices.Single<PwmLight2>();
            Light1.Enable = OnOff;
            Light2.Enable = OnOff;
            Light1.Frequency = 4000;
            Light2.Frequency = 4000;
            int duty = OnOff ? 100 : 0;
            Light1.DutyCycle = duty;
            Light2.DutyCycle = duty;
        }

        #endregion Others

        #region Swap Toolhead

        public async Task SwapToolhead(int ToolHead, bool TouchMode) {

            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }
            var TouchModeEnum = TouchMode ? SwapToolheadMode.TOUCH_MODE : SwapToolheadMode.PRINT_MODE;
            var toolHeadID = ToolHead;
            _controller.SwapToolhead(toolHeadID, TouchModeEnum);

        }

        public async Task Park()
        {
            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }
            _controller.Park();

        }

        public async Task Wipe(int mode) {


            if (PrinterStates.TakeLikePrinting.HasFlag(GetCurrentState()))
            {
                throw new EssentiumHSE240Exception(70001);
            }
            var printer = _repositoryPrinterModel.All().Include(D => D.ToolHeads).ThenInclude(D => D.Canisters).FirstOrDefault();

            var toolHead = printer.ToolHeads.Where(D => D.Index == _controller.ActiveToolHeadId).FirstOrDefault();

            var canister = toolHead.Canisters.Where(D => !string.IsNullOrEmpty(D.MaterialId)).OrderBy(D => D.Index).FirstOrDefault();


            if (canister is null )
            {
                canister = new Essentium3D.Storage.Model.MaterialManagment.Canister() { MaterialId = "PLA" };
            }

            double wipeTemp = await _materialConfigurationService.GetParameterAsync(toolHead.NozzleId, canister.MaterialId, "WipeTemp");
            double standByTemp = await _materialConfigurationService.GetParameterAsync(toolHead.NozzleId, canister.MaterialId, "StandbyTemp");
            _controller.Wipe(_controller.ActiveToolHeadId, wipeTemp, standByTemp, (WipeOptions)mode);
        }

        #endregion Swap Toolhead

        #region Feeder
        public async Task CanisterJog(int canisterId, bool isForward)
        {
            if (isForward)
                _controller.CanisterJog(canisterId, Agito.Domain.Directions.POSITIVE);
            else
                _controller.CanisterJog(canisterId, Agito.Domain.Directions.NEGATIVE);
            
         }

        public async Task CanisterStop(int canisterId)
        {
            _controller.CanisterStop(canisterId);
        }

        public async Task CanisterMoveSteps(int canisterId, int steps)
        {
            _controller.CanisterMoveSteps(canisterId, steps);
        }

        public async Task CanisterAutoMode(int canisterId, bool state)
        {
            _controller.CanisterSetAuto(canisterId, state);
        }

        public async Task CanisterReset(int canisterId)
        {
            _controller.CanisterReset(canisterId);
        }

        public async Task CanisterRefresh(int canisterId)
        {
            GetSmartFeeder()?.GetHeadSwitch(canisterId);
            GetSmartFeeder()?.GetPreloadSensor(canisterId);
                
        }

        public async Task CanisterDebug()
        {
            GetSmartFeeder()?.EnableDebug();
        }

        #endregion

        #region Private Methods

        private ClearCoreSmartFeeder GetSmartFeeder()
        {
            if (_controller is Models.Hse240)
            {
                var feeder = (_controller as Models.Hse240).SmartFeeder;
                if (feeder is ClearCoreSmartFeeder)
                {
                    var smartFeeder = feeder as ClearCoreSmartFeeder;
                    if (smartFeeder != null)
                    {
                        return smartFeeder;
                    }
                }

            }
            return null;
        }


        #endregion
    }
}
