namespace Essentium3D.Hse.Models
{
    public class RegistersCommon101 : RegistersHseCommon
    {
        #region Properties

        public sealed override string TEMPERATURE_REFERENCE_H1 { get; } = "AGenData[211]"; //From file: controller101.cnc_heater.pup2
        public sealed override string TEMPERATURE_REFERENCE_H0 { get; } = "AGenData[201]"; //From file: controller101.cnc_heater.pup2
        public sealed override string TEMPERATURE_H0 { get; } = "EUserParam[1]";           //From file: controller101.cnc_heater.pup2
        public sealed override string TEMPERATURE_H1 { get; } = "FUserParam[1]";           //From file: controller101.cnc_heater.pup2
        public string PRINT_PAUSED { get; } = "AGenData[600]";                             //HAL Layer Register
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
        public string EXTRUDER_SPEED_E0 { get; } = "DUserParam[2]";                        //From file: controller101.cnc_extruder.pup2
        public string EXTRUDER_RATIO_E0 { get; } = "DUserParam[5]";                        //From file: controller101.cnc_extruder.pup2

        public string JAM_DETECTION_COUNTER_E0 = "DUserParam[9]";
        public string PROBE_SOURCE_CAL { get; } = "AGenData[525]";                         //From file: controller101.routines.pup2
        public string PART_FAN_T0_DUTY { get; } = "DUserParam[21]";                        //From file: controller101.fancontrol.pup2
        public string PART_FAN_T1_DUTY { get; } = "GUserParam[21]";                        //From file: controller101.fancontrol.pup2
        public string SAMPLE_T0 { get; } = "AGenData[503]";                                //From file: controller101.routines.pup2
        public string FAST_SPEED { get; } = "AGenData[504]";                               //From file: controller101.routines.pup2
        public string SAMPLE_T1 { get; } = "AGenData[513]";                                //From file: controller101.routines.pup2
        public string LOW_SPEED { get; } = "AGenData[505]";                                //From file: controller101.routines.pup2
        public string MIN_Z_CAL { get; } = "AGenData[524]";                                //From file: controller101.routines.pup2
        public string TOUCH_DONE_CAL { get; } = "AGenData[521]";                           //From file: controller101.routines.pup2
        public string TOUCH_DONE_T1 { get; } = "AGenData[511]";                            //From file: controller101.routines.pup2
        public string TOUCH_DONE_T0 { get; } = "AGenData[501]";                            //From file: controller101.routines.pup2
        public string SAMPLE_CAL { get; } = "AGenData[523]";                               //From file: controller101.routines.pup2


