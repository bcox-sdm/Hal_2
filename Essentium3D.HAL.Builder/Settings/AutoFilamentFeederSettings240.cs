using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Enumerations;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Settings
{
    //TODO: Create a Parameters folder on HAL.Domain for parameters that are not Agito dependent
    public class AutoFilamentFeederSettings240 : HseSerializableSettings<AutoFilamentFeederSettings240>
    {
        public virtual List<FeederState240> FeederStates { get; set; } = new List<FeederState240>() { FeederState240.NotLoaded, FeederState240.NotLoaded, FeederState240.NotLoaded, FeederState240.NotLoaded };

        public virtual List<string> FeederMaterials { get; set; } = new List<string>() { "None", "None", "None", "None" };

        public int MaxTimeLoadSeconds { get; set; } = 60;

        public int MaxTimeUnloadSeconds { get; set; } = 60;

        public int LoadPurgeTimeSeconds { get; set; } = 25;
    }
}
