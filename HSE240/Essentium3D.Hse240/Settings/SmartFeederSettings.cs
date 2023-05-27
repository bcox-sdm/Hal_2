using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Enumerations;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Settings
{
    //TODO: Create a Parameters folder on HAL.Domain for parameters that are not Agito dependent
    public class SmartFeederSettings : HseSerializableSettings<SmartFeederSettings>
    {
        public string IpAddress { get; set; } = "172.1.1.108";
        public int port { get; set; } = 8888;
        public int NumberOfCanisters { get; set; } = 4;

        public bool DisableHeadSwitches { get; set; } = false;
        public int LoadTimeOut { get; set; } = 120;

        public int UnLoadTimeOut { get; set; } = 120;


    }
}
