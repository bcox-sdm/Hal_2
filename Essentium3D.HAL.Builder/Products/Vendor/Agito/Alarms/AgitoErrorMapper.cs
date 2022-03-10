using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Enumerations;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms
{
    public static class AgitoErrorMapper
    {
        public static HSE_AxisErrorCodes ConFltToHSEAxisErrors(ConFlt conFlt)
        {
            HSE_AxisErrorCodes resultCode = HSE_AxisErrorCodes.NO_ERROR;
            switch (conFlt)
            {
                case ConFlt.NO_FAULT:
                    resultCode = HSE_AxisErrorCodes.NO_ERROR;
                    break;
                case ConFlt.ABORT_SIGNAL:
                    resultCode = HSE_AxisErrorCodes.USER_ABORT;
                    break;
                case ConFlt.SHORT_PHASE:
                    resultCode = HSE_AxisErrorCodes.SHORT_PHASE;
                    break;
                case ConFlt.MOTOR_STUCK:
                    resultCode = HSE_AxisErrorCodes.MOTOR_STUCK;
                    break;
                case ConFlt.POS_ERROR_LIMIT:
                    resultCode = HSE_AxisErrorCodes.POSITION_ERROR;
                    break;
                case ConFlt.VEL_HIGH:
                case ConFlt.VEL_ERROR_LIMIT:
                    resultCode = HSE_AxisErrorCodes.VELOCITY_ERROR;
                    break;
                case ConFlt.ENCODER_DISCONNECTED:
                case ConFlt.HALL_DISCONNECTED:
                case ConFlt.AUX_ENC_DISCONNECTED:
                case ConFlt.ENCODER_TYPE_NOT_SUPPORTED:
                case ConFlt.AUXILIARY_ENCODER_TYPE_NOT_SUPPORTED:
                    resultCode = HSE_AxisErrorCodes.FEEDBACK_ERROR;
                    break;
                case ConFlt.VBUS_LOW:
                case ConFlt.VLOGIC_LOW:
                case ConFlt.STO2_OR_PWR_UNDEVOLTAGE:
                case ConFlt.UNDERVOLTAGE:
                    resultCode = HSE_AxisErrorCodes.UNDER_VOLTAGE;
                    break;
                case ConFlt.BUS_CURR_HIGH:
                case ConFlt.DRV_POWER_LIMIT:
                case ConFlt.OVER_CURRENT:
                case ConFlt.OVER_CONT_CURR_BIN_AMP:
                    resultCode = HSE_AxisErrorCodes.DRIVER_OVERCURRENT;
                    break;
                case ConFlt.VBUS_HIGH:
                case ConFlt.VLOGIC_HIGH:
                case ConFlt.OVER_VOLTAGE_BIN_AMP:
                case ConFlt.VBUS_HIGH_EXCEED_LIMIT:
                    resultCode = HSE_AxisErrorCodes.OVER_VOLTAGE;
                    break;
                case ConFlt.MOTOR_TEMP_HIGH:
                    resultCode = HSE_AxisErrorCodes.MOTOR_OVERTEMP;
                    break;
                case ConFlt.CI_COMM_LOST:
                    resultCode = HSE_AxisErrorCodes.CONNECTION_ERROR;
                    break;
                case ConFlt.IO_5V_SHORT:
                    resultCode = HSE_AxisErrorCodes.IO_ERROR;
                    break;
                case ConFlt.OTHER_AXIS_MOTOR_OFF:
                    resultCode = HSE_AxisErrorCodes.CNC_MOTION_ERROR;
                    break;
                case ConFlt.EXTERNAL_FAULT_INPUT:
                    resultCode = HSE_AxisErrorCodes.EXTERNAL_FAULT;
                    break;
                case ConFlt.STO1:
                case ConFlt.STO2_ACTIVE:
                    resultCode = HSE_AxisErrorCodes.STO_ERROR;
                    break;
                case ConFlt.AC_POWER_OFF:
                case ConFlt.AC_POWER_PHASE_CUTOFF:
                    resultCode = HSE_AxisErrorCodes.AC_POWER_ERROR;
                    break;
                case ConFlt.MOTOR_CURR_HIGH:
                case ConFlt.I2T_MOTOR_OVER_CURR:
                case ConFlt.MOTOR_B_OVER_CURR:
                case ConFlt.OVERCURR_C:
                    resultCode = HSE_AxisErrorCodes.MOTOR_OVERCURRENT;
                    break;
                case ConFlt.IPM_TEMP_HIGH:
                case ConFlt.CPU_TEMP_HIGH:
                case ConFlt.HIGH_BOARD_TEMP:
                    resultCode = HSE_AxisErrorCodes.DRIVE_OVER_TEMP;
                    break;
                case ConFlt.BUS_VOLTAGE_FAULT:
                    resultCode = HSE_AxisErrorCodes.BUS_VOLTAGE_ERROR;
                    break;
                case ConFlt.PH_A_CURR_HIGH:
                case ConFlt.PH_B_CURR_HIGH:
                case ConFlt.PH_C_CURR_HIGH:
                case ConFlt.PHASE_A_CURRENT_FW:
                case ConFlt.PHASE_B_CURRENT_FW:
                case ConFlt.PHASE_C_CURRENT_FW:
                    resultCode = HSE_AxisErrorCodes.PHASE_OVER_CURRENT;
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
                    resultCode = HSE_AxisErrorCodes.VENDOR_INTERNAL_ERROR;
                    break;
            }
            return resultCode;
        }

        internal static HSE_AxisErrorCodes CIStatus_1ToHSEAxisErrors(CiStatus_1 ciStatus)
        {
            return ciStatus != CiStatus_1.CONNECTED ? HSE_AxisErrorCodes.CONNECTION_ERROR : HSE_AxisErrorCodes.NO_ERROR;
        }

        public static HSE_AxisErrorCodes StatRegToHSEAxisErrors(StatReg statReg)
        {
            HSE_AxisErrorCodes resultCode = HSE_AxisErrorCodes.NO_ERROR;
            resultCode |= (statReg & StatReg.FWD_LIMIT) != StatReg.NO_STATUS ? HSE_AxisErrorCodes.FORWARD_LIMIT : HSE_AxisErrorCodes.NO_ERROR;
            resultCode |= (statReg & StatReg.REV_LIMIT) != StatReg.NO_STATUS ? HSE_AxisErrorCodes.REVERSE_LIMIT : HSE_AxisErrorCodes.NO_ERROR;
            resultCode |= (statReg & StatReg.COMMUTATION_DONE) != StatReg.COMMUTATION_DONE ? HSE_AxisErrorCodes.COMMUTATION_ERROR : HSE_AxisErrorCodes.NO_ERROR;
            return resultCode;
        }

        public static string GetAgitoErrorDescription(int errorCode) => AAComm.Services.ControllerErrorInterpreter.Instance.GetErrorDescriptionByCode(errorCode);
        public static HSE_ControllerErrorCodes ProgStatToControllerErrors(ProgStat progStatAll)
        {
            HSE_ControllerErrorCodes resultCode = HSE_ControllerErrorCodes.NO_ERROR;
            switch (progStatAll)
            {
                case ProgStat.RUNNING:
                    resultCode = HSE_ControllerErrorCodes.NO_ERROR;
                    break;
                case ProgStat.NO_USER_PROGRAMS:
                case ProgStat.NOT_RUNNING:
                case ProgStat.ERROR:
                    resultCode = HSE_ControllerErrorCodes.USER_PROGRAM_ERROR;
                    break;
                default:
                    break;
            }
            return resultCode;
        }
    }
}
