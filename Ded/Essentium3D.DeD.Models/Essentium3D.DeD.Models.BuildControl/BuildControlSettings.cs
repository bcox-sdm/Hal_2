using Common.Config;

namespace DeD.Model_BuildControl
{
    internal class BuildControlSettings : HseSerializableSettings<BuildControlSettings>
    {
        public int GasValveOpenDelay { get; set; } = 2000;
        public double TraceEndWireRetraction { get; set; } = 1.5;   // Wire retraction length (mm) at the end of a weld
        public bool CheckWireInContact { get; set; } = true;        // Abort if wire breaks contact with substrate after initial connect
        public string ControllerName { get; set; } = "Controller101";
        public string MonitorName { get; set; } = "FastIO";
        public int MaxWireNoContactTime { get; set; } = 400;        // Maximum time (milliseconds) that can elapse from wire contact lost to wire declared to be balled up and build lost
    }
}

