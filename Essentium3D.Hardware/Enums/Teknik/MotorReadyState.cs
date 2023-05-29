using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Essentium3D.Hardware.Enums.Teknik
{
    public enum MotorReadyState
    {


        [Description("The motor is not enabled")]
        MOTOR_DISABLED = 0,
        [Description("The motor is in the process of enabling")]
        MOTOR_ENABLING,
        [Description("The motor is enabled and not moving, but HLFB is not asserted")]
        MOTOR_FAULTED,
        [Description("The motor is enabled and HLFB is asserted")]
        MOTOR_READY,
        [Description("The motor is enabled and moving")]
        MOTOR_MOVING
    }
}
