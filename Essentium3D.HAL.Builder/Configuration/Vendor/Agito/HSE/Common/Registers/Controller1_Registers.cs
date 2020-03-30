using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers
{
    class Controller1_Registers
    {

        public const string EXTRUDER_SYNCHRONIZATION_ENABLED_E1 = "AGenData[102]";	//From file: controller1.cnc_extruder.pup2
        public const string TEMPERATURE_REFERENCE_LAST_H1 = "AGenData[205]";	//From file: controller1.cnc_to_com.pup2
        public const string TEMPERATURE_REFERENCE_H1 = "AGenData[201]";	//From file: controller1.cnc_to_com.pup2
        public const string TEMPERATURE_MIN_LIMIT_H1 = "AGenData[208]";	//From file: controller1.cnc_to_com.pup2
        public const string TEMPERATURE_MAX_LIMIT_H1 = "AGenData[207]";	//From file: controller1.cnc_to_com.pup2
        public const string EXTRUDER_MOTION_MODE_E1 = "AGenData[103]";	//From file: controller1.cnc_extruder.pup2
        public const string ABOVE_TEMPERATURE_H1 = "AGenData[203]";	//From file: controller1.cnc_to_com.pup2
        public const string PREVIOUS_CNC_VELOCITY = "AGenData[191]";	//From file: controller1.cnc_extruder.pup2
        public const string EXTRUDER_KVALUE_E1 = "AGenData[190]";	//From file: controller1.cnc_extruder.pup2
        public const string EXTRUDER_TARGET_E1 = "AGenData[100]";	//From file: controller1.cnc_extruder.pup2
        public const string EXTRUDER_SPEED_E1 = "AGenData[101]";	//From file: controller1.cnc_extruder.pup2
        public const string EXTRUDER_RATIO_E1 = "AGenData[120]";	//From file: controller1.cnc_extruder.pup2
        public const string IS_SIMULATION_T0 = "AGenData[800]";	//From file: controller1.main.pup2
        public const string IS_SIMULATION_T1 = "AGenData[801]";	//From file: controller1.main.pup2
        public const string TEMPERATURE_H1 = "AGenData[206]";	//From file: controller1.cnc_to_com.pup2
        public const string LAST_Z1_POSITION = "AGenData[400]";	//From file: controller1.cnc_to_com.pup2
        public const string G_TX_BUFFER = "AGenData[300]";	//From file: controller1.cnc_to_com.pup2
        public const string K1_H1 = "AGenData[804]";	//From file: controller1.main.pup2
        public const string K2_H1 = "AGenData[805]";	//From file: controller1.main.pup2
        public const string K2_H0 = "AGenData[803]";	//From file: controller1.main.pup2
        public const string K1_H0 = "AGenData[802]";	//From file: controller1.main.pup2
    }
}
