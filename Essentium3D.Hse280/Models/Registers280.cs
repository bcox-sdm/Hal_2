using Essentium3D.Hse.Models;

namespace Essentium3D.Hse280.Models
{
    public class Registers280
    {
        #region Properties

        public Controller101Registers Controller101 { get; set; } = new Controller101Registers();

        public Controller103Registers Controller103 { get; set; } = new Controller103Registers();

        #endregion Properties

        #region Nested

        public class Controller103Registers : RegistersCommon
        {
            #region Properties
            public sealed override string TEMPERATURE_REFERENCE_H1 { get; } = "AGenData[302]";  //From file: Controller103.tempcontrol.pup2
            public sealed override string TEMPERATURE_REFERENCE_H0 { get; } = "AGenData[301]"; //From file: Controller103.tempcontrol.pup2
            public sealed override string TEMPERATURE_H1 { get; } = "DUserParam[1]";    //From file: Controller103.tempcontrol.pup2
            public sealed override string TEMPERATURE_H0 { get; } = "CUserParam[1]";   //From file: Controller103.tempcontrol.pup2
            public string FEED_FORWARD_COMPENSATION_H0 { get; } = "CUserParam[14]"; //From file: Controller103.tempcontrol.pup2
            public string FEED_FORWARD_COMPENSATION_H1 { get; } = "DUserParam[14]"; //From file: Controller103.tempcontrol.pup2
            public string TEMPERATURE_ERROR_LAST_H0 { get; } = "CUserParam[9]"; //From file: Controller103.tempcontrol.pup2
            public string TEMPERATURE_ERROR_LAST_H1 { get; } = "DUserParam[9]"; //From file: Controller103.tempcontrol.pup2
            public string CONTROL_DIFFERENTIAL_H0 { get; } = "CUserParam[4]";   //From file: Controller103.tempcontrol.pup2
            public string CONTROL_DIFFERENTIAL_H1 { get; } = "DUserParam[4]";   //From file: Controller103.tempcontrol.pup2
            public string TEMPERATURE_ERROR_H0 { get; } = "CUserParam[2]";  //From file: Controller103.tempcontrol.pup2
            public string TEMPERATURE_ERROR_H1 { get; } = "DUserParam[2]";  //From file: Controller103.tempcontrol.pup2
            public string CONTROL_INTEGRAL_H0 { get; } = "CUserParam[3]";   //From file: Controller103.tempcontrol.pup2
            public string TEMPERATURE_LAST_H1 { get; } = "DUserParam[13]";  //From file: Controller103.tempcontrol.pup2
            public string OFFSET_REFERENCE_Z2 { get; } = "AUserParam[2]";   //From file: Controller103.zaxes_synchronization.pup2
            public string OFFSET_REFERENCE_Z3 { get; } = "BUserParam[2]";   //From file: Controller103.zaxes_synchronization.pup2
            public string CONTROL_INTEGRAL_H1 { get; } = "DUserParam[3]";   //From file: Controller103.tempcontrol.pup2
            public string TEMPERATURE_LAST_H0 { get; } = "CUserParam[13]";  //From file: Controller103.tempcontrol.pup2
            public string AXES_SYNCHRONIZE_Z { get; } = "AGenData[3]";  //From file: Controller103.zaxes_synchronization.pup2
            public string OPEN_LOOP_RATIO_H0 { get; } = "CUserParam[35]";   //From file: Controller103.tempcontrol.pup2
            public string CONTROL_PID_OUT_H0 { get; } = "CUserParam[8]";    //From file: Controller103.tempcontrol.pup2
            public string CONTROL_PID_OUT_H1 { get; } = "DUserParam[8]";    //From file: Controller103.tempcontrol.pup2
            public string OPEN_LOOP_RATIO_H1 { get; } = "DUserParam[35]";   //From file: Controller103.tempcontrol.pup2
            public string DEBUG_HOME_STAT_Z3 { get; } = "AGenData[774]";    //From file: Controller103.zaxes_synchronization.pup2
            public string DEBUG_HOME_STAT_Z2 { get; } = "AGenData[773]";    //From file: Controller103.zaxes_synchronization.pup2
            public string POSITION_LAST_Z1 { get; } = "AGenData[781]";  //From file: Controller103.zaxes_synchronization.pup2
            public string ECAM_TABLE1_Y1 { get; } = "AGenData[700]";    //From file: Controller103.zaxes_synchronization.pup2
            public string ECAM_TABLE1_Y2 { get; } = "AGenData[701]";    //From file: Controller103.zaxes_synchronization.pup2
            public string SQUARE_TEST_H1 { get; } = "DUserParam[34]";   //From file: Controller103.tempcontrol.pup2
            public string SQUARE_TEST_H0 { get; } = "CUserParam[34]";   //From file: Controller103.tempcontrol.pup2
            public string DEBUG_STAT_Z3 { get; } = "AGenData[772]"; //From file: Controller103.zaxes_synchronization.pup2
            public string DEBUG_STAT_Z2 { get; } = "AGenData[771]"; //From file: Controller103.zaxes_synchronization.pup2
            public string POSITION_Z1 { get; } = "AGenData[303]";   //From file: Controller103.zaxes_synchronization.pup2
            public string AXES_RESET_Z { get; } = "AGenData[2]";    //From file: Controller103.zaxes_synchronization.pup2
            public string AXES_VALID_Z { get; } = "AGenData[1]";    //From file: Controller103.zaxes_synchronization.pup2
            public string AXES_HOME_Z { get; } = "AGenData[4]"; //From file: Controller103.zaxes_synchronization.pup2
            public string AXES_ABORT_Z { get; } = "AGenData[5]";    //From file: Controller103.zaxes_synchronization.pup2
            public string G_TX_BUFFER { get; } = "AGenData[300]";   //From file: Controller103.main.pup2
            public string END_TIME_H0 { get; } = "CUserParam[12]";  //From file: Controller103.tempcontrol.pup2
            public string END_TIME_H1 { get; } = "DUserParam[12]";  //From file: Controller103.tempcontrol.pup2
            public string OFFSET_Z3 { get; } = "BUserParam[1]"; //From file: Controller103.zaxes_synchronization.pup2
            public string OFFSET_Z2 { get; } = "AUserParam[1]"; //From file: Controller103.zaxes_synchronization.pup2
            public string OFFSET { get; } = "AGenData[770]";    //From file: Controller103.zaxes_synchronization.pup2
            public string KI_H0 { get; } = "CUserParam[6]"; //From file: Controller103.tempcontrol.pup2
            public string KD_H1 { get; } = "DUserParam[7]"; //From file: Controller103.tempcontrol.pup2
            public string KP_H1 { get; } = "DUserParam[5]"; //From file: Controller103.tempcontrol.pup2
            public string KI_H1 { get; } = "DUserParam[6]"; //From file: Controller103.tempcontrol.pup2
            public string KP_H0 { get; } = "CUserParam[5]"; //From file: Controller103.tempcontrol.pup2
            public string KD_H0 { get; } = "CUserParam[7]";  //From file: Controller103.tempcontrol.pup2

