using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.StateMachine.Enums
{
    /// <summary>
    /// 
    /// </summary>
    public enum JogDirection : int
    {
        XPlus,
        XLess,
        YPlus,
        YLess,

        StayXPlus,
        StayXLess,

        StayYPlus,
        StayYLess,

        BedUp,
        BedDown,

        StayBedUp,
        StayBedDown,

        RetractE,
        Extrude,

        StayRetractE,
        StayExtrude

    }
}
