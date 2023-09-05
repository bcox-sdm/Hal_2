using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.DeD.Interfaces
{
    public interface IDedLaser : ILaser
    {
        int GasValveOpenDelay { get; }
        void SaveMeltPoolConstants(double DesiredMeltPoolD, double MeltPoolCorrectionFactor);
    }
}
