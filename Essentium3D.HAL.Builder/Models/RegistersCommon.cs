using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Models
{
    public class RegistersCommon101 : RegistersCommon
    {
        #region Properties

        public sealed override string TEMPERATURE_REFERENCE_H1 { get; } = "AGenData[211]";  //From file: controller101.cnc_heater.pup2
        public sealed override string TEMPERATURE_REFERENCE_H0 { get; } = "AGenData[201]";  //From file: controller101.cnc_heater.pup2
        public sealed override string TEMPERATURE_H0 { get; } = "EUserParam[1]";    //From file: controller101.cnc_heater.pup2
        public sealed override string TEMPERATURE_H1 { get; } = "FUserParam[1]";    //From file: controller101.cnc_heater.pup2
        public string PRINT_PAUSED { get; } = "AGenData[600]";  //HAL Layer Register
        public string MCODE_REQUEST_BED { get; } = "AGenData[605]";
        public string MCODE_SETPOINT_BED { get; } = "AGenData[606]";
        public string MCODE_REQUEST_IR1 { get; } = "AGenData[607]";
        public string MCODE_SETPOINT_IR1 { get; } = "AGenData[608]";
        public string MCODE_REQUEST_IR2 { get; } = "AGenData[609]";
        public string MCODE_SETPOINT_IR2 { get; } = "AGenData[610]";
        public string MCODE_REQUEST_FF { get; } = "AGenData[611]";
        public string MCODE_SETPOINT_FF { get; } = "AGenData[612]";
        public string EXTRUDER_SPEED_E0 { get; } = "DUserParam[2]";     //From file: controller101.cnc_extruder.pup2
        public string EXTRUDER_RATIO_E0 { get; } = "DUserParam[5]";     //From file: controller101.cnc_extruder.pup2
        public string JAM_DETECTION_COUNTER_E0 = "DUserParam[9]";
        public string PROBE_SOURCE_CAL { get; } = "AGenData[525]";  //From file: controller101.routines.pup2
        public string PART_FAN_T0_DUTY { get; } = "DUserParam[21]";     //From file: controller101.fancontrol.pup2
        public string PART_FAN_T1_DUTY { get; } = "GUserParam[21]";     //From file: controller101.fancontrol.pup2
        public string SAMPLE_T0 { get; } = "AGenData[503]";     //From file: controller101.routines.pup2
        public string FAST_SPEED { get; } = "AGenData[504]";    //From file: controller101.routines.pup2
        public string SAMPLE_T1 { get; } = "AGenData[513]";     //From file: controller101.routines.pup2
        public string LOW_SPEED { get; } = "AGenData[505]";     //From file: controller101.routines.pup2
        public string MIN_Z_CAL { get; } = "AGenData[524]";     //From file: controller101.routines.pup2
        public string TOUCH_DONE_CAL { get; } = "AGenData[521]";    //From file: controller101.routines.pup2
        public string TOUCH_DONE_T1 { get; } = "AGenData[511]";     //From file: controller101.routines.pup2
        public string TOUCH_DONE_T0 { get; } = "AGenData[501]";     //From file: controller101.routines.pup2
        public string SAMPLE_CAL { get; } = "AGenData[523]";    //From file: controller101.routines.pup2
        public string EXTRUDER_SYNCHRONIZATION_ENABLED_E0 { get; } = "DUserParam[3]";   //From file: controller101.cnc_extruder.pup2
        public string TEMPERATURE_REFERENCE_LAST_H0 { get; } = "AGenData[205]";     //From file: controller101.cnc_heater.pup2
        public string TEMPERATURE_REFERENCE_LAST_H1 { get; } = "AGenData[215]";     //From file: controller101.cnc_heater.pup2
        public string TEMPERATURE_MAX_LIMIT_H1 { get; } = "AGenData[217]";  //From file: controller101.cnc_heater.pup2
        public string EXTRUDER_MOTION_MODE_E0 { get; } = "DUserParam[4]";   //From file: controller101.cnc_extruder.pup2
        public string START_TOUCH_ROUTINE_CAL { get; } = "AGenData[520]";   //From file: controller101.routines.pup2
        public string START_TOUCH_ROUTINE_T1 { get; } = "AGenData[510]";    //From file: controller101.routines.pup2
        public string START_TOUCH_ROUTINE_T0 { get; } = "AGenData[500]";    //From file: controller101.routines.pup2
        public string ABOVE_TEMPERATURE_H1 { get; } = "AGenData[213]";  //From file: controller101.cnc_heater.pup2
        public string TEMPERATURE_MIN_LIMIT_H0 { get; } = "AGenData[208]";  //From file: controller101.cnc_heater.pup2
        public string TEMPERATURE_MIN_LIMIT_H1 { get; } = "AGenData[218]";  //From file: controller101.cnc_heater.pup2
        public string TEMPERATURE_MAX_LIMIT_H0 { get; } = "AGenData[207]";     //From file: controller101.cnc_heater.pup2
        public string TEMPERATURE_SET_FLAG_H0 { get; } = "AGenData[225]";   //From file: Controller101.CNC_HEATER.pup2
        public string TEMPERATURE_SET_FLAG_H1 { get; } = "AGenData[226]";   //From file: Controller101.CNC_HEATER.pup2
        public string PREVIOUS_CNC_VELOCITY_E0 { get; } = "DUserParam[7]";  //From file: controller101.cnc_extruder.pup2
        public string ABOVE_TEMPERATURE_H0 { get; } = "AGenData[203]";  //From file: controller101.cnc_heater.pup2
        public string EXTRUDER_KVALUE_E0 { get; } = "DUserParam[6]";    //From file: controller101.cnc_extruder.pup2
        public string EXTRUDER_KVALUE_E1 { get; } = "DUserParam[8]";    //From file: controller101.cnc_extruder.pup2
        public string EXTRUDER_TARGET_E0 { get; } = "DUserParam[1]";    //From file: controller101.cnc_extruder.pup2
        public string PART_FAN_T0_ENABLE { get; } = "DUserParam[20]";   //From file: controller101.fancontrol.pup2
        public string PART_FAN_T1_ENABLE { get; } = "GUserParam[20]";     //From file: controller101.fancontrol.pup2

        #endregion Properties
    }

    public class RegistersCommon103 : RegistersCommon
    {
        #region Properties

        public sealed override string TEMPERATURE_REFERENCE_H1 { get; } = "AGenData[302]";	//From file: Controller103.tempcontrol.pup2
        public sealed override string TEMPERATURE_REFERENCE_H0 { get; } = "AGenData[301]"; //From file: Controller103.tempcontrol.pup2
        public sealed override string TEMPERATURE_H1 { get; } = "DUserParam[1]";	//From file: Controller103.tempcontrol.pup2
        public sealed override string TEMPERATURE_H0 { get; } = "CUserParam[1]";   //From file: Controller103.tempcontrol.pup2

        #endregion Properties
    }

    public abstract class RegistersCommon
    {
        #region Description
        /*
         *	Description:
         *		[None]
         *	
         *	Application:
         *		[None]
         *		
         *	Developer:
         *		These common register names are the reason why we cannot combime both controller values into a single 280/240 class or list. 
         *		i.e. these values will be duplicated for both controllers
         */
        #endregion Description

        #region Properties

        public abstract string TEMPERATURE_REFERENCE_H1 { get; }
        public abstract string TEMPERATURE_REFERENCE_H0 { get; }
        public abstract string TEMPERATURE_H0 { get; }
        public abstract string TEMPERATURE_H1 { get; }
        public string LOCK { get; } = "AGenData[806]";     //From file: Controller103.main.pup2
        public string K2_H0 { get; } = "AGenData[803]";  //From file: Controller103.main.pup2
        public string IS_SIMULATION_T1 { get; } = "AGenData[801]";  //(GLOBAL) From file: controller101.main.pup2
        public string IS_SIMULATION_T0 { get; } = "AGenData[800]";	//From file: Controller103.main.pup2
        public string K1_H1 { get; } = "AGenData[804]";     //(GLOBAL) From file: controller101.main.pup2
        public string K2_H1 { get; } = "AGenData[805]";	//From file: Controller103.main.pup2
        public string K1_H0 { get; } = "AGenData[802]";     //(GLOBAL) From file: controller101.main.pup2

        #endregion Properties
    }
}
