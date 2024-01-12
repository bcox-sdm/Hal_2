using Essentium3D.Hse.Enumerations;

namespace Essentium3D.Hse.Interfaces.Peripherals
{
    public interface IWipeStation
    {
        bool Wipe(int toolHeadId, double? Temperature, double? StandByTemperature, WipeOptions wipeOptions = WipeOptions.Blade);
    }
}
