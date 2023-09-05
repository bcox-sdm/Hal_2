using Essentium3D.Hse.Settings;
using Essentium3D.Support.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Agito.Domain;

namespace Essentium3D.DeD.Settings
{
    public class LaserSettings : HseSerializableSettings<LaserSettings>
    {
        public string Port { get; set; } = "G";
        public int MinVoltage { get; set; } = 0;

        public int MaxVoltage { get; set; } = 10;


        public int PowerAOut{ get; set; } = 1;

        public int EnableDOut { get; set; } = 1;        //Need to change on Essentium Function too
        public int PulseSignalDOut { get; set; } = 2;   //Need to change on Essentium Function too
        public int AimingLaserDOut { get; set; } = 3;   //Need to change on Essentium Function too
        public int GasValveDOut { get; set; } = 4;      //Need to change on Essentium Function too
        public int GasValveOpenDelay { get; set; } = 2000;
        public int WarningSignalDIn { get; set; } = 1;
        public int ErrorSignalDIn { get; set; } = 2;
        public int LaserStatusDIn { get; set; } = 3;

        public int EnableDelay { get; set; } = 2000;
        public int DisableDelay { get; set; } = 500;
        public double DesiredArea { get; set; } = 0.2;          // Desired melt pool area, mm2   
        public double CorrectionFactor { get; set; } = 1000;    // Factor has a divisor of 1000, so 1000 is an eventually multiplier of 1
    }
}