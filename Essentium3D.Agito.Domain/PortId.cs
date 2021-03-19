using System.ComponentModel;

namespace Essentium3D.Agito.Domain
{
    
    public enum PortId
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
        [Description("Last")] Last = H,
    }

}
