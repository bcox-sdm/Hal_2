using Common.Config;

namespace DeD.Model_BuildControl
{
    internal class BuildControlSettings : HseSerializableSettings<BuildControlSettings>
    {
        public int GasValveOpenDelay { get; set; } = 2000;
        public double TraceEndWireRetraction { get; set; } = 1.5;
    }
}

