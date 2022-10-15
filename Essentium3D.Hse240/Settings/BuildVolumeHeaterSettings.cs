using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Enumerations;

using System.Collections.Generic;

namespace Essentium3D.Hse240.Settings
{
    //TODO: Create a Parameters folder on HAL.Domain for parameters that are not Agito dependent
    public class BuildVolumeHeaterSettings : HseSerializableSettings<BuildVolumeHeaterSettings>
    {
        public int BuildVolumeH1Offset { get; set; } = 0;

        public int BuildVolumeH2Offset { get; set; } = 0;

        public int BuildVolumeH3Offset { get; set; } = 0;

        public double BuildVolumeTempScaler { get; set; } = 1;

    }
}
