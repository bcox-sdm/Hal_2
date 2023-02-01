using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Enumerations;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Settings
{
    //TODO: Create a Parameters folder on HAL.Domain for parameters that are not Agito dependent
    public class AutoFilamentFeederSettings : HseSerializableSettings<AutoFilamentFeederSettings>
    {
        public virtual List<FeederState> FeederStates { get; set; } = new List<FeederState>() { FeederState.NotLoaded, FeederState.NotLoaded, FeederState.NotLoaded, FeederState.NotLoaded };

        public virtual List<string> FeederMaterials { get; set; } = new List<string>() { "None", "None", "None", "None" };

        public int MaxTimeLoadSeconds { get; set; } = 60;

        public int MaxTimeUnloadSeconds { get; set; } = 60;

        public int LoadPurgeTimeSeconds { get; set; } = 25;
    }
}
