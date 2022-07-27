using Essentium3D.Hse.Enumerations;

namespace Essentium3D.Hse.Interfaces
{
    // JJF -- IAgitoHeater : IHeater i.e. we can make this a heater interface later and add the ID to make it agito specific. 
    // JJF -- These methods can be consolidated into properties. i.e. Enable() and Disable() can become Enable {get; set;}
    public interface IAgitoHeater // : IHeater
    {
        // JJF -- The ID makes this an agito specific implementation. 
        HeaterId HeaterID { get; }
        void Enable();
        void Disable();
        void SetTemp(double temp);
        double GetTemp();
        double GetSetPoint();
    }
}
