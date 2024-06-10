namespace CommonApp
{
    public class Registers
    {
        #region Properties

        public static Controller101Registers Controller101 { get; set; } = new Controller101Registers();

        #endregion Properties

        #region Nested
        // There are many unreferenced variables here, we can clean them out soon, but I want to keep them
        // in there for if we add more features to the ded project. 
        public class Controller101Registers
        {
            #region Properties
       

            public string ACTIVE_TOOL_HEAD { get; } = "AGenData[346]";  //From file: Controller0.Routines.pup2 (Written in T0/T1 code)
            public string ERR_MAP_SWAP_ACTIVE { get; } = "AGenData[348]";  //From file: Controller0.Routines.pup2 (Used in M420 Mcode)
            public string ENABLE_TOPO { get; } = "AGenData[349]";  //From file: Controller0.Routines.pup2
            public string ERRMAP_TOOLHEAD { get; } = "AGenData[350]";   //From file: Controller0.Routines.pup2 (Used in M420 Mcode)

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
            public string MAP0_ZEROS_START_INDEX { get; } = "AGenData[377]";  //From file: Controller0.Routines.pup2
            




            // GenData
            public string PRINT_PAUSED { get; }                           = "AGenData[600]";	//From file: controller101.main.pup2
            public string VIDEO_RECORDING_ON { get; }                     = "AGenData[601]";	//Used to turn on/off video recording in video app
            public string GOOD_STATE_FLAG { get; }                        = "AGenData[650]";	//From file: controller101.main.pup2
            public string MAJOR { get; }                                  = "AGenData[850]";	//From file: controller101.main.pup2
            public string MINOR { get; }                                  = "AGenData[851]";	//From file: controller101.main.pup2
            public string PATCH { get; }                                  = "AGenData[852]";	//From file: controller101.main.pup2
            public string START_TOUCH_ROUTINE_T0 { get; }                 = "AGenData[500]";	//From file: controller101.routines.pup2
            public string TOUCH_DONE_T0 { get; }                          = "AGenData[501]";	//From file: controller101.routines.pup2
            public string SAMPLE_T0 { get; }                              = "AGenData[503]";	//From file: controller101.routines.pup2
            public string Z_SEARCH_SPEED { get; }                         = "AGenData[504]";	//From file: controller101.routines.pup2
            public string LOW_SPEED { get; }                              = "AGenData[505]";	//From file: controller101.routines.pup2
            public string VALID_SAMPLE { get; }                           = "AGenData[507]";	//From file: controller101.routines.pup2
            public string Z_RETRACT_SPEED { get; }                        = "AGenData[506]";	//From file: controller101.routines.pup2
            public string START_TOUCH_ROUTINE_T1 { get; }                 = "AGenData[510]";	//From file: controller101.routines.pup2
            public string START_TOUCH_ROUTINE_CAL { get; }                = "AGenData[520]";	//From file: controller101.routines.pup2
            public string TOUCH_DONE_CAL { get; }                         = "AGenData[521]";	//From file: controller101.routines.pup2
            public string SAMPLE_CAL { get; }                             = "AGenData[523]";	//From file: controller101.routines.pup2
            public string MIN_Z_CAL { get; }                              = "AGenData[524]";	//From file: controller101.routines.pup2
            public string PROBE_SOURCE_CAL { get; }                       = "AGenData[525]";	//From file: controller101.routines.pup2
            public string TRIGGER_CAL { get; }                            = "AGenData[526]";	//From file: controller101.routines.pup2
            public string EXTRUDE_TO_TOUCH{ get; }                        = "AGenData[532]";	//From file: controller101.CNC_Extruder.pup2
            public string MAX_Z_MOVEMENT_TO_TOUCH { get; }                = "AGenData[533]";	//From file: controller101.CNC_Extruder.pup2
            public string POS_LATCH { get; }                              = "AGenData[534]";	//From file: controller101.CNC_Extruder.pup2
            public string ORIGINAL_MODE { get; }                          = "AGenData[535]";	//From file: controller101.CNC_Extruder.pup2
            public string TOUCH_SPEED { get; }                            = "AGenData[536]";	//From file: controller101.CNC_Extruder.pup2
            public string MOVE_XY_TO_TOUCH{ get; }                        = "AGenData[537]";	//From file: controller101.CNC_Extruder.pup2
            public string MAX_XY_MOVEMENT_TO_TOUCH { get; }               = "AGenData[538]";	//From file: controller101.CNC_Extruder.pup2
            public string LAST_HEAD_ERR_MAP { get; }                      = "AGenData[951]";	//From file: controller101.routines.pup2
            public string TARGET_Z_OFFSET { get; }                        = "AGenData[952]";	//From file: controller101.routines.pup2
            public string CTE_OFFSET { get; }                             = "AGenData[953]";	//From file: controller101.routines.pup2
            public string CTE_NUM { get; }                                = "AGenData[954]";	//From file: controller101.routines.pup2
            public string CTE_DENOM { get; }                              = "AGenData[955]";	//From file: controller101.routines.pup2
            public string CURRENT_OFFSET { get; }                         = "AGenData[956]";	//From file: controller101.routines.pup2
            public string HOZZLE_TEMP { get; }                            = "AGenData[957]";	//From file: controller101.routines.pup2
            public string SYNC_AXES_SPEED { get; }                        = "AGenData[958]";	//From file: controller101.zaxes_synchronization.pup2
            public string AXES_VALID_Z { get; }                           = "AGenData[1]";	    //From file: controller101.zaxes_synchronization.pup2
            public string AXES_RESET_Z { get; }                           = "AGenData[2]";	    //From file: controller101.zaxes_synchronization.pup2
            public string AXES_SYNCHRONIZE_Z { get; }                     = "AGenData[3]";	    //From file: controller101.zaxes_synchronization.pup2
            public string AXES_HOME_Z { get; }                            = "AGenData[4]";	    //From file: controller101.zaxes_synchronization.pup2
            public string AXES_ABORT_Z { get; }                           = "AGenData[5]";	    //From file: controller101.zaxes_synchronization.pup2
            public string POSITION_Z1 { get; }                            = "AGenData[303]";	//From file: controller101.zaxes_synchronization.pup2
            public string PREV_Z1_FAULT { get; }                          = "AGenData[401]";	//From file: controller101.zaxes_synchronization.pup2
            public string E_C_A_M_TABLE1_Y1 { get; }                      = "AGenData[700]";	//From file: controller101.zaxes_synchronization.pup2
            public string E_C_A_M_TABLE1_Y2 { get; }                      = "AGenData[701]";	//From file: controller101.zaxes_synchronization.pup2
            public string OFFSET { get; }                                 = "AGenData[770]";	//From file: controller101.zaxes_synchronization.pup2
            public string DEBUG_STAT_Z2 { get; }                          = "AGenData[771]";	//From file: controller101.zaxes_synchronization.pup2
            public string DEBUG_STAT_Z3 { get; }                          = "AGenData[772]";	//From file: controller101.zaxes_synchronization.pup2
            public string DEBUG_HOME_STAT_Z2 { get; }                     = "AGenData[773]";	//From file: controller101.zaxes_synchronization.pup2
            public string DEBUG_HOME_STAT_Z3 { get; }                     = "AGenData[774]";	//From file: controller101.zaxes_synchronization.pup2
            public string POSITION_LAST_Z1 { get; }                       = "AGenData[781]";    //From file: controller101.zaxes_synchronization.pup2


            // UserParam D - Z2
            public string OFFSET_Z2 { get; }                              = "FUserParam[1]";	//From file: controller101.zaxes_synchronization.pup2
            public string OFFSET_REFERENCE_Z2 { get; }                    = "FUserParam[2]";    //From file: controller101.zaxes_synchronization.pup2

            // UserParam E - Z3
            public string OFFSET_Z3 { get; }                              = "EUserParam[1]";	//From file: controller101.zaxes_synchronization.pup2
            public string OFFSET_REFERENCE_Z3 { get; }                    = "EUserParam[2]";    //From file: controller101.zaxes_synchronization.pup2


            // UserParam F - Extruder
            public string EXTRUDER_TARGET_E0 { get; }                     = "DUserParam[1]";	//From file: controller101.cnc_extruder.pup2
            public string EXTRUDER_SPEED_E0 { get; }                      = "DUserParam[2]";	//From file: controller101.cnc_extruder.pup2
            public string EXTRUDER_SYNCHRONIZATION_ENABLED_E0 { get; }    = "DUserParam[3]";	//From file: controller101.cnc_extruder.pup2
            public string EXTRUDER_MOTION_MODE_E0 { get; }                = "DUserParam[4]";	//From file: controller101.cnc_extruder.pup2
            public string EXTRUDER_RATIO_E0 { get; }                      = "DUserParam[5]";	//From file: controller101.cnc_extruder.pup2
            public string EXTRUDER_K_VALUE_E0 { get; }                    = "DUserParam[6]";	//From file: controller101.cnc_extruder.pup2
            public string PREVIOUS_C_N_C_VELOCITY_E0 { get; }             = "DUserParam[7]";	//From file: controller101.cnc_extruder.pup2
            public string PREVIOUS_KI_VALUE_E0 { get; }                   = "DUserParam[8]";	//From file: controller101.cnc_extruder.pup2
            public string JAM_DETECTION_COUNTER_E0 { get; }               = "DUserParam[9]";	//From file: controller101.cnc_extruder.pup2
            public string B_M_ENABLE_E0 { get; }                          = "DUserParam[10]";	//From file: controller101.cnc_extruder.pup2
            public string PREV_SATURATION_E0 { get; }                     = "DUserParam[11]";	//From file: controller101.cnc_extruder.pup2
            public string CHECK_WIRE_CONTACT { get; }                     = "DUserParam[12]";	//Used by Mcode M408 to enable/disable wire contact checking
            public string EXTRUDER_K_VALUE_DEBUG { get; }                 = "DUserParam[50]";   //From file: controller101.cnc_extruder.pup2


            // UserParam G - Laser
            public string LASER_ENABLE { get; }                           = "GUserParam[1]";	//From file: controller101.lasercontrol.pup2
            public string LASER_PULSE { get; }                            = "GUserParam[2]";	//From file: controller101.lasercontrol.pup2
            public string LASER_SCALE { get; }                            = "GUserParam[3]";	//From file: controller101.lasercontrol.pup2
            public string LASER_MODE { get; }                             = "GUserParam[4]";	//From file: controller101.lasercontrol.pup2
            public string LASER_AIM { get; }                              = "GUserParam[5]";	//From file: controller101.lasercontrol.pup2
            public string LASER_ARGON { get; }                            = "GUserParam[6]";	//From file: controller101.lasercontrol.pup2
            public string LASER_OFFSET { get; }                           = "GUserParam[7]";	//From file: controller101.lasercontrol.pup2
            public string LASER_OVERRIDE { get; }                         = "GUserParam[8]";	//From file: controller101.lasercontrol.pup2
            public string LASER_POWER { get; }                            = "GUserParam[20]";   //From file: controller101.lasercontrol.pup2

            public string MELT_POOL_LASER_FACTOR { get; }                 = "GUserParam[22]";   //From file: Essentium.c

            // Blob parameters written only so they can be logged
            public string MELT_POOL_AREA { get; }                         = "GUserParam[23]";
            public string MELT_POOL_FORMFACTOR { get; }                   = "GUserParam[24]";
            public string MELT_POOL_ECCENTRICITY { get; }                 = "GUserParam[25]";
            public string MELT_POOL_DIAMETER0 { get; }                    = "GUserParam[26]";
            public string MELT_POOL_DIAMETER90 { get; }                   = "GUserParam[27]";
            public string MELT_POOL_CENTROID_X { get; }                   = "GUserParam[28]";
            public string MELT_POOL_CENTROID_Y { get; }                   = "GUserParam[29]";

            // TODO: Remove this unused variables after refactoring HSE_Base Create MCodes
            public string PART_FAN_T0_ENABLE { get; } = "HUserParam[100]";
            public string PART_FAN_T0_DUTY { get; } = "HUserParam[100]";

            #endregion Properties
        }

        #endregion Nested
    }
}
