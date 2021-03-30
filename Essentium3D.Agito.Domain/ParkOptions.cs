using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    //TODO: Move to Builder Domain after moving GcodeConversion
    public enum ParkOptions
    {
        G27_M125,
        Purge,
        Door,
        Bellows
    }
}
