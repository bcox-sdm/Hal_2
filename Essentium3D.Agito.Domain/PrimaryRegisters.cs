using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    public static class PrimaryRegisters
    {
        public const string TEMP_REF_CNC_H1_LAST = "TempRefCNC_H1_Last"; // special case
        public const string TEMP_REF_CNC_H1 = "TempRefCNC_H1";
        public const string EXT_SYNC_ENABLE = "ExtSyncEnable";
        public const string EXT_MOTION_MODE = "ExtMotionMode";
        public const string IS_SIMULATION = "IsSimulation";
        public const string EXT_C_RATIO = "Ext_c_ratio";
        public const string TEMP_REF_H1 = "TempRef_H1";
        public const string TEMP_REF_H2 = "TempRef_H2";
        public const string PREV_CNCVEL = "PrevCNCVel";
        public const string TEMP_MIN_H1 = "TempMin_H1";
        public const string TEMP_MAX_H1 = "TempMax_H1";
        public const string AXES_RESET = "AxesReset";
        public const string AXES_VALID = "AxesValid";
        public const string AT_TEMP_H1 = "AtTemp_H1";
        public const string LAST_CPOS = "LastCPos";
        public const string T_XBUFFER = "TXBuffer";
        public const string EXT_SPEED = "ExtSpeed";
        public const string K_VALUE = "K_Value";
        public const string TEMP_H1 = "Temp_H1";
        public const string EXT_TRGT = "ExtTrgt";
        public const string K2_H1 = "K2_H1";
        public const string K1_H1 = "K1_H1";
        public const string Z_POS = "ZPos";

        //Generic Heater naemes
        public const string TEMP_REF_H = "TempRef_H";
    }
}
