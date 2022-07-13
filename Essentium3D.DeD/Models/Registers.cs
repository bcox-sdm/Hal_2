using Essentium3D.Hse.Models;

namespace Essentium3D.DeD.Models
{
    public class Registers
    {
        #region Properties

        public Controller101Registers Controller101 { get; set; } = new Controller101Registers();

        #endregion Properties

        #region Nested

        public class Controller101Registers : RegistersCommon101
        {
            #region Properties
            public string OFFSET_Z2 { get; } = "DUserParam[1]";
            public string OFFSET_Z3 { get; } = "EUserParam[1]";
            public string OFFSET_REFERENCE_Z2 { get; } = "DUserParam[2]";
            public string OFFSET_REFERENCE_Z3 { get; } = "EUserParam[2]"; 
            public string AXES_VALID_Z { get; } = "AGenData[1]";    //From file: Controller103.zaxes_synchronization.pup2
            public string AXES_RESET_Z { get; } = "AGenData[2]";    //From file: Controller103.zaxes_synchronization.pup2
            public string AXES_SYNCHRONIZE_Z { get; } = "AGenData[3]";  //From file: Controller103.zaxes_synchronization.pup2
            public string AXES_HOME_Z { get; } = "AGenData[4]"; //From file: Controller103.zaxes_synchronization.pup2
            public string AXES_ABORT_Z { get; } = "AGenData[5]";    //From file: Controller103.zaxes_synchronization.pup2

