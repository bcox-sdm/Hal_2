using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Data
{
    public class Registers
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
         *		[None]
         *		
         */
        #endregion Description

        #region Members



        #endregion Members

        #region Properties



        #endregion Properties

        #region Constructor



        #endregion Constructor

        #region Events



        #endregion Events

        #region Methods

        #region Public



        #endregion Public

        #region Protected



        #endregion Protected

        #region Private



        #endregion Private

        #endregion Methods

        #region Nested



        #endregion Nested
    }

    public static class Controller101_Registers240
    {
        #region Members
        
        //DefineVar directives
        public const string EXTRUDER_SYNCHRONIZATION_ENABLED_E0 = "DUserParam[3]";	 //From file: controller101.cnc_extruder.pup2
        public const string TEMPERATURE_REFERENCE_LAST_H0 = "AGenData[205]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_REFERENCE_LAST_H1 = "AGenData[215]";	 //From file: controller101.cnc_heater.pup2
        public const string FEED_FORWARD_COMPENSATION_H1 = "FUserParam[14]";	 //From file: controller101.cnc_heater.pup2
        public const string FEED_FORWARD_COMPENSATION_H0 = "EUserParam[14]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_REFERENCE_H1 = "AGenData[211]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_ERROR_LAST_H0 = "EUserParam[9]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_ERROR_LAST_H1 = "FUserParam[9]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_REFERENCE_H0 = "AGenData[201]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_MIN_LIMIT_H0 = "AGenData[208]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_MIN_LIMIT_H1 = "AGenData[218]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_MAX_LIMIT_H0 = "AGenData[207]";     //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_SET_FLAG_H0 = "AGenData[225]";	 //From file: Controller101.CNC_HEATER.pup2
        public const string TEMPERATURE_SET_FLAG_H1 = "AGenData[226]";	 //From file: Controller101.CNC_HEATER.pup2
        public const string PREVIOUS_CNC_VELOCITY_E0 = "DUserParam[7]";	 //From file: controller101.cnc_extruder.pup2
        public const string CONTROL_DIFFERENTIAL_H0 = "EUserParam[4]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_MAX_LIMIT_H1 = "AGenData[217]";	 //From file: controller101.cnc_heater.pup2
        public const string CONTROL__DIFFERENTIAL_H1 = "FUserParam[4]";	 //From file: controller101.cnc_heater.pup2
        public const string EXTRUDER_MOTION_MODE_E0 = "DUserParam[4]";	 //From file: controller101.cnc_extruder.pup2
        public const string START_TOUCH_ROUTINE_CAL = "AGenData[520]";	 //From file: controller101.routines.pup2
        public const string TEMPERATURE_HB_FAN_H0 = "AGenData[209]";	 //From file: controller101.cnc_heater.pup2
        public const string START_TOUCH_ROUTINE_T1 = "AGenData[510]";	 //From file: controller101.routines.pup2
        public const string START_TOUCH_ROUTINE_T0 = "AGenData[500]";	 //From file: controller101.routines.pup2
        public const string TEMPERATURE_HB_FAN_H1 = "AGenData[219]";	 //From file: controller101.cnc_heater.pup2
        public const string ABOVE_TEMPERATURE_H1 = "AGenData[213]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_ERROR_H0 = "EUserParam[2]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_ERROR_H1 = "FUserParam[2]";	 //From file: controller101.cnc_heater.pup2
        public const string ABOVE_TEMPERATURE_H0 = "AGenData[203]";	 //From file: controller101.cnc_heater.pup2
        public const string EXTRUDER_KVALUE_E0_1 = "DUserParam[8]";	 //From file: controller101.cnc_extruder.pup2
        public const string CONTROL_INTEGRAL_H1 = "FUserParam[3]";	 //From file: controller101.cnc_heater.pup2
        public const string CONTROL_INTEGRAL_H0 = "EUserParam[3]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_LAST_H1 = "FUserParam[13]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_LAST_H0 = "EUserParam[13]";	 //From file: controller101.cnc_heater.pup2
        public const string EXTRUDER_KVALUE_E0 = "DUserParam[6]";	 //From file: controller101.cnc_extruder.pup2
        public const string EXTRUDER_KVALUE_E1 = "DUserParam[8]";	 //From file: controller101.cnc_extruder.pup2
        public const string EXTRUDER_TARGET_E0 = "DUserParam[1]";	 //From file: controller101.cnc_extruder.pup2
        public const string PART_FAN_T0_ENABLE = "DUserParam[20]";	 //From file: controller101.fancontrol.pup2
        public const string CONTROL_PID_OUT_H1 = "FUserParam[8]";	 //From file: controller101.cnc_heater.pup2
        public const string PART_FAN_T1_ENABLE = "GUserParam[20]";	 //From file: controller101.fancontrol.pup2
        public const string OPEN_LOOP_RATIO_H0 = "EUserParam[35]";	 //From file: controller101.cnc_heater.pup2
        public const string OPEN_LOOP_RATIO_H1 = "FUserParam[35]";	 //From file: controller101.cnc_heater.pup2
        public const string CONTROL_PID_OUT_H0 = "EUserParam[8]";     //From file: controller101.cnc_heater.pup2
        public const string TOOL_HEAD_TRIGGER = "AGenData[530]";	 //From file: controller101.main.pup2
        public const string HEAD_STATE = "AGenData[531]";	 //From file: controller101.main.pup2
        public const string EXTRUDER_SPEED_E0 = "DUserParam[2]";	 //From file: controller101.cnc_extruder.pup2
        public const string EXTRUDER_RATIO_E0 = "DUserParam[5]";	 //From file: controller101.cnc_extruder.pup2
        public const string PROBE_SOURCE_CAL = "AGenData[525]";	 //From file: controller101.routines.pup2
        public const string IS_SIMULATION_T1 = "AGenData[801]";	 //(GLOBAL) From file: controller101.main.pup2
        public const string IS_SIMULATION_T0 = "AGenData[800]";	 //(GLOBAL) From file: controller101.main.pup2
        public const string PART_FAN_T0_DUTY = "DUserParam[21]";	 //From file: controller101.fancontrol.pup2
        public const string PART_FAN_T1_DUTY = "GUserParam[21]";	 //From file: controller101.fancontrol.pup2
        public const string TEMPERATURE_H0 = "EUserParam[1]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMPERATURE_H1 = "FUserParam[1]";	 //From file: controller101.cnc_heater.pup2
        public const string SQUARE_TEST_H0 = "EUserParam[34]";	 //From file: controller101.cnc_heater.pup2
        public const string TOUCH_DONE_CAL = "AGenData[521]";	 //From file: controller101.routines.pup2
        public const string SQUARE_TEST_H1 = "FUserParam[34]";	 //From file: controller101.cnc_heater.pup2
        public const string TEMP_SENSOR_H0 = "AGenData[950]";	 //From file: controller101.cnc_heater.pup2
        public const string TOUCH_DONE_T1 = "AGenData[511]";	 //From file: controller101.routines.pup2
        public const string TOUCH_DONE_T0 = "AGenData[501]";	 //From file: controller101.routines.pup2
        public const string SAMPLE_CAL = "AGenData[523]";	 //From file: controller101.routines.pup2
        public const string G_TX_BUFFER = "AGenData[300]";	 //(GLOBAL) From file: controller101.main.pup2
        public const string END_TIME_H1 = "FUserParam[12]";	 //From file: controller101.cnc_heater.pup2
        public const string END_TIME_H0 = "EUserParam[12]";	 //From file: controller101.cnc_heater.pup2
        public const string SAMPLE_T0 = "AGenData[503]";	 //From file: controller101.routines.pup2
        public const string FAST_SPEED = "AGenData[504]";	 //From file: controller101.routines.pup2
        public const string SENSOR_H0 = "EUserParam[10]";	 //From file: controller101.cnc_heater.pup2
        public const string SAMPLE_T1 = "AGenData[513]";	 //From file: controller101.routines.pup2
        public const string SENSOR_H1 = "FUserParam[10]";	 //From file: controller101.cnc_heater.pup2
        public const string LOW_SPEED = "AGenData[505]";	 //From file: controller101.routines.pup2
        public const string MIN_Z_CAL = "AGenData[524]";	 //From file: controller101.routines.pup2
        public const string KI_H0 = "EUserParam[6]";	 //From file: controller101.cnc_heater.pup2
        public const string KD_H1 = "FUserParam[7]";	 //From file: controller101.cnc_heater.pup2
        public const string KI_H1 = "FUserParam[6]";	 //From file: controller101.cnc_heater.pup2
        public const string KP_H1 = "FUserParam[5]";	 //From file: controller101.cnc_heater.pup2
        public const string K1_H0 = "AGenData[802]";	 //(GLOBAL) From file: controller101.main.pup2
        public const string KD_H0 = "EUserParam[7]";	 //From file: controller101.cnc_heater.pup2
        public const string K2_H0 = "AGenData[803]";	 //(GLOBAL) From file: controller101.main.pup2
        public const string K1_H1 = "AGenData[804]";	 //(GLOBAL) From file: controller101.main.pup2
        public const string K2_H1 = "AGenData[805]";	 //(GLOBAL) From file: controller101.main.pup2
        public const string KP_H0 = "EUserParam[5]";	 //From file: controller101.cnc_heater.pup2
        public const string LOCK = "AGenData[806]";     //(GLOBAL) From file: controller101.main.pup2


        public const string PRINT_PAUSED = "AGenData[600]";  //HAL Layer Register
        public const string MCODE_REQUEST_BED = "AGenData[605]";
        public const string MCODE_SETPOINT_BED = "AGenData[606]";
        public const string MCODE_REQUEST_IR1 = "AGenData[607]";
        public const string MCODE_SETPOINT_IR1 = "AGenData[608]";
        public const string MCODE_REQUEST_IR2 = "AGenData[609]";
        public const string MCODE_SETPOINT_IR2 = "AGenData[610]";
        public const string MCODE_REQUEST_FF = "AGenData[611]";
        public const string MCODE_SETPOINT_FF = "AGenData[612]";

        public const string T0_StartPrintMode = "GUserParam[1]";
        public const string T0_StartTouchMode = "GUserParam[2]";
        public const string T0_StartHome = "GUserParam[3]";
        public const string T0_PrintPosition = "GUserParam[4]";
        public const string T0_TouchDistance = "GUserParam[5]";
        public const string T1_StartPrintMode = "GUserParam[11]";
        public const string T1_StartTouchMode = "GUserParam[12]";
        public const string T1_StartHome = "GUserParam[13]";
        public const string T1_PrintPosition = "GUserParam[14]";
        public const string T1_TouchDistance = "GUserParam[15]";
        public const string FastHome = "GUserParam[31]";
        public const string SlowHome = "GUserParam[32]";
        public const string SwapSpeed = "GUserParam[33]";
        public const string T0ToReference = "GUserParam[34]";
        public const string ActiveHead = "GUserParam[35]";

        #endregion Members
    }

    public static class Controller101_Registers280
    {
        #region Members
        
        public const string EXTRUDER_SYNCHRONIZATION_ENABLED_E0 = "DUserParam[3]";	//From file: controller0.cnc_extruder.pup2
        public const string EXTRUDER_SYNCHRONIZATION_ENABLED_E1 = "GUserParam[3]";  //From file: controller0.cnc_extruder.pup2

        public const string TEMPERATURE_REFERENCE_H0 = "AGenData[201]";	//From file: controller0.cnc_to_com.pup2
        public const string ABOVE_TEMPERATURE_H0 = "AGenData[203]";	//From file: controller0.cnc_to_com.pup2
        public const string TEMPERATURE_REFERENCE_LAST_H0 = "AGenData[205]";	//From file: controller0.cnc_to_com.pup2
        public const string TEMPERATURE_H0 = "AGenData[206]";	//From file: controller0.cnc_to_com.pup2
        public const string TEMPERATURE_MAX_LIMIT_H0 = "AGenData[207]";	//From file: controller0.cnc_to_com.pup2
        public const string TEMPERATURE_MIN_LIMIT_H0 = "AGenData[208]";  //From file: controller0.cnc_to_com.pup2

        public const string TEMPERATURE_REFERENCE_H1 = "AGenData[211]";	//From file: controller0.cnc_to_com.pup2
        public const string ABOVE_TEMPERATURE_H1 = "AGenData[213]";	//From file: controller0.cnc_to_com.pup2
        public const string TEMPERATURE_REFERENCE_LAST_H1 = "AGenData[215]";	//From file: controller0.cnc_to_com.pup2
        public const string TEMPERATURE_H1 = "AGenData[216]";	//From file: controller0.cnc_to_com.pup2
        public const string TEMPERATURE_MAX_LIMIT_H1 = "AGenData[217]";	//From file: controller0.cnc_to_com.pup2
        public const string TEMPERATURE_MIN_LIMIT_H1 = "AGenData[218]";  //From file: controller0.cnc_to_com.pup2

        public const string TEMPERATURE_SET_FLAG_H0 = "AGenData[225]";	//From file: controller0.cnc_to_com.pup2
        public const string TEMPERATURE_SET_FLAG_H1 = "AGenData[226]";	//From file: controller0.cnc_to_com.pup2

        public const string PART_FAN_T0_ENABLE = "DUserParam[20]";	//From file: controller0.fancontrol.pup2
        public const string PART_FAN_T0_DUTY = "DUserParam[21]";	//From file: controller0.fancontrol.pup2
        public const string PART_FAN_T1_ENABLE = "GUserParam[20]";	//From file: controller0.fancontrol.pup2
        public const string PART_FAN_T1_DUTY = "GUserParam[21]";	//From file: controller0.fancontrol.pup2

        public const string PREVIOUS_CNC_VELOCITY_E0 = "DUserParam[7]";	//From file: controller0.cnc_extruder.pup2
        public const string PREVIOUS_CNC_VELOCITY_E1 = "GUserParam[7]";	//From file: controller0.cnc_extruder.pup2
        public const string EXTRUDER_MOTION_MODE_E1 = "GUserParam[4]";	//From file: controller0.cnc_extruder.pup2
        public const string EXTRUDER_MOTION_MODE_E0 = "DUserParam[4]";  //From file: controller0.cnc_extruder.pup2

        public const string START_TOUCH_ROUTINE_T0 = "AGenData[500]";  //From file: controller0.routines.pup2
        public const string TOUCH_DONE_T0 = "AGenData[501]";	//From file: controller0.routines.pup2
        public const string SAMPLE_T0 = "AGenData[503]";  //From file: controller0.routines.pup2
        public const string FAST_SPEED = "AGenData[504]";	//From file: controller0.routines.pup2
        public const string LOW_SPEED = "AGenData[505]";  //From file: controller0.routines.pup2

        public const string START_TOUCH_ROUTINE_T1 = "AGenData[510]";  //From file: controller0.routines.pup2
        public const string TOUCH_DONE_T1 = "AGenData[511]";	//From file: controller0.routines.pup2
        public const string SAMPLE_T1 = "AGenData[513]";  //From file: controller0.routines.pup2

        public const string PRINT_PAUSED = "AGenData[600]";  //HAL Layer Register
        public const string GOOD_STATE_FLAG = "AGenData[650]";  //HAL Layer Register

        public const string START_TOUCH_ROUTINE_CAL = "AGenData[520]";  //From file: controller0.routines.pup2
        public const string TOUCH_DONE_CAL = "AGenData[521]";	//From file: controller0.routines.pup2
        public const string SAMPLE_CAL = "AGenData[523]";  //From file: controller0.routines.pup2
        public const string MIN_Z_CAL = "AGenData[524]";	//From file: controller0.routines.pup2
        public const string PROBE_SOURCE_CAL = "AGenData[525]";  //From file: controller0.routines.pup2

        public const string MCODE_REQUEST_BED = "AGenData[605]";
        public const string MCODE_SETPOINT_BED = "AGenData[606]";
        public const string MCODE_REQUEST_IR1 = "AGenData[607]";
        public const string MCODE_SETPOINT_IR1 = "AGenData[608]";
        public const string MCODE_REQUEST_IR2 = "AGenData[609]";
        public const string MCODE_SETPOINT_IR2 = "AGenData[610]";
        public const string MCODE_REQUEST_FF = "AGenData[611]";
        public const string MCODE_SETPOINT_FF = "AGenData[612]";
        public const string MCODE_SETPOINT_POT_FF = "AGenData[613]";


        public const string EXTRUDER_KVALUE_E0 = "DUserParam[6]";	//From file: controller0.cnc_extruder.pup2
        public const string EXTRUDER_KVALUE_E1 = "GUserParam[6]";	//From file: controller0.cnc_extruder.pup2
        public const string EXTRUDER_TARGET_E0 = "DUserParam[1]";	//From file: controller0.cnc_extruder.pup2
        public const string EXTRUDER_TARGET_E1 = "GUserParam[1]";	//From file: controller0.cnc_extruder.pup2
        public const string EXTRUDER_SPEED_E1 = "GUserParam[2]";	//From file: controller0.cnc_extruder.pup2
        public const string EXTRUDER_RATIO_E1 = "GUserParam[5]";	//From file: controller0.cnc_extruder.pup2
        public const string EXTRUDER_RATIO_E0 = "DUserParam[5]";	//From file: controller0.cnc_extruder.pup2
        public const string EXTRUDER_SPEED_E0 = "DUserParam[2]";	//From file: controller0.cnc_extruder.pup2
        public const string JAM_DETECTION_COUNTER_E0 = "DUserParam[9]";
        public const string JAM_DETECTION_COUNTER_E1 = "GUserParam[9]";
        public const string BM_ENABLE_E0 = "DUserParam[10]";
        public const string BM_ENABLE_E1 = "GUserParam[10]";
        // #definevar previousKiValue_E0{D,08}

        public const string IS_SIMULATION_T0 = "AGenData[800]";	//From file: controller0.main.pup2
        public const string IS_SIMULATION_T1 = "AGenData[801]";	//From file: controller0.main.pup2
        public const string LAST_Z1_POSITION = "AGenData[400]";	//From file: controller0.cnc_to_com.pup2
        public const string G_TXBUFFER = "AGenData[300]";   //From file: controller0.main.pup2


        public const string K2_H1 = "AGenData[805]";	//From file: controller0.main.pup2
        public const string K1_H1 = "AGenData[804]";	//From file: controller0.main.pup2
        public const string K2_H0 = "AGenData[803]";	//From file: controller0.main.pup2
        public const string K1_H0 = "AGenData[802]";	//From file: controller0.main.pup2
        public const string LOCK = "AGenData[806]";  //From file: controller0.main.pup2

        public const string USER_Z_OFFSET = "AGenData[345]";  //From file: Controller0.Routines.pup2
        public const string ACTIVE_TOOL_HEAD = "AGenData[346]";  //From file: Controller0.Routines.pup2 (Written in T0/T1 code)

        public const string ERR_MAP_SWAP_ACTIVE = "AGenData[348]";  //From file: Controller0.Routines.pup2 (Used in M420 Mcode)
        public const string ENABLE_TOPO = "AGenData[349]";  //From file: Controller0.Routines.pup2
        public const string ERRMAP_TOOLHEAD = "AGenData[350]";	//From file: Controller0.Routines.pup2 (Used in M420 Mcode)

        //Dynamic JogLimits

        public const string ENABLE_DYNAMIC_JOG_LIMITS = "AGenData[100]";  //From file: Controller0.Main.pup2
        public const string SAFE_TOOLHEAD_DISTANCE = "AGenData[101]";  //From file: Controller0.Main.pup2

        // Storage for T0 Error map
        public const string MAP0_ENCODER_1 = "AGenData[351]";	//From file: Controller0.Routines.pup2
        public const string MAP0_ENCODER_2 = "AGenData[352]";	//From file: Controller0.Routines.pup2
        public const string MAP0_ENCODER_3 = "AGenData[353]";  //From file: Controller0.Routines.pup2

        public const string MAP0_START_POS_1 = "AGenData[354]";	//From file: Controller0.Routines.pup2
        public const string MAP0_START_POS_2 = "AGenData[355]";	//From file: Controller0.Routines.pup2
        public const string MAP0_START_POS_3 = "AGenData[356]";  //From file: Controller0.Routines.pup2

        public const string MAP0_NUM_ROWS_1 = "AGenData[357]";	//From file: Controller0.Routines.pup2
        public const string MAP0_NUM_CLMNS_2 = "AGenData[358]";	//From file: Controller0.Routines.pup2
        public const string MAP0_NUM_LAYERS_3 = "AGenData[359]";  //From file: Controller0.Routines.pup2

        public const string MAP0_INCREMENT_1 = "AGenData[360]";	//From file: Controller0.Routines.pup2
        public const string MAP0_INCREMENT_2 = "AGenData[361]";	//From file: Controller0.Routines.pup2
        public const string MAP0_INCREMENT_3 = "AGenData[362]";  //From file: Controller0.Routines.pup2 

        public const string MAP0_START_INDEX = "AGenData[363]";  //From file: Controller0.Routines.pup2

        // Storage for T1 Error map
        public const string MAP1_ENCODER_1 = "AGenData[364]";	//From file: Controller0.Routines.pup2
        public const string MAP1_ENCODER_2 = "AGenData[365]";	//From file: Controller0.Routines.pup2
        public const string MAP1_ENCODER_3 = "AGenData[366]";  //From file: Controller0.Routines.pup2

        public const string MAP1_START_POS_1 = "AGenData[367]";	//From file: Controller0.Routines.pup2
        public const string MAP1_START_POS_2 = "AGenData[368]";	//From file: Controller0.Routines.pup2
        public const string MAP1_START_POS_3 = "AGenData[369]";  //From file: Controller0.Routines.pup2

        public const string MAP1_NUM_ROWS_1 = "AGenData[370]";	//From file: Controller0.Routines.pup2
        public const string MAP1_NUM_CLMNS_2 = "AGenData[371]";	//From file: Controller0.Routines.pup2
        public const string MAP1_NUM_LAYERS_3 = "AGenData[372]";  //From file: Controller0.Routines.pup2

        public const string MAP1_INCREMENT_1 = "AGenData[373]";	//From file: Controller0.Routines.pup2
        public const string MAP1_INCREMENT_2 = "AGenData[374]";	//From file: Controller0.Routines.pup2
        public const string MAP1_INCREMENT_3 = "AGenData[375]";  //From file: Controller0.Routines.pup2

        public const string MAP1_START_INDEX = "AGenData[376]";  //From file: Controller0.Routines.pup2

        public const string MAP0_ZEROS_START_INDEX = "AGenData[377]";  //From file: Controller0.Routines.pup2
        public const string MAP1_ZEROS_START_INDEX = "AGenData[378]";  //From file: Controller0.Routines.pup2

        // Hozzle CTE
        public const string HOZZLE_CTE_NUM_T0 = "AGenData[379]";  //From file: Controller0.Routines.pup2
        public const string HOZZLE_CTE_DEN_T0 = "AGenData[380]";  //From file: Controller0.Routines.pup2
        public const string HOZZLE_CTE_NUM_T1 = "AGenData[381]";  //From file: Controller0.Routines.pup2
        public const string HOZZLE_CTE_DEN_T1 = "AGenData[382]";  //From file: Controller0.Routines.pup2

        #endregion Members
    }

    public class Controller103_Registers280
    {
        #region Members
        
        public const string FEED_FORWARD_COMPENSATION_H0 = "CUserParam[14]";	//From file: Controller103.tempcontrol.pup2
        public const string FEED_FORWARD_COMPENSATION_H1 = "DUserParam[14]";	//From file: Controller103.tempcontrol.pup2
        public const string TEMPERATURE_REFERENCE_H1 = "AGenData[302]";	//From file: Controller103.tempcontrol.pup2
        public const string TEMPERATURE_ERROR_LAST_H0 = "CUserParam[9]";	//From file: Controller103.tempcontrol.pup2
        public const string TEMPERATURE_REFERENCE_H0 = "AGenData[301]";	//From file: Controller103.tempcontrol.pup2
        public const string TEMPERATURE_ERROR_LAST_H1 = "DUserParam[9]";	//From file: Controller103.tempcontrol.pup2
        public const string CONTROL_DIFFERENTIAL_H0 = "CUserParam[4]";	//From file: Controller103.tempcontrol.pup2
        public const string CONTROL_DIFFERENTIAL_H1 = "DUserParam[4]";	//From file: Controller103.tempcontrol.pup2
        public const string TEMPERATURE_ERROR_H0 = "CUserParam[2]";	//From file: Controller103.tempcontrol.pup2
        public const string TEMPERATURE_ERROR_H1 = "DUserParam[2]";	//From file: Controller103.tempcontrol.pup2
        public const string CONTROL_INTEGRAL_H0 = "CUserParam[3]";	//From file: Controller103.tempcontrol.pup2
        public const string TEMPERATURE_LAST_H1 = "DUserParam[13]";	//From file: Controller103.tempcontrol.pup2
        public const string OFFSET_REFERENCE_Z2 = "AUserParam[2]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string OFFSET_REFERENCE_Z3 = "BUserParam[2]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string CONTROL_INTEGRAL_H1 = "DUserParam[3]";	//From file: Controller103.tempcontrol.pup2
        public const string TEMPERATURE_LAST_H0 = "CUserParam[13]";	//From file: Controller103.tempcontrol.pup2
        public const string AXES_SYNCHRONIZE_Z = "AGenData[3]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string OPEN_LOOP_RATIO_H0 = "CUserParam[35]";	//From file: Controller103.tempcontrol.pup2
        public const string CONTROL_PID_OUT_H0 = "CUserParam[8]";	//From file: Controller103.tempcontrol.pup2
        public const string CONTROL_PID_OUT_H1 = "DUserParam[8]";	//From file: Controller103.tempcontrol.pup2
        public const string OPEN_LOOP_RATIO_H1 = "DUserParam[35]";	//From file: Controller103.tempcontrol.pup2
        public const string DEBUG_HOME_STAT_Z3 = "AGenData[774]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string DEBUG_HOME_STAT_Z2 = "AGenData[773]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string POSITION_LAST_Z1 = "AGenData[781]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string IS_SIMULATION_T0 = "AGenData[800]";	//From file: Controller103.main.pup2
        public const string IS_SIMULATION_T1 = "AGenData[801]";	//From file: Controller103.main.pup2
        public const string TEMPERATURE_H1 = "DUserParam[1]";	//From file: Controller103.tempcontrol.pup2
        public const string TEMPERATURE_H0 = "CUserParam[1]";	//From file: Controller103.tempcontrol.pup2
        public const string ECAM_TABLE1_Y1 = "AGenData[700]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string ECAM_TABLE1_Y2 = "AGenData[701]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string SQUARE_TEST_H1 = "DUserParam[34]";	//From file: Controller103.tempcontrol.pup2
        public const string SQUARE_TEST_H0 = "CUserParam[34]";	//From file: Controller103.tempcontrol.pup2
        public const string DEBUG_STAT_Z3 = "AGenData[772]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string DEBUG_STAT_Z2 = "AGenData[771]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string POSITION_Z1 = "AGenData[303]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string AXES_RESET_Z = "AGenData[2]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string AXES_VALID_Z = "AGenData[1]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string AXES_HOME_Z = "AGenData[4]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string AXES_ABORT_Z = "AGenData[5]";    //From file: Controller103.zaxes_synchronization.pup2
        public const string G_TX_BUFFER = "AGenData[300]";	//From file: Controller103.main.pup2
        public const string END_TIME_H0 = "CUserParam[12]";	//From file: Controller103.tempcontrol.pup2
        public const string END_TIME_H1 = "DUserParam[12]";	//From file: Controller103.tempcontrol.pup2
        public const string OFFSET_Z3 = "BUserParam[1]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string OFFSET_Z2 = "AUserParam[1]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string OFFSET = "AGenData[770]";	//From file: Controller103.zaxes_synchronization.pup2
        public const string K2_H1 = "AGenData[805]";	//From file: Controller103.main.pup2
        public const string K1_H1 = "AGenData[804]";	//From file: Controller103.main.pup2
        public const string KI_H0 = "CUserParam[6]";	//From file: Controller103.tempcontrol.pup2
        public const string K1_H0 = "AGenData[802]";	//From file: Controller103.main.pup2
        public const string K2_H0 = "AGenData[803]";	//From file: Controller103.main.pup2
        public const string KD_H1 = "DUserParam[7]";	//From file: Controller103.tempcontrol.pup2
        public const string KP_H1 = "DUserParam[5]";	//From file: Controller103.tempcontrol.pup2
        public const string KI_H1 = "DUserParam[6]";	//From file: Controller103.tempcontrol.pup2
        public const string KP_H0 = "CUserParam[5]";	//From file: Controller103.tempcontrol.pup2
        public const string KD_H0 = "CUserParam[7]";	//From file: Controller103.tempcontrol.pup2
        public const string LOCK = "AGenData[806]";	    //From file: Controller103.main.pup2

        #endregion Members
    }
}
