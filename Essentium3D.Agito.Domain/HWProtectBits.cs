using System;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// TO BE CHANGED 
    /// $"HWProtectBits[bit_8,9"]; Indicates that Safety 1 or Safety 2 is active";
    /// $"HWProtectBits[bit_10" ]; Indicates that there is a Main Encoder error";
    /// $"HWProtectBits[bit_3"  ]; Indicates that the 5v encoder or I/Os power is overloaded";
    /// $"HWProtectBits[bit_11" ]; Indicates that there is a Auxiliary encoder error";
    /// $"HWProtectBits[bit_6"  ]; Indicates that the unit doesn't receive control AC power";
    /// $"HWProtectBits[bit_13" ]; Indicates IGBT bridge fault";
    /// $"HWProtectBits[bit_14" ]; Indicates fault in the 5v ISO(powering the power circuits)";
    /// $"HWProtectBits[bit_4,5"]; Indicates that the VBus doesn't receive AC power";
    /// </summary>
    [Flags]
    public enum HWProtectBits
    {
        NO_ERROR = 0,
        IO_ENCODER_5V = 1 << 3,
        VBUS_AC_POWER_1 = 1 << 4,
        VBUS_AC_POWER_2 = 1 << 5,
        AC_POWER = 1 << 6,
        STO_1 = 1 << 8,
        STO_2 = 1 << 9,
        MAIN_ENCODER = 1 << 10,
        AUX_ENCODER = 1 << 11,
        IGBT_BRIDGE = 1 << 13,
        ISO_5V = 1 << 14,

    }
}
