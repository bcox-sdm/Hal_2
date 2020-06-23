using System.ComponentModel;

namespace Essentium3D.Agito.Domain
{
    public enum HomingStatType
    {
        [Description("No homing was done after power on or reset")]
        NoHoming = 0,
        [Description("The homing process has been successfully completed.")]
        HomingSuccessfully = 100,
        [Description("The homing process failed (and aborted) due to wrong parameter at HomingDef[] array parameter (the parameters related to each step are checked when each step starts during the homing process).")]
        Error1 = -1,
        [Description("The homing process failed (and aborted) due to timeout during one of the homing steps. Each step (if relevant) is defined with a timeout. In case this timeout pass and the step has not yet completed, it is an error.")]
        Error2 = -2,
        [Description("The homing process failed (and aborted) due to unexpected motor off. This means that during one of the homing steps, the axis was disabled due to some fault (reflected at the value of ConFlt) and the step could not be completed.")]
        Error3 = -3,
        [Description("The homing process failed (and aborted) due to wrong motion reason. This means that a given step at the homing process, which expects a given reason for end of motion (RLS, index, reached target…) encounters a different reason for ending the motion. ")]
        Error4 = -4,
        [Description("The homing process failed (and aborted) due to wrong step type. This means that the homing process reached a step whose type (as defined in the HomingDef[] array parameter) is not recognized. ")]
        Error5 = -5,
        [Description("The homing process failed (and aborted) due to in-motion. This means that the homing process detected that the axis is in-motion, while it is starting a new step.")]
        Error6 = -6,
        [Description("The homing process failed(and aborted) due to too many steps.This error will happen if the homing process will reach the last step defined in the HomingDef[] array parameter, and it will not be an end of homing step.")]
        Error7 = -7,
        [Description("The homing process failed(and aborted) due to unexpected limit.This error is relevant only to one of the homing steps type: HOMING_TYPE_CHECK_THAT_OUT_OF_LIMITS.See more details below. ")]
        Error8 = -8,
        Step1 = 1,
        Step2 = 2,
        Step3 = 3,
        Step4 = 4,
        Step5 = 5,
        Step6 = 6,
        Step7 = 7,
        Step8 = 8,
        Step9 = 9,
        Step10 = 10,
        Step11 = 11,
        Step12 = 12,
        Step13 = 13,
        Step14 = 14,
        Step15 = 15,
    }
}
