using Essentium3D.HAL.Builder.Enumerations;

namespace Essentium3D.HAL.Builder.Interfaces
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
