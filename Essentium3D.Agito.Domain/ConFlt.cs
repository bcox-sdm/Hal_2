using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// From Agito Table ConFlt
    /// </summary>
    public enum ConFlt
    {
        [Description("No fault has occurred")]
        NO_FAULT = 0,
        [Description("Abort signal was detected")]
        ABORT_SIGNAL = 1001,
        [Description("Short from motor phase to ground")]
		SHORT_PHASE = 1002 ,
        [Description("The encoder is disconnected")]
		ENCODER_DISCONNECTED  = 1003 ,
        [Description("FPGA watchdog not received")]
		FPGA_WATCHDOG  = 1004 ,
        [Description("PWM dead time too short")]
		PWD_DEAD_TIME_SHORT  = 1005 ,
        [Description("Hall input disconnected")]
		HALL_DISCONNECTED  = 1006 ,
        [Description("Motor is stuck")]
		MOTOR_STUCK  = 1007 ,
        [Description("Bus Voltage too high")]
		VBUS_HIGH  = 1008 ,
        [Description("Bus Voltage too low")]
		VBUS_LOW  = 1009 ,
        [Description("Logic Voltage too high")]
		VLOGIC_HIGH  = 1010 ,
        [Description("Logic Voltage too low")]
		VLOGIC_LOW  = 1011 ,
        [Description("Bus current too high")]
		BUS_CURR_HIGH  = 1012 ,
        [Description("Phase A current too high")]
		PH_A_CURR_HIGH  = 1013 ,
        [Description("Phase B current too high")]
		PH_B_CURR_HIGH = 1014 ,
        [Description("Phase C current too high")]
		PH_C_CURR_HIGH = 1015 ,
        [Description("Motor current too high")]
		MOTOR_CURR_HIGH  = 1016 ,
        [Description("Driver power exceeds limit")]
		DRV_POWER_LIMIT  = 1017 ,
        [Description("IPM temperature too high")]
		IPM_TEMP_HIGH  = 1018 ,
        [Description("Velocity too high")]
		VEL_HIGH  = 1019 ,
        [Description("Position error exceeds limit")]
		POS_ERROR_LIMIT  = 1020 ,
        [Description("Velocity error exceeds limit")]
		VEL_ERROR_LIMIT  = 1021 ,
        [Description("CPU temperature too high")]
		CPU_TEMP_HIGH  = 1022 ,
        [Description("Bus Voltage too high - exceed absolute limitation")]
		VBUS_HIGH_EXCEED_LIMIT  = 1023 ,
        [Description("STO1 activated")]
		STO1  = 1024 ,
        [Description("Over current detected")]
		OVER_CURRENT  = 1025 ,
        [Description("Auxiliary encoder disconnected")]
		AUX_ENC_DISCONNECTED  = 1026 ,
        [Description("IPM fault")]
		IPM_FAULT  = 1027 ,
        [Description("The selected encoder type is currently not supported")]
		ENCODER_TYPE_NOT_SUPPORTED  = 1028 ,
        [Description("The selected auxiliary encoder type is currently not supported")]
		AUXILIARY_ENCODER_TYPE_NOT_SUPPORTED = 1029 ,
        [Description("STO2 activated or internal amp. power failure, Motion ended: Unexpected Motor Off")]
        STO2_OR_PWR_UNDEVOLTAGE = 1034,
  		[Description(" AC Power supply to the control was cut off")]
		AC_POWER_OFF = 1035,
		[Description(" Over current detected on motor B")]
		MOTOR_B_OVER_CURR = 1036,
		[Description(" Over continuous current detected on built-in Linear Amplifier")]
		OVER_CONT_CURR_BIN_AMP = 1037,
		[Description(" Over voltage detected by the built-in Linear Amplifier")]
		OVER_VOLTAGE_BIN_AMP = 1038,
		[Description(" AAmpType and BAmpType have conflicting values. Can not be one Linear and one PWM")]
		MISMATCH_AMP_TYPE = 1039,
		[Description(" Motor temperature too high")]
		MOTOR_TEMP_HIGH = 1040,
		[Description(" Unexpected error code, consult Agito")]
		UNEXPECTED_ERROR = 1041,
		[Description(" Amplifier isolated 5v fault")]
		AMP_ISOLATED_5V_FAULT = 1042,
		[Description(" CI Communication was disconnected")]
		CI_COMM_LOST = 1043,
		[Description(" Motor current over I2T")]
		I2T_MOTOR_OVER_CURR = 1044,
		[Description(" Force error exceeds limit")]
		FORCE_LIMIT = 1045,
		[Description(" Force control: analog force feedback not defined")]
		MISSING_ANALOG_FEEDBACK = 1046,
		[Description(" One of the 5v output pins for encoders or I/O activated the current limitation. Check your HW connections!")]
		IO_5V_SHORT = 1047,
		[Description(" Other member axis got motor off")]
		OTHER_AXIS_MOTOR_OFF = 1048,
		[Description(" Dual Loop high difference between velocities")]
		DUAL_LOOP_DIFFERENCE = 1049,
		[Description(" External fault input (for example: of external drive) is activated")]
		EXTERNAL_FAULT_INPUT = 1050,
		[Description(" Internal relay is still switched off. Try waiting more time after power on before enabling the motor")]
		INTERNAL_RELAY_OFF = 1051,
		[Description(" STO2 activated")]
		STO2_ACTIVE = 1052,
		[Description(" AmpType value not allowed for this product")]
		AMP_TYPE_NOT_SUPPORTED = 1053,
		[Description(" At least one required phase of the AC Power inputs was cut off")]
		AC_POWER_PHASE_CUTOFF = 1054,
		[Description(" Position error exceeds limit in open-loop")]
		HIGH_POS_ERR_OL = 1055,
		[Description(" Velocity error exceeds limit in open-loop")]
		HIGH_VEL_ERR_OL = 1056,
		[Description(" Force error exceeds limit in open-loop")]
		HIGH_FORCE_ERR_OL = 1057,
		[Description(" Undervoltage detected on 10.5v supply (8v threshold)")]
		UNDERVOLTAGE = 1058,
		[Description(" Over current detected on motor C")]
		OVERCURR_C = 1059,
		[Description(" Product temperature (BoardTemp) too high")]
		HIGH_BOARD_TEMP = 1060,
		[Description(" Objet: Bus voltage emergency by FPGA")]
		BUS_VOLTAGE_FAULT = 1080,
		[Description(" Objet: Sticky bits detected by FPGA")]
		STICKY_PULSES = 1081,
		[Description(" SPARK: Kill input switch was detected")]
		KILL_INPUT = 1180,
		[Description(" User1: Gear tracking error too high")]
		GEAR_TRACKING_ERROR = 1300,
		[Description(" Phase A current too high, detected by FPGA")]
		PHASE_A_CURRENT_FW = 1301,
		[Description(" Phase B current too high, detected by FPGA")]
		PHASE_B_CURRENT_FW = 1302,
		[Description(" Phase C current too high, detected by FPGA")]
		PHASE_C_CURRENT_FW = 1303,
		[Description(" Allegro fault output was activated")]
		ALEGRO_FAULT = 1304,
		[Description(" FPGA shut down the 28v")]
		V28_NO_REASON = 1305,


	}
}
