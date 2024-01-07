using Essentium3D.Hse.Interfaces.Settings;

namespace Essentium3D.Hse240.Interfaces
{
    public interface IToolhead240Settings : IToolheadSettings
    {
        double LoadToruqeThreshold { get; set; }
    }
}
