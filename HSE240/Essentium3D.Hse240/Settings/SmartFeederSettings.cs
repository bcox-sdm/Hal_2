using Common.Config;

namespace Essentium3D.Hse240.Settings
{
    //TODO: Create a Parameters folder on HAL.Domain for parameters that are not Agito dependent
    public class SmartFeederSettings : HseSerializableSettings<SmartFeederSettings>
    {
        public string IpAddress { get; set; } = "172.1.1.108";
        public int port { get; set; } = 8888;
        public int NumberOfCanisters { get; set; } = 4;

        public bool DisableHeadSwitches { get; set; } = false;
        public int LoadTimeOut { get; set; } = 240;

        public int UnLoadTimeOut { get; set; } = 240;
        public double FeedSpeed { get; set; } = 400;
        public double Ki { get; set; } = 0.5;
        public double AntiWindupThreashold { get; set; } = 1.0;
        public double[] TorqueSetPoint { get; set; } = { 8.0,8.0,8.0,8.0};
        public double MaxIntegral { get; set; } = 100;
        public double PulsesPerMM_Numerator { get; set; } = 800;
        public double PulsesPerMM_Denominator { get; set; } = 25.73;
        public double TorqueThreshold { get; set; } = 15.0;

        public bool EnableTorqueDataLog { get; set; } = false;
        public double CanisterOpenAlarmTime { get; set; } = 3000;
        public double TorquePreload { get; set; } = 2.0;
        public int CanisterCloseMonitorPeriod { get; set; } = 2;
        public int DryerFanOnTime { get; set; } = 30;
    }
}
