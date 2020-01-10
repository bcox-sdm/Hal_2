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
}
