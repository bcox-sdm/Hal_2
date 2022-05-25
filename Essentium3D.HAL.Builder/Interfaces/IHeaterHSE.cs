using Essentium3D.Hse.Enumerations;

namespace Essentium3D.Hse.Interfaces
{
    public interface IHeaterHSE
    {
        HSE_HeaterID HeaterID { get; }
        void Enable();
        void Disable();
        void SetTemp(double temp);
        double GetTemp();
        double GetSetPoint();
    }
}
