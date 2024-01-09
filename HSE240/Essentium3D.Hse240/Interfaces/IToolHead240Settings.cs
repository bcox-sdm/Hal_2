using Essentium3D.Hse.Interfaces.Settings;

namespace Essentium3D.Hse240.Interfaces
{
    public interface IToolhead240Settings : IHseToolheadSettings
    {
        double LoadTorqueThreshold { get; set; }
    }
}
