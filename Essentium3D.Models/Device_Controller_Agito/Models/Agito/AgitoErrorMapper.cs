using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;

namespace Essentium3D.Hse.Models.Agito
{
    public static class AgitoErrorMapper
    {
        public static AxisErrorCodes ConFltToHSEAxisErrors(ConFlt conFlt)
        {
            AxisErrorCodes resultCode = AxisErrorCodes.NO_ERROR;
            switch (conFlt)
            {
                case ConFlt.NO_FAULT:
                    resultCode = AxisErrorCodes.NO_ERROR;
                    break;
                case ConFlt.ABORT_SIGNAL:
                    resultCode = AxisErrorCodes.USER_ABORT;
                    break;
                case ConFlt.SHORT_PHASE:
                    resultCode = AxisErrorCodes.SHORT_PHASE;
                    break;
                case ConFlt.MOTOR_STUCK:
                    resultCode = AxisErrorCodes.MOTOR_STUCK;
                    break;
                case ConFlt.POS_ERROR_LIMIT:
                    resultCode = AxisErrorCodes.POSITION_ERROR;
                    break;
                case ConFlt.VEL_HIGH:
                case ConFlt.VEL_ERROR_LIMIT:
                    resultCode = AxisErrorCodes.VELOCITY_ERROR;
                    break;
                case ConFlt.ENCODER_DISCONNECTED:
                case ConFlt.HALL_DISCONNECTED:
                case ConFlt.AUX_ENC_DISCONNECTED:
                case ConFlt.ENCODER_TYPE_NOT_SUPPORTED:
                case ConFlt.AUXILIARY_ENCODER_TYPE_NOT_SUPPORTED:
                    resultCode = AxisErrorCodes.FEEDBACK_ERROR;
                    break;
                case ConFlt.VBUS_LOW:
                case ConFlt.VLOGIC_LOW:
                case ConFlt.STO2_OR_PWR_UNDEVOLTAGE:
                case ConFlt.UNDERVOLTAGE:
                    resultCode = AxisErrorCodes.UNDER_VOLTAGE;
                    break;
                case ConFlt.BUS_CURR_HIGH:
                case ConFlt.DRV_POWER_LIMIT:
                case ConFlt.OVER_CURRENT:
                case ConFlt.OVER_CONT_CURR_BIN_AMP:
                    resultCode = AxisErrorCodes.DRIVER_OVERCURRENT;
                    break;
                case ConFlt.VBUS_HIGH:
                case ConFlt.VLOGIC_HIGH:
                case ConFlt.OVER_VOLTAGE_BIN_AMP:
                case ConFlt.VBUS_HIGH_EXCEED_LIMIT:
                    resultCode = AxisErrorCodes.OVER_VOLTAGE;
                    break;
                case ConFlt.MOTOR_TEMP_HIGH:
                    resultCode = AxisErrorCodes.MOTOR_OVERTEMP;
                    break;
                case ConFlt.CI_COMM_LOST:
                    resultCode = AxisErrorCodes.CONNECTION_ERROR;
                    break;
                case ConFlt.IO_5V_SHORT:
                    resultCode = AxisErrorCodes.IO_ERROR;
                    break;
                case ConFlt.OTHER_AXIS_MOTOR_OFF:
                    resultCode = AxisErrorCodes.CNC_MOTION_ERROR;
                    break;
                case ConFlt.EXTERNAL_FAULT_INPUT:
                    resultCode = AxisErrorCodes.EXTERNAL_FAULT;
                    break;
                case ConFlt.STO1:
                case ConFlt.STO2_ACTIVE:
                    resultCode = AxisErrorCodes.STO_ERROR;
                    break;
                case ConFlt.AC_POWER_OFF:
                case ConFlt.AC_POWER_PHASE_CUTOFF:
                    resultCode = AxisErrorCodes.AC_POWER_ERROR;
                    break;
                case ConFlt.MOTOR_CURR_HIGH:
                case ConFlt.I2T_MOTOR_OVER_CURR:
                case ConFlt.MOTOR_B_OVER_CURR:
                case ConFlt.OVERCURR_C:
                    resultCode = AxisErrorCodes.MOTOR_OVERCURRENT;
                    break;
                case ConFlt.IPM_TEMP_HIGH:
                case ConFlt.CPU_TEMP_HIGH:
                case ConFlt.HIGH_BOARD_TEMP:
                    resultCode = AxisErrorCodes.DRIVE_OVER_TEMP;
                    break;
                case ConFlt.BUS_VOLTAGE_FAULT:
                    resultCode = AxisErrorCodes.BUS_VOLTAGE_ERROR;
                    break;
                case ConFlt.PH_A_CURR_HIGH:
                case ConFlt.PH_B_CURR_HIGH:
                case ConFlt.PH_C_CURR_HIGH:
                case ConFlt.PHASE_A_CURRENT_FW:
                case ConFlt.PHASE_B_CURRENT_FW:
                case ConFlt.PHASE_C_CURRENT_FW:
                    resultCode = AxisErrorCodes.PHASE_OVER_CURRENT;
                    break;
                case ConFlt.IPM_FAULT:
                case ConFlt.MISMATCH_AMP_TYPE:
                case ConFlt.UNEXPECTED_ERROR:
                case ConFlt.AMP_ISOLATED_5V_FAULT:
                case ConFlt.FORCE_LIMIT:
                case ConFlt.MISSING_ANALOG_FEEDBACK:
                case ConFlt.DUAL_LOOP_DIFFERENCE:
                case ConFlt.INTERNAL_RELAY_OFF:
                case ConFlt.AMP_TYPE_NOT_SUPPORTED:
                case ConFlt.HIGH_POS_ERR_OL:
                case ConFlt.HIGH_VEL_ERR_OL:
                case ConFlt.HIGH_FORCE_ERR_OL:
                case ConFlt.GEAR_TRACKING_ERROR:
                case ConFlt.STICKY_PULSES:
                case ConFlt.KILL_INPUT:
                case ConFlt.ALEGRO_FAULT:
                case ConFlt.V28_NO_REASON:
                case ConFlt.FPGA_WATCHDOG:
                case ConFlt.PWD_DEAD_TIME_SHORT:
                default:
                    resultCode = AxisErrorCodes.VENDOR_INTERNAL_ERROR;
                    break;
            }
            return resultCode;
        }

