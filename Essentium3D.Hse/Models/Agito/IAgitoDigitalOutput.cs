using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse.Interfaces
{
    public interface IAgitoDigitalOutput : IDigitalOutput
    {
        // JJF -- See notes on IDigitalOutput
        void Toggle();
    }
}
