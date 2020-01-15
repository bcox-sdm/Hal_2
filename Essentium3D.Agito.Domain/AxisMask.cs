using System;
using System.ComponentModel;

namespace Essentium3D.Agito.Domain
{
    public enum AxisMask
    {
        [Description("A")] A = 1,
        [Description("B")] B = 2,
        [Description("C")] C = 4,
        [Description("D")] D = 8,
        [Description("E")] E = 16,
        [Description("F")] F = 32,
        [Description("G")] G = 64
    };

    [Flags]
    public enum InvolvedAxes
    {
        None = 0,
        A = 1,
        B = 2,
        C = 4,
        D = 8,
        E = 16,
        F = 32,
        G = 64,
        H = 128,
        AB = A | B,
        ABC = AB | C,
        BC = B | C,
        AC = A | C,
        EF = E | F,
        EFG = EF | G,
        FG = F | G,
        EG = E | G

    }

    public enum CNCAxisId
    {
        [Description("A")] A = 0,
        [Description("B")] B = 1,
        [Description("C")] C = 2,
        [Description("D")] D = 3,
        [Description("E")] E = 4,
        [Description("F")] F = 5,
        [Description("G")] G = 6,
        [Description("H")] H = 7
    }
}
