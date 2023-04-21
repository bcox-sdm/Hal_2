using Essentium3D.Agito.Domain;
using Essentium3D.Hse240.Enumerations;
using Essentium3D.Hse240.Settings;

namespace Essentium3D.Hse240.Interfaces
{
    public interface IAutoFilamentSwap
    {

        int CanisterJogSpeed { get; set; }
        void CanisterJog(int canisterNum, Directions direction);
        void CanisterStop(int canisterNum);
        bool CanisterLoad(int canisterNum);
        bool CanisterUnload(int canisterNum);
        bool CanisterSwap(int toolheadId);
        bool InPrintSwap(int canisterNum);
    }
}
