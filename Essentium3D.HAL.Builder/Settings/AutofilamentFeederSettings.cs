using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Models;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Settings
{
    //TODO: Create a Parameters folder on HAL.Domain for parameters that are not Agito dependent
    public class AutofilamentFeederSettings : HseSerializableSettings
    {
        public virtual List<FeederState> FeederStates { get; set; }

        public virtual List<string> FeederMaterials { get; set; }
    }
}
