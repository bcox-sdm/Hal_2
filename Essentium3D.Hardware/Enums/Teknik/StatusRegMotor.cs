using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hardware.Enums.Teknik
{

    [Flags]
    public enum MotorRegStatus
    {
        /**
            TRUE if the commanded position equals the target position and
            the HLFB is asserted
        **/
        AtTargetPosition = 1 << 0,
        /**
            TRUE if the commanded velocity is nonzero
        **/
        StepsActive = 1 << 1,
        /**
            TRUE if the commanded velocity equals the target velocity
        **/
        AtTargetVelocity = 1 << 2,
        /**
            Direction of the most recent move
            TRUE if the last motion was in the positive direction
            Latches until start of new move
        **/
        MoveDirection = 1 << 3,
        /**
            TRUE if the HLFB is deasserted AND the enable output is asserted
            When set, any currently executing motion will get canceled
        **/
        MotorInFault = 1 << 4,
        /**
            TRUE if the motor's enable output is asserted AND the HLFB
            is NOT deasserted.
        **/
        Enabled = 1 << 5,
        /**
            TRUE if the last commanded move was a positional move.
        **/
        PositionalMove = 1 << 6,
        /**
            Reflects the state of the HLFB.
        **/
        HlfbState = 1 << 7,
        /**
            Alerts Present.
        **/
        AlertsPresent = 1 << 8,
        /**
            Motor ready state
        **/
        MotorReadyState_bit0 = 1 << 9,
        MotorReadyState_bit2 = 1 << 10,
        MotorReadyState_bit3 = 1 << 11,

        MotorReadyState = MotorReadyState_bit0 | MotorReadyState_bit2 | MotorReadyState_bit3,

        /**
            TRUE if enable trigger pulses are being sent
        **/
        Triggering = 1 << 12,
        /**
            Reflects the state of the associated positive limit connector.
        **/
        InPositiveLimit = 1 << 13,
        /**
            Reflects the state of the associated negative limit connector.
        **/
        InNegativeLimit = 1 << 14,
        /**
            Reflects the state of the associated E-stop sensor connector.
        **/
        InEStopSensor = 1 << 15,
    }
}