        public static AxisErrorCodes CIStatus_1ToHSEAxisErrors(CiStatus_1 ciStatus)
        {
            return ciStatus != CiStatus_1.CONNECTED && ciStatus != 0 ? AxisErrorCodes.CONNECTION_ERROR : AxisErrorCodes.NO_ERROR;
        }

        public static AxisErrorCodes StatRegToHSEAxisErrors(StatReg statReg)
        {
            AxisErrorCodes resultCode = AxisErrorCodes.NO_ERROR;
            if (statReg != StatReg.NO_STATUS)
            {
                resultCode |= (statReg & StatReg.FWD_LIMIT) != StatReg.NO_STATUS ? AxisErrorCodes.FORWARD_LIMIT : AxisErrorCodes.NO_ERROR;
                resultCode |= (statReg & StatReg.REV_LIMIT) != StatReg.NO_STATUS ? AxisErrorCodes.REVERSE_LIMIT : AxisErrorCodes.NO_ERROR;
                resultCode |= (statReg & StatReg.COMMUTATION_DONE) != StatReg.COMMUTATION_DONE ? AxisErrorCodes.COMMUTATION_ERROR : AxisErrorCodes.NO_ERROR;
            }
            return resultCode;
        }

        public static string GetAgitoErrorDescription(int errorCode) => AAComm.Services.ControllerErrorInterpreter.Instance.GetErrorDescriptionByCode(errorCode);
        public static ControllerErrorCodes ProgStatToControllerErrors(ProgStat progStatAll)
        {
            ControllerErrorCodes resultCode = ControllerErrorCodes.NO_ERROR;
            switch (progStatAll)
            {
                case ProgStat.RUNNING:
                    resultCode = ControllerErrorCodes.NO_ERROR;
                    break;
                case ProgStat.NO_USER_PROGRAMS:
                case ProgStat.NOT_RUNNING:
                case ProgStat.ERROR:
                    resultCode = ControllerErrorCodes.USER_PROGRAM_ERROR;
                    break;
                default:
                    break;
            }
            return resultCode;
        }
    }
}
