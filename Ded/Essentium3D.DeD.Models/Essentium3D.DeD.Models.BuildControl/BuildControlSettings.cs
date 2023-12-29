using Common.Config;

namespace Essentium3D.DeD.Models.BuildControl
{
    internal class BuildControlSettings : HseSerializableSettings<BuildControlSettings>
    {
        public int GasValveOpenDelay { get; set; } = 2000;
    }
}