        // ---------------------------------- Bed Mapping Registers -------------------------------------//
        public string MAP0_ENCODER_1 { get; } = "AGenData[351]";                           //From file: Controller0.Routines.pup2
        public string MAP0_ENCODER_2 { get; } = "AGenData[352]";                           //From file: Controller0.Routines.pup2
        public string MAP0_ENCODER_3 { get; } = "AGenData[353]";                           //From file: Controller0.Routines.pup2
        public string MAP0_START_POS_1 { get; } = "AGenData[354]";                         //From file: Controller0.Routines.pup2
        public string MAP0_START_POS_2 { get; } = "AGenData[355]";                         //From file: Controller0.Routines.pup2
        public string MAP0_START_POS_3 { get; } = "AGenData[356]";                         //From file: Controller0.Routines.pup2
        public string MAP0_NUM_ROWS_1 { get; } = "AGenData[357]";                          //From file: Controller0.Routines.pup2
        public string MAP0_NUM_CLMNS_2 { get; } = "AGenData[358]";                         //From file: Controller0.Routines.pup2
        public string MAP0_NUM_LAYERS_3 { get; } = "AGenData[359]";                        //From file: Controller0.Routines.pup2
        public string MAP0_INCREMENT_1 { get; } = "AGenData[360]";                         //From file: Controller0.Routines.pup2
        public string MAP0_INCREMENT_2 { get; } = "AGenData[361]";                         //From file: Controller0.Routines.pup2
        public string MAP0_INCREMENT_3 { get; } = "AGenData[362]";                         //From file: Controller0.Routines.pup2 
        public string MAP0_START_INDEX { get; } = "AGenData[363]";                         //From file: Controller0.Routines.pup2
        public string MAP1_ENCODER_1 { get; } = "AGenData[364]";                           //From file: Controller0.Routines.pup2
        public string MAP1_ENCODER_2 { get; } = "AGenData[365]";                           //From file: Controller0.Routines.pup2
        public string MAP1_ENCODER_3 { get; } = "AGenData[366]";                           //From file: Controller0.Routines.pup2
        public string MAP1_START_POS_1 { get; } = "AGenData[367]";                         //From file: Controller0.Routines.pup2
        public string MAP1_START_POS_2 { get; } = "AGenData[368]";                         //From file: Controller0.Routines.pup2
        public string MAP1_START_POS_3 { get; } = "AGenData[369]";                         //From file: Controller0.Routines.pup2
        public string MAP1_NUM_ROWS_1 { get; } = "AGenData[370]";                          //From file: Controller0.Routines.pup2
        public string MAP1_NUM_CLMNS_2 { get; } = "AGenData[371]";                         //From file: Controller0.Routines.pup2
        public string MAP1_NUM_LAYERS_3 { get; } = "AGenData[372]";                        //From file: Controller0.Routines.pup2
        public string MAP1_INCREMENT_1 { get; } = "AGenData[373]";                         //From file: Controller0.Routines.pup2
        public string MAP1_INCREMENT_2 { get; } = "AGenData[374]";                         //From file: Controller0.Routines.pup2
        public string MAP1_INCREMENT_3 { get; } = "AGenData[375]";                         //From file: Controller0.Routines.pup2
        public string MAP1_START_INDEX { get; } = "AGenData[376]";                         //From file: Controller0.Routines.pup2
        public string MAP0_ZEROS_START_INDEX { get; } = "AGenData[377]";                   //From file: Controller0.Routines.pup2
        public string MAP1_ZEROS_START_INDEX { get; } = "AGenData[378]";                   //From file: Controller0.Routines.pup2
        public string HOZZLE_CTE_NUM_T0 { get; } = "AGenData[379]";                        //From file: Controller0.Routines.pup2
        public string HOZZLE_CTE_DEN_T0 { get; } = "AGenData[380]";                        //From file: Controller0.Routines.pup2
        public string HOZZLE_CTE_NUM_T1 { get; } = "AGenData[381]";                        //From file: Controller0.Routines.pup2
        public string HOZZLE_CTE_DEN_T1 { get; } = "AGenData[382]";                        //From file: Controller0.Routines.pup2
        public string HOZZLE_REF_TEMP_T0 { get; } = "AGenData[383]";                       //From file: Controller0.Routines.pup2
        public string HOZZLE_REF_TEMP_T1 { get; } = "AGenData[384]";                       //From file: Controller0.Routines.pup2
        public string ACTIVE_TOOL_HEAD { get; } = "AGenData[346]";                         //From file: Controller0.Routines.pup2 (Written in T0/T1 code)