            public string FEED_FORWARD_COMPENSATION_H1 { get; } = "FUserParam[14]";  //From file: controller101.cnc_heater.pup2
            public string FEED_FORWARD_COMPENSATION_H0 { get; } = "EUserParam[14]";  //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_ERROR_LAST_H0 { get; } = "EUserParam[9]";  //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_ERROR_LAST_H1 { get; } = "FUserParam[9]";  //From file: controller101.cnc_heater.pup2
            public string CONTROL_DIFFERENTIAL_H0 { get; } = "EUserParam[4]";    //From file: controller101.cnc_heater.pup2
            public string CONTROL__DIFFERENTIAL_H1 { get; } = "FUserParam[4]";   //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_HB_FAN_H0 { get; } = "AGenData[209]";  //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_HB_FAN_H1 { get; } = "AGenData[219]";  //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_ERROR_H0 { get; } = "EUserParam[2]";   //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_ERROR_H1 { get; } = "FUserParam[2]";   //From file: controller101.cnc_heater.pup2
            public string EXTRUDER_KVALUE_E0_1 { get; } = "DUserParam[8]";   //From file: controller101.cnc_extruder.pup2
            public string CONTROL_INTEGRAL_H1 { get; } = "FUserParam[3]";    //From file: controller101.cnc_heater.pup2
            public string CONTROL_INTEGRAL_H0 { get; } = "EUserParam[3]";    //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_LAST_H1 { get; } = "FUserParam[13]";   //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_LAST_H0 { get; } = "EUserParam[13]";   //From file: controller101.cnc_heater.pup2
            public string CONTROL_PID_OUT_H1 { get; } = "FUserParam[8]";     //From file: controller101.cnc_heater.pup2
            public string OPEN_LOOP_RATIO_H0 { get; } = "EUserParam[35]";    //From file: controller101.cnc_heater.pup2
            public string OPEN_LOOP_RATIO_H1 { get; } = "FUserParam[35]";    //From file: controller101.cnc_heater.pup2
            public string CONTROL_PID_OUT_H0 { get; } = "EUserParam[8]";     //From file: controller101.cnc_heater.pup2
            public string TOOL_HEAD_TRIGGER { get; } = "AGenData[530]";  //From file: controller101.main.pup2
            public string HEAD_STATE { get; } = "AGenData[531]";     //From file: controller101.main.pup2
            public string SQUARE_TEST_H0 { get; } = "EUserParam[34]";    //From file: controller101.cnc_heater.pup2
            public string SQUARE_TEST_H1 { get; } = "FUserParam[34]";    //From file: controller101.cnc_heater.pup2
            public string TEMP_SENSOR_H0 { get; } = "AGenData[950]";     //From file: controller101.cnc_heater.pup2
            public string G_TX_BUFFER { get; } = "AGenData[300]";    //(GLOBAL) From file: controller101.main.pup2
            public string END_TIME_H1 { get; } = "FUserParam[12]";   //From file: controller101.cnc_heater.pup2
            public string END_TIME_H0 { get; } = "EUserParam[12]";   //From file: controller101.cnc_heater.pup2
            public string SENSOR_H0 { get; } = "EUserParam[10]";     //From file: controller101.cnc_heater.pup2
            public string SENSOR_H1 { get; } = "FUserParam[10]";     //From file: controller101.cnc_heater.pup2
            public string KI_H0 { get; } = "EUserParam[6]";  //From file: controller101.cnc_heater.pup2
            public string KD_H1 { get; } = "FUserParam[7]";  //From file: controller101.cnc_heater.pup2
            public string KI_H1 { get; } = "FUserParam[6]";  //From file: controller101.cnc_heater.pup2
            public string KP_H1 { get; } = "FUserParam[5]";  //From file: controller101.cnc_heater.pup2
            public string KD_H0 { get; } = "EUserParam[7]";  //From file: controller101.cnc_heater.pup2
            public string KP_H0 { get; } = "EUserParam[5]";  //From file: controller101.cnc_heater.pup2
            public string PART_FAN_T0_M107_REQUEST { get; } = "DUserParam[22]";
            public string PART_FAN_T1_M107_REQUEST { get; } = "GUserParam[22]";
            public string MCODE_REQUEST_BV_HEATER3 { get; } = "AGenData[614]";
            public string MCODE_SETPOINT_BV_HEATER3 { get; } = "AGenData[615]";
            public string BLOCKING_MCODE_REQUEST_BV_HEATER3 { get; } = "AGenData[622]";
            public string BLOCKING_MCODE_SETPOINT_BV_HEATER3 { get; } = "AGenData[623]";
            // ---------------------- Swap Axis Registers -------------------------//
            public string T0_StartPrintMode { get; } = "GUserParam[1]";
            public string T0_StartTouchMode { get; } = "GUserParam[2]";
            public string T0_StartHome { get; } = "GUserParam[3]";
            public string T0_PrintPosition { get; } = "GUserParam[4]";
            public string T0_TouchDistance { get; } = "GUserParam[5]";
            public string T1_StartPrintMode { get; } = "GUserParam[11]";
            public string T1_StartTouchMode { get; } = "GUserParam[12]";
            public string T1_StartHome { get; } = "GUserParam[13]";
            public string T1_PrintPosition { get; } = "GUserParam[14]";
            public string T1_TouchDistance { get; } = "GUserParam[15]";
            public string FastHome { get; } = "GUserParam[31]";
            public string SlowHome { get; } = "GUserParam[32]";
            public string SwapSpeed { get; } = "GUserParam[33]";
            public string T0ToReference { get; } = "GUserParam[34]";
            public string T0_JamRecover { get; } = "GUserParam[41]";
            public string T1_JamRecover { get; } = "GUserParam[44]";
            public string Dither { get; } = "GUserParam[6]";
            public string T1ToReference { get; } = "GUserParam[36]";
            public string JamRecoverSpeed { get; } = "GUserParam[42]";
            public string T0_JamRecoverDistance { get; } = "GUserParam[43]";
            public string T1_JamRecoverDistance { get; } = "GUserParam[45]";
            public string DitherRate_Reg { get; } = "GUserParam[46]";
            public string DitherAmplitude_Reg { get; } = "GUserParam[47]";
            public string DitherWait_Reg { get; } = "GUserParam[48]";
            public string SwapMaxTries_Reg { get; } = "GUserParam[49]";


