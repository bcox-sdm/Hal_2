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

    public enum CNCAxisId
    {
        [Description("A")] A = 0,
        [Description("B")] B = 1,
        [Description("C")] C = 2,
        [Description("D")] D = 3,
        [Description("E")] E = 4,
        [Description("F")] F = 5,
        [Description("G")] G = 6,
        [Description("H")] H = 7,
        [Description("None")] None = 0xF,

    }

    public enum ControllerPort
    {
        [Description("A")] A,
        [Description("B")] B,
        [Description("C")] C,
        [Description("D")] D,
        [Description("E")] E,
        [Description("F")] F,
        [Description("G")] G,
        [Description("H")] H
    }
}
