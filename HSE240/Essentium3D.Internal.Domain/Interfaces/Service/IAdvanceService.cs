using Essentium3D.Internal.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IAdvanceService
    {
        Task Jog(JogDirection jogDirection, double Distance);
        Task Extrude(double Velocity, double Distance, int toolHeadID);
        Task Retract(double Velocity, double Distance, int toolHeadID);
        Task MoveToPosition(double X, double Y, double Z);
        Task Home(HomeAxis homeAxis);
        Task UpdateT0Offset(double ammount, bool isIncrement);
        Task UpdateT1Offset(double ammount, bool isIncrement);
        Task UpdateT1YOffset(double ammount, bool isIncrement);
        Task UpdateT1XOffset(double ammount, bool isIncrement);
        Task ForceZposition(double newPosition);

        Task TurnT0HeaterOnOff(bool TunrHeaterOnOff);
        Task TurnT1HeaterOnOff(bool TunrHeaterOnOff);
        Task TurnInnerBedHeaterOnOff(bool TunrHeaterOnOff);
        Task TurnOuterBedHeaterOnOff(bool TunrHeaterOnOff);
        Task TurnChamberHeater1HeaterOnOff(bool TunrHeaterOnOff);
        Task TurnChamberHeater2HeaterOnOff(bool TunrHeaterOnOff);
        
        Task setT0Temperature(double SetTemperature);
        Task setT1Temperature(double SetTemperature);
        Task setInnerBedTemperature(double SetTemperature);
        Task setOuterBedTemperature(double SetTemperature);
        Task setChamberHeater1Temperature(double SetTemperature);
        Task setChamberHeater2Temperature(double SetTemperature);

        Task TurnToolHeadFanOnOff(int ToolHead, bool OnOff);
        Task setFanDutyPercentage(int ToolHead, double Duty);

        Task TurnVacuumOnOff(bool OnOff);
        Task setVacuumDutyPercentage(double Duty);

        Task TurnLightOnOff(bool OnOff);

        Task SwapToolhead(int ToolHead, bool TouchMode);
        Task Park();

        Task CanisterJog(int canisterId, bool isForward);
        Task CanisterStop(int canisterId);
        Task CanisterMoveSteps(int canisterId, int steps);
        Task CanisterAutoMode(int canisterId, bool state);
        Task CanisterReset(int canisterId);
        Task CanisterRefresh(int canisterId);
        Task CanisterDebug();
        Task Wipe(int mode);
    }
}
