using Essentium3D.Hse.Interfaces.Settings;

namespace Essentium3D.DeD.Interfaces
{
    public interface IToolheadDeDSettings : IToolheadSettings
    {
        int WireContactInputNum { get; set; }
        string WireContactInputPort { get; set; }
        int EStopPressedInputNum { get; set; }
        string EStopPressedInputPort { get; set; }
        int TouchSensorInputNum { get; set; }
        char TouchSensorPort { get; set; }
    }
}
