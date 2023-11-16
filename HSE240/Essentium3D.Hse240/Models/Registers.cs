using Essentium3D.Hse.Models;

namespace Essentium3D.Hse240.Models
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

            #region Heater Control

            //---------------------- Heaters Control-------------------------/
            public string FEED_FORWARD_COMPENSATION_H1       {get; } = "FUserParam[14]";  //From file: controller101.cnc_heater.pup2
            public string FEED_FORWARD_COMPENSATION_H0       {get; } = "EUserParam[14]";  //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_ERROR_LAST_H0          {get; } = "EUserParam[9]";  //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_ERROR_LAST_H1          {get; } = "FUserParam[9]";  //From file: controller101.cnc_heater.pup2
            public string CONTROL_DIFFERENTIAL_H0            {get; } = "EUserParam[4]";    //From file: controller101.cnc_heater.pup2
            public string CONTROL__DIFFERENTIAL_H1           {get; } = "FUserParam[4]";   //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_HB_FAN_H0              {get; } = "AGenData[209]";  //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_HB_FAN_H1              {get; } = "AGenData[219]";  //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_ERROR_H0               {get; } = "EUserParam[2]";   //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_ERROR_H1               {get; } = "FUserParam[2]";   //From file: controller101.cnc_heater.pup2
            public string EXTRUDER_KVALUE_E0_1               {get; } = "DUserParam[8]";   //From file: controller101.cnc_extruder.pup2
            public string CONTROL_INTEGRAL_H1                {get; } = "FUserParam[3]";    //From file: controller101.cnc_heater.pup2
            public string CONTROL_INTEGRAL_H0                {get; } = "EUserParam[3]";    //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_LAST_H1                {get; } = "FUserParam[13]";   //From file: controller101.cnc_heater.pup2
            public string TEMPERATURE_LAST_H0                {get; } = "EUserParam[13]";   //From file: controller101.cnc_heater.pup2
            public string CONTROL_PID_OUT_H1                 {get; } = "FUserParam[8]";     //From file: controller101.cnc_heater.pup2
            public string OPEN_LOOP_RATIO_H0                 {get; } = "EUserParam[35]";    //From file: controller101.cnc_heater.pup2
            public string OPEN_LOOP_RATIO_H1                 {get; } = "FUserParam[35]";    //From file: controller101.cnc_heater.pup2
            public string CONTROL_PID_OUT_H0                 {get; } = "EUserParam[8]";     //From file: controller101.cnc_heater.pup2
            public string SQUARE_TEST_H0                     {get; } = "EUserParam[34]";    //From file: controller101.cnc_heater.pup2
            public string SQUARE_TEST_H1                     {get; } = "FUserParam[34]";    //From file: controller101.cnc_heater.pup2
            public string TEMP_SENSOR_H0                     {get; } = "AGenData[950]";     //From file: controller101.cnc_heater.pup2
            public string G_TX_BUFFER                        {get; } = "AGenData[300]";    //(GLOBAL) From file: controller101.main.pup2
            public string END_TIME_H1                        {get; } = "FUserParam[12]";   //From file: controller101.cnc_heater.pup2
            public string END_TIME_H0                        {get; } = "EUserParam[12]";   //From file: controller101.cnc_heater.pup2
            public string SENSOR_H0                          {get; } = "EUserParam[10]";     //From file: controller101.cnc_heater.pup2
            public string SENSOR_H1                          {get; } = "FUserParam[10]";     //From file: controller101.cnc_heater.pup2
            public string KI_H0                              {get; } = "EUserParam[6]";  //From file: controller101.cnc_heater.pup2
            public string KD_H1                              {get; } = "FUserParam[7]";  //From file: controller101.cnc_heater.pup2
            public string KI_H1                              {get; } = "FUserParam[6]";  //From file: controller101.cnc_heater.pup2
            public string KP_H1                              {get; } = "FUserParam[5]";  //From file: controller101.cnc_heater.pup2
            public string KD_H0                              {get; } = "EUserParam[7]";  //From file: controller101.cnc_heater.pup2
            public string KP_H0                              {get; } = "EUserParam[5]";  //From file: controller101.cnc_heater.pup2

            #endregion Heater Control

            #region Mcode Peripheral Requests
            public string PART_FAN_T0_M107_REQUEST           {get; } = "DUserParam[22]";
            public string PART_FAN_T1_M107_REQUEST           {get; } = "GUserParam[22]";
            public string PART_FAN_T0_M107_SETPOINT           {get; } = "DUserParam[23]";
            public string PART_FAN_T1_M107_SETPOINT          {get; } = "GUserParam[23]";
            public string MCODE_REQUEST_BV_HEATER3           {get; } = "AGenData[614]";
            public string MCODE_SETPOINT_BV_HEATER3          {get; } = "AGenData[615]";
            public string BLOCKING_MCODE_REQUEST_BV_HEATER3  {get; } = "AGenData[622]";
            public string BLOCKING_MCODE_SETPOINT_BV_HEATER3 {get; } = "AGenData[623]";

            #endregion Mcode Peripheral Requests

            #region Swap Registers
            // ---------------------- Swap Axis Registers -------------------------//
            public string TOOL_HEAD_TRIGGER { get; } = "AGenData[530]";  //From file: controller101.main.pup2
            public string HEAD_STATE { get; } = "AGenData[531]";     //From file: controller101.main.pup2

            public string T0_StartPrintMode                  {get; } = "GUserParam[1]";
            public string T0_StartTouchMode                  {get; } = "GUserParam[2]";
            public string T0_StartHome				         {get; } = "GUserParam[3]";
            public string T0_PrintAngle			             {get; } = "GUserParam[4]";
            public string T0_PreloadAngle  	                 {get; } = "GUserParam[5]"; 
            public string Dither           		             {get; } = "GUserParam[6]";
            public string Tries           	    	         {get; } = "GUserParam[7]";
            public string MaxTries           	             {get; } = "GUserParam[8]";
            public string T0_StartFlagLift                   {get; } = "GUserParam[9]";
            public string T0_FlagLifted                      {get; } = "GUserParam[10]";
            public string T1_StartPrintMode		             {get; } = "GUserParam[11]";
            public string T1_StartTouchMode		             {get; } = "GUserParam[12]";
            public string T1_StartHome				         {get; } = "GUserParam[13]";
            public string T1_PrintAngle		                 {get; } = "GUserParam[14]";
            public string T1_PreloadAngle			         {get; } = "GUserParam[15]";
            public string T1_StartFlagLift                   {get; } = "GUserParam[16]";
            public string T1_FlagLifted                      {get; } = "GUserParam[17]";
            public string FastHome					         {get; } = "GUserParam[31]";
            public string SlowHome					         {get; } = "GUserParam[32]";
            public string SwapSpeed				             {get; } = "GUserParam[33]";
            public string SwapBacklashCompensation           {get; } = "GUserParam[37]";
            public string SlowFlagLift                       {get; } = "GUserParam[38]";
            public string T0_JamRecover	                     {get; } = "GUserParam[41]";
            public string JamRecoverSpeed	                 {get; } = "GUserParam[42]";
            public string T0_JamRecoverDistance              {get; } = "GUserParam[43]";
            public string T1_JamRecover	                     {get; } = "GUserParam[44]";
            public string T1_JamRecoverDistance              {get; } = "GUserParam[45]";
            public string DitherSpeed                        {get; } = "GUserParam[46]";
            public string DitherAmplitude                    {get; } = "GUserParam[47]";
            public string DitherWait                         {get; } = "GUserParam[48]";
            public string SwapMaxTries                       {get; } = "GUserParam[49]";

            #endregion Swap Registers

            #region Workflow Flags
            // ------------------------Workflow Flags ------------------------------//

            public string IsPrintDisconnection               {get; } = "AGenData[651]";
            public string IsControlConfigured                {get; } = "AGenData[652]";
            public string IsPowerFail                        {get; } = "AGenData[653]";
            public string IsCalibrated                       {get; } = "AGenData[654]";
            public string IsPaused                           {get; } = "AGenData[655]";
            public string IsPreHeated                        {get; } = "AGenData[656]";
            public string IsPrintAborted                     {get; } = "AGenData[657]";
            public string IsPrintDone                        {get; } = "AGenData[658]";
            public string WATCHDOG_COUNTER                   {get; } = "ACounterUp[1]";
            public string WATCHDOG_ALARM                     {get; } = "AGenData[807]";

            #endregion Workflow Flags



            #endregion Properties
        }

        #endregion Nested
    }
}