        public string EXTRUDER_SYNCHRONIZATION_ENABLED_E0 { get; } = "DUserParam[3]";      //From file: controller101.cnc_extruder.pup2
        public string TEMPERATURE_REFERENCE_LAST_H0 { get; } = "AGenData[205]";            //From file: controller101.cnc_heater.pup2
        public string TEMPERATURE_REFERENCE_LAST_H1 { get; } = "AGenData[215]";            //From file: controller101.cnc_heater.pup2
        public string TEMPERATURE_MAX_LIMIT_H1 { get; } = "AGenData[217]";                 //From file: controller101.cnc_heater.pup2
        public string EXTRUDER_MOTION_MODE_E0 { get; } = "DUserParam[4]";                  //From file: controller101.cnc_extruder.pup2
        public string START_TOUCH_ROUTINE_T0 { get; } = "AGenData[500]";                   //From file: controller101.routines.pup2
        public string START_TOUCH_ROUTINE_T1 { get; } = "AGenData[510]";                   //From file: controller101.routines.pup2
        public string START_TOUCH_ROUTINE_CAL { get; } = "AGenData[520]";                  //From file: controller101.routines.pup2
        public string ABOVE_TEMPERATURE_H1 { get; } = "AGenData[213]";                     //From file: controller101.cnc_heater.pup2
        public string TEMPERATURE_MIN_LIMIT_H0 { get; } = "AGenData[208]";                 //From file: controller101.cnc_heater.pup2
        public string TEMPERATURE_MIN_LIMIT_H1 { get; } = "AGenData[218]";                 //From file: controller101.cnc_heater.pup2
        public string TEMPERATURE_MAX_LIMIT_H0 { get; } = "AGenData[207]";                 //From file: controller101.cnc_heater.pup2
        public string TEMPERATURE_SET_FLAG_H0 { get; } = "AGenData[225]";                  //From file: Controller101.CNC_HEATER.pup2
        public string TEMPERATURE_SET_FLAG_H1 { get; } = "AGenData[226]";                  //From file: Controller101.CNC_HEATER.pup2
        public string PREVIOUS_CNC_VELOCITY_E0 { get; } = "DUserParam[7]";                 //From file: controller101.cnc_extruder.pup2
        public string ABOVE_TEMPERATURE_H0 { get; } = "AGenData[203]";                     //From file: controller101.cnc_heater.pup2
        public string EXTRUDER_KVALUE_E0 { get; } = "DUserParam[6]";                       //From file: controller101.cnc_extruder.pup2
        public string EXTRUDER_KVALUE_E1 { get; } = "DUserParam[8]";                       //From file: controller101.cnc_extruder.pup2
        public string EXTRUDER_TARGET_E0 { get; } = "DUserParam[1]";                       //From file: controller101.cnc_extruder.pup2
        public string PART_FAN_T0_ENABLE { get; } = "DUserParam[20]";                      //From file: controller101.fancontrol.pup2
        public string PART_FAN_T1_ENABLE { get; } = "GUserParam[20]";                      //From file: controller101.fancontrol.pup2
        public string ERR_MAP_SWAP_ACTIVE { get; } = "AGenData[348]";                      //From file: Controller0.Routines.pup2 (Used in M420 Mcode)
        public string ENABLE_TOPO { get; } = "AGenData[349]";                              //From file: Controller0.Routines.pup2
        public string ERRMAP_TOOLHEAD { get; } = "AGenData[350]";	                       //From file: Controller0.Routines.pup2 (Used in M420 Mcode)

        // ---------------------------------- Hard Stop Calibration Registers -------------------------------------//
        public string START_MAX_LIMIT_ROUTINE_X { get; } = "AGenData[550]";                //From file: controller101.routines.pup2
        public string START_MAX_LIMIT_ROUTINE_Y { get; } = "AGenData[551]";                //From file: controller101.routines.pup2
        public string START_MAX_LIMIT_ROUTINE_Z { get; } = "AGenData[552]";                //From file: controller101.routines.pup2
        public string MAX_LIMIT_DONE_X { get; } = "AGenData[553]";                         //From file: controller101.routines.pup2
        public string MAX_LIMIT_DONE_Y { get; } = "AGenData[554]";                         //From file: controller101.routines.pup2
        public string MAX_LIMIT_DONE_Z { get; } = "AGenData[555]";                         //From file: controller101.routines.pup2
        public string SAMPLE_MAX_LIMIT_X { get; } = "AGenData[556]";                       //From file: controller101.routines.pup2
        public string SAMPLE_MAX_LIMIT_Y { get; } = "AGenData[557]";                       //From file: controller101.routines.pup2
        public string SAMPLE_MAX_LIMIT_Z { get; } = "AGenData[558]";                       //From file: controller101.routines.pup2

        public string USER_Z_OFFSET { get; } = "AGenData[345]";  //From file: controller101.routines.puh2

        #endregion Properties
    }
}