            #endregion Properties
        }

        public class Controller101Registers : RegistersCommon101
        {
            #region Properties

            public string EXTRUDER_SYNCHRONIZATION_ENABLED_E1 { get; } = "GUserParam[3]";  //From file: controller0.cnc_extruder.pup2
            public string PREVIOUS_CNC_VELOCITY_E1 { get; } = "GUserParam[7]";  //From file: controller0.cnc_extruder.pup2
            public string EXTRUDER_MOTION_MODE_E1 { get; } = "GUserParam[4]";   //From file: controller0.cnc_extruder.pup2
            public string GOOD_STATE_FLAG { get; } = "AGenData[650]";  //HAL Layer Register
            public string MCODE_SETPOINT_POT_FF { get; } = "AGenData[613]";
            public string EXTRUDER_TARGET_E1 { get; } = "GUserParam[1]";    //From file: controller0.cnc_extruder.pup2
            public string EXTRUDER_SPEED_E1 { get; } = "GUserParam[2]"; //From file: controller0.cnc_extruder.pup2
            public string EXTRUDER_RATIO_E1 { get; } = "GUserParam[5]"; //From file: controller0.cnc_extruder.pup2
            public string JAM_DETECTION_COUNTER_E1 { get; } = "GUserParam[9]";
            public string BM_ENABLE_E0 { get; } = "DUserParam[10]";
            public string BM_ENABLE_E1 { get; } = "GUserParam[10]";
            public string LAST_Z1_POSITION { get; } = "AGenData[400]";  //From file: controller0.cnc_to_com.pup2
            public string G_TXBUFFER { get; } = "AGenData[300]";   //From file: controller0.main.pup2
            public string USER_Z_OFFSET { get; } = "AGenData[345]";  //From file: Controller0.Routines.pup2
            public string ERR_MAP_SWAP_ACTIVE { get; } = "AGenData[348]";  //From file: Controller0.Routines.pup2 (Used in M420 Mcode)
            public string ENABLE_TOPO { get; } = "AGenData[349]";  //From file: Controller0.Routines.pup2
            public string ERRMAP_TOOLHEAD { get; } = "AGenData[350]";   //From file: Controller0.Routines.pup2 (Used in M420 Mcode)
            public string ENABLE_DYNAMIC_JOG_LIMITS { get; } = "AGenData[100]";  //From file: Controller0.Main.pup2
            public string SAFE_TOOLHEAD_DISTANCE { get; } = "AGenData[101]";  //From file: Controller0.Main.pup2
            #endregion Properties
        }

        #endregion Nested
    }
}
