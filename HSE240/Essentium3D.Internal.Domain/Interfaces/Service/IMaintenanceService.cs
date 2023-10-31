using Essentium3D.Internal.Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IMaintenanceService
    {
        Task Enter(MaintenanceModes mode,CancellationToken canToken);
        Task Exit(CancellationToken canToken);
        void CloseDoor();
        void OpenDoor();

        void Cancel(CancellationTokenSource canToken);

        void SelectFile(string fileName);

        SetupParameters ExtractMetaData(string fullName);

        int GetCurrentStatus();

        Task<bool> CalibrateMachine(CancellationToken canToken);

        void StopCalibrateMachine();

        void SetChamberTemperature(double temperature);

        void SetBedTemperature(double temperature);

        void SetNozzleTemperature(double temperature, int toolheadId);

        Task UnloadRoutine(string Canister, CancellationToken canToken);

        Task LoadRoutine(string Canister, CancellationToken canToken, bool Purge = false, bool wipe = false);

        Task ReplaceSpool(string Canister, string Material, CancellationToken canToken);
        Task SwapNozzlePrepareToolHead(int toolHeadID, CancellationToken canToken);
        Task EndSwapNozzlePrepareToolHead(int toolHeadID, string Nozzle, CancellationToken canToken);
        Task ConfigureControllerWithPrinterConfiguration();
        Task PushCanisterStatus();
        Task InitializeCanisters();
        void StopCanisters(string Canister);
    }
}
