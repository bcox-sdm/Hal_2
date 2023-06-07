using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse.Interfaces.Peripherals
{
    public interface IDexToolhead
    {
        void SetSwapAxisParameters();
        void SwapToolhead(ToolHeadId toolHeadID, SwapToolheadMode mode);
        void StartDither();
        void StopDither();
        void JogDexExtruder(double velocity, Directions direction);
        void MoveDexExtruder(double velocity, Directions direction, double Length);

    }
}
