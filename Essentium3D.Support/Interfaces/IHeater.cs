
namespace Essentium3D.Support.Interfaces
{
    public interface IHeater : IHardwarePeripheral
    {
        bool Enable { get; set; }
        double Setpoint { get; set; }
        double Temperature { get; }
    }
}