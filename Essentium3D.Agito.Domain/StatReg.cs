using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// From Agito Table StatReg
    /// </summary>
    [Flags]
    public enum StatReg
    {

        NO_STATUS = 0,
        COMMUTATION_DONE    = 1 << 0, 
        REGEN_ON            = 1 << 1, 
        RESERVED            = 1 << 2, 
        MAX_VBUS            = 1 << 3,   // Warning
        MIN_VBUS            = 1 << 4,   // Warning
        MAIN_RELAY_ON       = 1 << 5,   
        MAX_VBUS_ABS        = 1 << 6,   // Warning

        VBUS_LOW_WARNING    = 1 << 7,   // Warning
        VBUS_MID_WARNING    = 1 << 8,    // Warning
        VBUS_HI_WARNING     = VBUS_LOW_WARNING & VBUS_MID_WARNING,  // Warning

        CURR_LOW_WARNING    = 1 << 9,   // Warning
        CURR_MID_WARNING    = 1 << 10,   // Warning
        CURR_HI_WARNING     = CURR_LOW_WARNING & CURR_MID_WARNING,  // Warning

        PWR_TEMP_LOW_WARNING    = 1 << 11,  // Warning
        PWR_TEMP_MID_WARNING    = 1 << 12,  // Warning
        PWR_TEMP_HI_WARNING     = PWR_TEMP_LOW_WARNING & PWR_TEMP_MID_WARNING, // Warning

        SATURATION_LOW_WARNING  = 1 << 13,  // Warning
        SATURATION_MID_WARNING  = 1 << 14,  // Warning
        SATURATION_HI_WARNING   = SATURATION_LOW_WARNING & SATURATION_MID_WARNING,  // Warning

        MOTOR_TEMP_LOW_WARNING  = 1 << 15,  // Warning
        MOTOR_TEMP_MID_WARNING  = 1 << 16,  // Warning
        MOTOR_TEMP_HI_WARNING   = MOTOR_TEMP_LOW_WARNING & MOTOR_TEMP_MID_WARNING,  // Warning

        REV_LIMIT          = 1 << 17,      // Warning
        FWD_LIMIT          = 1 << 18,      // Warning
        REV_POS_REF_LIMIT  = 1 << 19,      // Warning
        FWD_POS_REF_LIMIT  = 1 << 20,      // Warning
        CURR_SATURATION_ACTIVE = 1 << 21,  // Warning
        VOL_SATURATION_ACTIVE = 1 << 22,   // Warning
        VEL_SATURATION_ACTIVE = 1 << 23,   // Warning

        OTHER_WARNING_1 = 1 << 24,         // Warning
        I2T_CURR_LIMIT  = 1 << 25,         // Warning

        CALC_FILTERS_NEEDED        = 1 << 26,  // Warning
        CALC_FILTERS_FAILED        = 1 << 27,  // Error
        DYNAMIC_BREAK_ACTIVE       = 1 << 28,
        STATIC_BREAK_LOCK_REQUEST  = 1 << 29,
        HOME_SWITCH_ENABLED        = 1 << 30,
    }
}
