using Essentium3D.Hardware.Interfaces;

namespace Essentium3D.DeD.Interfaces
{
    public interface IDedLaser : ILaser
    {
        void SaveMeltPoolConstants(double DesiredMeltPoolD, double MeltPoolCorrectionFactor);
    }
}
