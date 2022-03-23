
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Models
{
    [Obsolete("Please use Registers280 class instead.", false)]
    public class Controller103_Registers280_DEPRICATED
    {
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
    }
}

// JJF -- Is this how we want to handle different 
//public class Controller101_240
//{

//}

//public class Controller101_280
//{

//}

//public class Controller103_280
//{

//}