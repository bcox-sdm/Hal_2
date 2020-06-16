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
        COMMUTATION_DONE    = 1 << 0, 
        REGEN_ON            = 1 << 1, 
        RESERVED            = 1 << 2, 
        MAX_VBUS            = 1 << 3, 
        MIN_VBUS            = 1 << 4, 
        MAIN_RELAY_ON       = 1 << 5,
        MAX_VBUS_ABS        = 1 << 6, 

        VBUS_LOW_WARNING    = 1 << 7, 
        VBUS_MID_WARNING    = 1 << 8, 
        VBUS_HI_WARNING     = VBUS_LOW_WARNING & VBUS_MID_WARNING,

        CURR_LOW_WARNING    = 1 << 9, 
        CURR_MID_WARNING    = 1 << 10, 
        CURR_HI_WARNING     = CURR_LOW_WARNING & CURR_MID_WARNING,

        PWR_TEMP_LOW_WARNING    = 1 << 11, 
        PWR_TEMP_MID_WARNING    = 1 << 12, 
        PWR_TEMP_HI_WARNING     = PWR_TEMP_LOW_WARNING & PWR_TEMP_MID_WARNING,

        SATURATION_LOW_WARNING  = 1 << 13,
        SATURATION_MID_WARNING  = 1 << 14,
        SATURATION_HI_WARNING   = SATURATION_LOW_WARNING & SATURATION_MID_WARNING,

        MOTOR_TEMP_LOW_WARNING  = 1 << 15,
        MOTOR_TEMP_MID_WARNING  = 1 << 16,
        MOTOR_TEMP_HI_WARNING   = MOTOR_TEMP_LOW_WARNING & MOTOR_TEMP_MID_WARNING,

        REV_LIMIT          = 1 << 17,
        FWD_LIMIT          = 1 << 18,
        REV_POS_REF_LIMIT  = 1 << 19,
        FWD_POS_REF_LIMIT  = 1 << 20,
        CURR_SATURATION_ACTIVE = 1 << 21,
        VOL_SATURATION_ACTIVE = 1 << 22,
        VEL_SATURATION_ACTIVE = 1 << 23,

        OTHER_WARNING_1 = 1 << 24,
        I2T_CURR_LIMIT  = 1 << 25,

        CALC_FILTERS_NEEDED        = 1 << 26,
        CALC_FILTERS_FAILED        = 1 << 27,
        DYNAMIC_BREAK_ACTIVE       = 1 << 28,
        STATIC_BREAK_LOCK_REQUEST  = 1 << 29,
        HOME_SWITCH_ENABLED        = 1 << 30,
    }
}