            /*
            // From RegistersCommon101
            public sealed override string TEMPERATURE_REFERENCE_H1 { get; } = "AGenData[211]";  //From file: controller101.cnc_heater.pup2
            public sealed override string TEMPERATURE_REFERENCE_H0 { get; } = "AGenData[201]";  //From file: controller101.cnc_heater.pup2
            public sealed override string TEMPERATURE_H0 { get; } = "EUserParam[1]";    //From file: controller101.cnc_heater.pup2
            public sealed override string TEMPERATURE_H1 { get; } = "FUserParam[1]";    //From file: controller101.cnc_heater.pup2
            public string PRINT_PAUSED { get; } = "AGenData[600]";  //HAL Layer Register
            public string MCODE_REQUEST_BED { get; } = "AGenData[605]";
            public string MCODE_SETPOINT_BED { get; } = "AGenData[606]";
            public string MCODE_REQUEST_BV_HEATER1 { get; } = "AGenData[607]";
            public string MCODE_SETPOINT_BV_HEATER1 { get; } = "AGenData[608]";
            public string MCODE_REQUEST_BV_HEATER2 { get; } = "AGenData[609]";
            public string MCODE_SETPOINT_BV_HEATER2 { get; } = "AGenData[610]";
            public string BLOCKING_MCODE_REQUEST_BED { get; } = "AGenData[616]";
            public string BLOCKING_MCODE_SETPOINT_BED { get; } = "AGenData[617]";
            public string BLOCKING_MCODE_REQUEST_BV_HEATER1 { get; } = "AGenData[618]";
            public string BLOCKING_MCODE_SETPOINT_BV_HEATER1 { get; } = "AGenData[619]";
            public string BLOCKING_MCODE_REQUEST_BV_HEATER2 { get; } = "AGenData[620]";
            public string BLOCKING_MCODE_SETPOINT_BV_HEATER2 { get; } = "AGenData[621]";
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


            // ---------------------------------- Bed Mapping Registers -------------------------------------//
            public string MAP0_ENCODER_1 { get; } = "AGenData[351]";    //From file: Controller0.Routines.pup2
            public string MAP0_ENCODER_2 { get; } = "AGenData[352]";    //From file: Controller0.Routines.pup2
            public string MAP0_ENCODER_3 { get; } = "AGenData[353]";  //From file: Controller0.Routines.pup2
            public string MAP0_START_POS_1 { get; } = "AGenData[354]";  //From file: Controller0.Routines.pup2
            public string MAP0_START_POS_2 { get; } = "AGenData[355]";  //From file: Controller0.Routines.pup2
            public string MAP0_START_POS_3 { get; } = "AGenData[356]";  //From file: Controller0.Routines.pup2
            public string MAP0_NUM_ROWS_1 { get; } = "AGenData[357]";   //From file: Controller0.Routines.pup2
            public string MAP0_NUM_CLMNS_2 { get; } = "AGenData[358]";  //From file: Controller0.Routines.pup2
            public string MAP0_NUM_LAYERS_3 { get; } = "AGenData[359]";  //From file: Controller0.Routines.pup2
            public string MAP0_INCREMENT_1 { get; } = "AGenData[360]";  //From file: Controller0.Routines.pup2
            public string MAP0_INCREMENT_2 { get; } = "AGenData[361]";  //From file: Controller0.Routines.pup2
            public string MAP0_INCREMENT_3 { get; } = "AGenData[362]";  //From file: Controller0.Routines.pup2 
            public string MAP0_START_INDEX { get; } = "AGenData[363]";  //From file: Controller0.Routines.pup2
            public string MAP1_ENCODER_1 { get; } = "AGenData[364]";    //From file: Controller0.Routines.pup2
            public string MAP1_ENCODER_2 { get; } = "AGenData[365]";    //From file: Controller0.Routines.pup2
            public string MAP1_ENCODER_3 { get; } = "AGenData[366]";  //From file: Controller0.Routines.pup2
            public string MAP1_START_POS_1 { get; } = "AGenData[367]";  //From file: Controller0.Routines.pup2
            public string MAP1_START_POS_2 { get; } = "AGenData[368]";  //From file: Controller0.Routines.pup2
            public string MAP1_START_POS_3 { get; } = "AGenData[369]";  //From file: Controller0.Routines.pup2
            public string MAP1_NUM_ROWS_1 { get; } = "AGenData[370]";   //From file: Controller0.Routines.pup2
            public string MAP1_NUM_CLMNS_2 { get; } = "AGenData[371]";  //From file: Controller0.Routines.pup2
            public string MAP1_NUM_LAYERS_3 { get; } = "AGenData[372]";  //From file: Controller0.Routines.pup2
            public string MAP1_INCREMENT_1 { get; } = "AGenData[373]";  //From file: Controller0.Routines.pup2
            public string MAP1_INCREMENT_2 { get; } = "AGenData[374]";  //From file: Controller0.Routines.pup2
            public string MAP1_INCREMENT_3 { get; } = "AGenData[375]";  //From file: Controller0.Routines.pup2
            public string MAP1_START_INDEX { get; } = "AGenData[376]";  //From file: Controller0.Routines.pup2
            public string MAP0_ZEROS_START_INDEX { get; } = "AGenData[377]";  //From file: Controller0.Routines.pup2
            public string MAP1_ZEROS_START_INDEX { get; } = "AGenData[378]";  //From file: Controller0.Routines.pup2
            public string HOZZLE_CTE_NUM_T0 { get; } = "AGenData[379]";  //From file: Controller0.Routines.pup2
            public string HOZZLE_CTE_DEN_T0 { get; } = "AGenData[380]";  //From file: Controller0.Routines.pup2
            public string HOZZLE_CTE_NUM_T1 { get; } = "AGenData[381]";  //From file: Controller0.Routines.pup2
            public string HOZZLE_CTE_DEN_T1 { get; } = "AGenData[382]";  //From file: Controller0.Routines.pup2
            public string HOZZLE_REF_TEMP_T0 { get; } = "AGenData[383]";  //From file: Controller0.Routines.pup2
            public string HOZZLE_REF_TEMP_T1 { get; } = "AGenData[384]";  //From file: Controller0.Routines.pup2
            public string ACTIVE_TOOL_HEAD { get; } = "AGenData[346]";  //From file: Controller0.Routines.pup2 (Written in T0/T1 code)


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
            public string ERR_MAP_SWAP_ACTIVE { get; } = "AGenData[348]";  //From file: Controller0.Routines.pup2 (Used in M420 Mcode)
            public string ENABLE_TOPO { get; } = "AGenData[349]";  //From file: Controller0.Routines.pup2
            public string ERRMAP_TOOLHEAD { get; } = "AGenData[350]";   //From file: Controller0.Routines.pup2 (Used in M420 Mcode)



            // from RegistersCommon
            public abstract string TEMPERATURE_REFERENCE_H1 { get; }
            public abstract string TEMPERATURE_REFERENCE_H0 { get; }
            public abstract string TEMPERATURE_H0 { get; }
            public abstract string TEMPERATURE_H1 { get; }
            public string LOCK { get; } = "AGenData[806]";     //From file: Controller103.main.pup2
            public string K2_H0 { get; } = "AGenData[803]";  //From file: Controller103.main.pup2
            public string IS_SIMULATION_T1 { get; } = "AGenData[801]";  //(GLOBAL) From file: controller101.main.pup2
            public string IS_SIMULATION_T0 { get; } = "AGenData[800]";  //From file: Controller103.main.pup2
            public string K1_H1 { get; } = "AGenData[804]";     //(GLOBAL) From file: controller101.main.pup2
            public string K2_H1 { get; } = "AGenData[805]"; //From file: Controller103.main.pup2
            public string K1_H0 { get; } = "AGenData[802]";     //(GLOBAL) From file: controller101.main.pup2
            */
            #endregion Properties
        }

        #endregion Nested
    }
}
