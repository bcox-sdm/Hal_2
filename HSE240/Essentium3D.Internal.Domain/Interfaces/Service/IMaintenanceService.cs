using Essentium3D.Internal.Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IMaintenanceService
    {
        Task Enter(MaintenanceModes mode);
        Task Exit();
        void CloseDoor();
        void OpenDoor();

        void Cancel();

        void SelectFile(string fileName);

        SetupParameters ExtractMetaData(string fullName);

        int GetCurrentStatus();

        bool CalibrateMachine();

        void SetChamberTemperature(double temperature);

        void SetBedTemperature(double temperature);

        void SetNozzleTemperature(double temperature, int toolheadId);

        Task UnloadRoutine(string Canister);

        Task LoadRoutine(string Canister);

        Task ReplaceSpool(string Canister, string Material);
        Task SwapNozzlePrepareToolHead(int toolHeadID);
        Task EndSwapNozzlePrepareToolHead(int toolHeadID, string Nozzle);
        Task ConfigureControllerWithPrinterConfiguration();
        Task PushCanisterStatus();
    }
}
