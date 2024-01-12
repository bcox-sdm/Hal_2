using Common.Config;

namespace Essentium3D.DeD.Models.AgitoController
{
    internal class AgitoControllerSettings : HseSerializableSettings<AgitoControllerSettings>
    {
        public int GasValveOpenDelay { get; set; } = 2000;
        public double TraceEndWireRetraction { get; set; } = 1.5;
    }
}

