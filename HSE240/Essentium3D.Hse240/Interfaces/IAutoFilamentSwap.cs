using Essentium3D.Agito.Domain;
using Essentium3D.Hse240.Enumerations;
using Essentium3D.Hse240.Error;
using Essentium3D.Hse240.Settings;
using Essentium3D.SmartFeeder.Enums;
using System.Collections.Generic;
using System.Threading;

namespace Essentium3D.Hse240.Interfaces
{
    public interface IAutoFilamentSwap
    {

        int CanisterJogSpeed { get; set; }
        void CanisterJog(int canisterNum, Directions direction);
        void CanisterStop(int canisterNum);
        bool CanisterMoveSteps(int canisterNum, int steps);
        bool CanisterLoad(int canisterNum, CancellationToken cancellationToken);
        bool CanisterUnload(int canisterNum, CancellationToken cancellationToken);
        bool CanisterSwap(int toolheadId);
        bool InPrintSwap(int canisterNum);
        void CanisterReset(int canisterNum);
        bool CanisterSetAuto(int canisterNum, bool state = true);
        CanisterState GetCanisterState(int canisterNum);
        bool ValidateCanistersReadyToPrint(List<int> involvedToolheads);
        void InitializeCanisters();
        int GetCanisterNumber();
        void SetSmartFeederParameters();
    }
}
