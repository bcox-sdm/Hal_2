using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers
{
    public static class Controller0_Registers
    {
        public const string EXTRUDER_SYNCHRONIZATION_ENABLED_E0 = "AGenData[102]";	//From file: controller0.cnc_extruder.pup2
        public const string TEMPERATURE_REFERENCE_LAST_H0 = "AGenData[205]";	//From file: controller0.cnc_to_com.pup2
        public const string TEMPERATURE_REFERENCE_H0 = "AGenData[201]";	//From file: controller0.cnc_to_com.pup2
        public const string TEMPERATURE_MIN_LIMIT_H0 = "AGenData[208]";	//From file: controller0.cnc_to_com.pup2
        public const string TEMPERATURE_MAX_LIMIT_H0 = "AGenData[207]";	//From file: controller0.cnc_to_com.pup2
        public const string EXTRUDER_MOTION_MODE_E0 = "AGenData[103]";	//From file: controller0.cnc_extruder.pup2
        public const string ABOVE_TEMPERATURE_H0 = "AGenData[203]";	//From file: controller0.cnc_to_com.pup2
        public const string PREVIOUS_CNC_VELOCITY = "AGenData[191]";	//From file: controller0.cnc_extruder.pup2
        public const string EXTRUDER_TARGET_E0 = "AGenData[100]";	//From file: controller0.cnc_extruder.pup2
        public const string EXTRUDER_KVALUE_E0 = "AGenData[190]";	//From file: controller0.cnc_extruder.pup2
        public const string EXTRUDER_RATIO_E0 = "AGenData[120]";	//From file: controller0.cnc_extruder.pup2
        public const string EXTRUDER_SPEED_E0 = "AGenData[101]";	//From file: controller0.cnc_extruder.pup2
        public const string IS_SIMULATION_T1 = "AGenData[801]";	//From file: controller0.main.pup2
        public const string IS_SIMULATION_T0 = "AGenData[800]";	//From file: controller0.main.pup2
        public const string TEMPERATURE_H0 = "AGenData[206]";	//From file: controller0.cnc_to_com.pup2
        public const string LAST_Z1_POSITION = "AGenData[400]";	//From file: controller0.cnc_to_com.pup2
        public const string G_TX_BUFFER = "AGenData[300]";	//From file: controller0.main.pup2
        public const string K2_H0 = "AGenData[803]";	//From file: controller0.main.pup2
        public const string K2_H1 = "AGenData[805]";	//From file: controller0.main.pup2
        public const string K1_H1 = "AGenData[804]";	//From file: controller0.main.pup2
        public const string K1_H0 = "AGenData[802]";	//From file: controller0.main.pup2
        public const string LOCK = "AGenData[806]"; //From file: controller0.main.pup2
        public const string START_TOUCH_ROUTINE = "AGenData[500]";	//From file: controller0.routines.pup2
        public const string LAST_START_TOUCH_ROUTINE = "AGenData[501]";	//From file: controller0.routines.pup2
        public const string TOUCH_ROUTINE_ACTIVE = "AGenData[502]";	//From file: controller0.routines.pup2
        public const string FAST_SPEED = "AGenData[504]";	//From file: controller0.routines.pup2
        public const string LOW_SPEED = "AGenData[505]";	//From file: controller0.routines.pup2
        public const string SAMPLE = "AGenData[503]";	//From file: controller0.routines.pup2
    }
}
