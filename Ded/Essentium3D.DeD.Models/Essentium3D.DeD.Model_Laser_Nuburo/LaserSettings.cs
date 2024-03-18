using Common.Config;

namespace DeD.Model_Laser_Nuburo
{
    public class LaserSettings : HseSerializableSettings<LaserSettings>
    {
        public int MinVoltage { get; set; } = 0;

        public int MaxVoltage { get; set; } = 10;
        public double PowerCalSlope { get; set; }
        public double PowerCalYIntercept { get; set; }

        public int PowerAOut{ get; set; } = 1;

        public int GasValveOpenDelay { get; set; } = 2000;

        public int EnableDelay { get; set; } = 2000;
        public int DisableDelay { get; set; } = 500;
        public double DesiredArea { get; set; } = 0.2;          // Desired melt pool area, mm2   
        public double CorrectionFactor { get; set; } = 1000;    // Factor has a divisor of 1000, so 1000 is an eventually multiplier of 1
    }
}