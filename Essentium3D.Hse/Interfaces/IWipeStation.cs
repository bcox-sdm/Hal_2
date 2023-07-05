using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse.Interfaces
{
    public interface IWipeStation
    {
        bool Wipe(int toolHeadId, double? Temperature, double? StandByTemperature, WipeOptions wipeOptions = WipeOptions.Blade);
    }
}
