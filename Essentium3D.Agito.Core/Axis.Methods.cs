using Essentium3D.Agito.Domain;
using System;

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        


        #region Helpers

        /// <summary>
        /// Returns the counts for given <paramref name="userUnits"/> as defined in the property UserUnits
        /// </summary>
        /// <param name="userUnits"></param>
        /// <returns></returns>
        public int ConvertToCounts(double userUnits) => (int)((double)userUnits * UserUnits.CountsPerUnitRatio);

        /// <summary>
        /// Returns the User Units for given <paramref name="counts"/> as defined in the property UserUnits
        /// </summary>
        /// <param name="counts"></param>
        /// <returns></returns>
        public double ConvertToUserUnits(int counts) => (double)counts / UserUnits.CountsPerUnitRatio;

        #endregion
        
        #region Commands

        /// <summary>
        /// Connect to Central-I
        /// </summary>
        public void Connect()
        {
            Messenger.SendCommand("CIConnect", PortIdChar);
        }

        /// <summary>
        /// Disconnect from Central-I
        /// </summary>
        public void Disonnect()
        {
            Messenger.SendCommand("CIDisconnect", PortIdChar);
        }

        /// <summary>
        /// Abort will stop the current motion immediately. If Abort is entered when no motion is in progress it has no effect.
        /// </summary>
        public void Abort()
        {
            Messenger.SendCommand("Abort", PortIdChar);
        }

        /// <summary>
        /// Clear ConFlt Erros
        /// </summary>
        public void ClearErrors()
        {
            if(!IsEnabled)
            {
                Messenger.SetParameter<int>("ConFlt", (int)ConFlt.NO_FAULT, this.PortIdChar);
            }
        }

        /// <summary>
        /// Starts predefined Commutation Method
        /// </summary>
        public void StartCommutation()
        {
            Messenger.SetParameter<int>("ComtMode[5]", 1282, this.PortIdChar);
        }

        /// <summary>
        ///  initiates a motion (assuming MotorOn is 1, i.e.: enabled) according to the value of MotionMode and other related parameters (such: as acceleration, speed and target position).
        /// The Begin command is used to begin a motion after all its parameters were set.This command will take effect only if the motor is enabled.Otherwise, an error will occur.
        /// The type of motion that will begin depends on MotionMode.
        /// The motion that begins uses all the relevant parameters as they were set before the Begin command was entered: speed, acceleration, deceleration, jerk, position target.
        /// After “Begin” is entered the motion parameters can be changed on the fly and will take effect immediately.
        /// </summary>
        internal void BeginMotion()
        {
            Messenger.SendCommand("Begin", PortIdChar);
        }

        /// <summary>
        /// The Axis will start the homing process according to the definitions at the HomingDef array parameter, while reporting its status, during the process, at the HomingStat parameter.
        /// The HomingOn parameter is cleared by the controller upon completion of the homing process(whether successfully or due to some error, as described below).
        /// </summary>
        public void Home()
        {
            Messenger.SetParameter<ON_OFF>("HomingOn", ON_OFF.ON, PortIdChar);
        }

        /// <summary>
        /// Sets the position limits for minimum and maximum
        /// </summary>
        /// <param name="min"> in UserUnits </param>
        /// <param name="max"> in UserUnits </param>
        public void SetPositionLimits(double min, double max)
        {
            MaxPositionLimit = max;
            MinPositionLimit = min;
        }

        /// <summary>
        /// Sets the maximum position error which when exceeded disables the axis with a conflt
        /// </summary>
        /// <param name="maxErr">max error in UserUnits</param>
        public void SetMaxPositionError(double maxErr)
        {
            Messenger.SetParameter<int>("MaxPosErr", ConvertToCounts(maxErr), this.PortIdChar);
        }

        /// <summary>
        /// SetPosition is used to assign a new value to the main axis position reading (and position reference). 
        /// SetPosition = 0 will change the position reading to become 0. Any value can be used.
        /// Other related internal variables are updated accordingly to allow a smooth change whether the motor is on or off.
        /// SetPosition can't be used in the following conditions (the controller will return with a suitable error code):
        ///     While the motor is in motion.
        ///     If Error mapping is activated.
        ///     If Auto Gain(Auto Inertia) is activated.
        ///     If the SetPosition value is outside of the range defined by RevPLim to FwdPLim(software position limits).
        ///     If the motor is enabled and Input Shaping is activated.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="useEncoder"></param>
        public void SetPosition(double position, bool useEncoder = false)
        {
            if (useEncoder)
                Messenger.SetParameter<int>("SetPosition", (int)position, this.PortIdChar);
            else
                Messenger.SetParameter<int>("SetPosition", ConvertToCounts(position), this.PortIdChar);
        }

        /// <summary>
        /// The Stop command will cause the current motion to stop using the deceleration defined in Decel. If Stop is sent when no motion is in progress it has no effect.
        /// </summary>
        public void Stop()
        {
            Messenger.SendCommand("Stop", PortIdChar);
        }


        /// <summary>
        /// Enable/ Disable the motor.
        /// </summary>
        /// <param name="state"> On or OFF</param>
        public void SetPower(ON_OFF state)
        {
            Messenger.SetParameter<ON_OFF>("MotorOn", state, this.PortIdChar);
        }

        /// <summary>
        /// Commands to disable the motor
        /// </summary>
        public void Disable()
        {
            Messenger.SetParameter<ON_OFF>("MotorOn", ON_OFF.OFF, this.PortIdChar);
        }

        /// <summary>
        /// Commands to enable the motor
        /// </summary>
        public void Enable()
        {
            Messenger.SetParameter<ON_OFF>("MotorOn", ON_OFF.ON, this.PortIdChar);
        }


        #endregion

        #region Routines

        /// <summary>
        /// Reset Axes faults by disable -> enable
        /// </summary>
        public void Reset()
        {
            Disable();
            Enable();
        }

        /// <summary>
        /// Commands a relative Point to Point motion based on <paramref name="direction"/> and <paramref name="distance"/>.
        /// </summary>
        /// <param name="direction"> Postive or Negative </param>
        /// <param name="distance"> In User Units </param>
        /// <param name="speed"> In User Units/s </param>
        public void MoveRelative(Directions direction, double distance, double speed)
        {
            //Logger.WriteLine($"Starting Move with velocity: {Speed} and distance: {Distance}");
            Stop();
            MotionMode = MotionModeType.PTP;
            if (direction == Directions.NEGATIVE)
                RelTrgt = Math.Abs(distance) * -1;
            else if (direction == Directions.POSITIVE)
                RelTrgt = Math.Abs(distance);
            Speed = Math.Abs(speed); 
            if(RelTrgt != 0)
            {
                Enable();
                BeginMotion();
            }
        }

        /// <summary>
        /// Commands a relative Repetitive Motion based on <paramref name="direction"/>, <paramref name="distance"/>, <paramref name="speed"/>.
        /// </summary>
        /// <param name="direction"></param>
        /// <param name="distance">[axis units]</param>
        /// <param name="speed">[axis units/sec]</param>
        /// <param name="wait">[ms]</param>
        public void MoveRelativeRepetitive(Directions direction, double distance, double speed, int wait = 0)
        {
            Stop();
            MotionMode = MotionModeType.PTP_REP;
            if (direction == Directions.NEGATIVE)
                RelTrgt = Math.Abs(distance) * -1;
            else if (direction == Directions.POSITIVE)
                RelTrgt = Math.Abs(distance);
            Speed = Math.Abs(speed);
            RptWait = wait;
            if (RelTrgt != 0)
            {
                Enable();
                BeginMotion();
            }
        }

        /// <summary>
        /// Commands an absolute Point to Point motion based on <paramref name="position"/>.
        /// </summary>
        /// <param name="position"> In User Units </param>
        /// <param name="speed"></param>
        public void MoveAbsolute(double position, double speed)
        {
            //Logger.WriteLine($"Starting Move with velocity: {Speed} and distance: {Distance}");
            Stop();
            MotionMode = MotionModeType.PTP;
            RelTrgt = 0;
            AbsTrgt = position;
            Speed = speed;
            Enable();
            BeginMotion();
        }

        /// <summary>
        /// Commands a continous jog motion at the specified <paramref name="direction"/> and <paramref name="speed"/>.
        /// </summary>
        /// <param name="direction"> Positive or Negative </param>
        /// <param name="speed"> In UserUnits </param>
        public void JogVelocity(Directions direction, double speed)
        {
            Stop();
            if (direction == Directions.NEGATIVE)
                Speed = Math.Abs(speed) * -1;
            else if (direction == Directions.POSITIVE)
                Speed = Math.Abs(speed);
            MotionMode = MotionModeType.Jog;
            Enable();
            BeginMotion();
        }

        #endregion
    }
}
