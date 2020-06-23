using AAComm.Services;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler;
using System;

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        /// <summary>
        /// Subscribe to this event to receive notifications when Parameter values are out of limits.
        /// </summary>
        public event EventHandler ParameterLimitsEvent;

        /// <summary>
        /// Event Handler 
        /// </summary>
        /// <param name="args"></param>
        protected virtual void OnParametersLimitsEvent(AgitoWrapperEventArgs args)
        {
            ParameterLimitsEvent?.Invoke(this, args);
        }


        /*

        private void OnCheckUserUnitsIsCalled(object arg1, AACommEventArgs arg2)
        {
            _getingUsrUnits = false;
            if (!arg2.IsError)
                _userUnits = Convert.ToDouble(arg2.MsgReceived) / 65536;
            
        }
        private void OnMotorStatusChanged(object arg1, AACommEventArgs arg2)
        {
            if ((!arg2.IsError) && arg2.MsgReceived == "OK")
                Motor = (ON_OFF)Convert.ToInt32(arg2.MsgSent.Substring(11, 1));
        }
        private void OnMotorStopIsCalled(object arg1, AACommEventArgs arg2)
        {
            if ((!arg2.IsError) && arg2.MsgReceived == "OK") {
                // Logger.WriteLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress}, Motor:{Id} Axis:{CNCName}... Stoped");
            }
        }
        private void OnSpeedIsCalled(object arg1, AACommEventArgs arg2)
        {
            if (!arg2.IsError)
            {
                Speed = Convert.ToInt32(arg2.MsgSent.Substring(9, arg2.MsgSent.Length - 9));
            }
        }
        private void OnMotionModeIsCalled(object arg1, AACommEventArgs arg2)
        {
            if (!arg2.IsError)
            {
                string command = "?MotionMode =";
                int value = 0;
                bool okParse = int.TryParse(arg2.MsgSent.Substring(command.Length, arg2.MsgSent.Length - command.Length), out value);
                if (okParse)
                    MotionMode = (MotionModeType)value;
                else
                    throw new Exception("OnMotorOn Event Parsing Error");
            }
            else
            {
                throw new Exception($"Error on AAcomm Msg: {arg2.MsgSent}");
            }
        }

        private void OnMotorOnIsCalled(object arg1, AACommEventArgs arg2)
        {
            if (!arg2.IsError)
            {
                string command = "?MotorOn =";
                int value = 0;
                bool okParse = int.TryParse(arg2.MsgSent.Substring(command.Length, arg2.MsgSent.Length - command.Length),out value);
                if (okParse)
                    Motor = (ON_OFF)value;
                else
                    throw new Exception("OnMotorOn Event Parsing Error");
            }
            else
            {
                throw new Exception($"Error on AAcomm Msg: {arg2.MsgSent}");
            }
        }
        private void OnUpdateEmrgDecIsCalled(object arg1, AACommEventArgs arg2)
        {
            _emrgDec = Convert.ToInt32(arg2.MsgReceived);
        }
        private void OnUserUnitIsCalled(object arg1, AACommEventArgs arg2)
        {
            _userUnits = (Convert.ToDouble(arg2.MsgReceived) / 65536);
            if (arg2.IsError)
            {
                // TODO
            }
        }
        private void OnDecelIsCalled(object arg1, AACommEventArgs arg2)
        {
            _decel = Convert.ToInt32(arg2.MsgReceived);
        }
        private void OnAccelIsCalled(object arg1, AACommEventArgs arg2)
        {
            _accel = Convert.ToInt32(arg2.MsgReceived);
            if (arg2.IsError)
            {
                // TODO:
            }
        }
        private void OnRelTrgtIsCalled(object arg1, AACommEventArgs arg2)
        {

            if (!arg2.IsError)
            {
                var value = arg2.MsgSent.Substring(11, arg2.MsgSent.Length - 11);
                _relTrgt = Convert.ToInt32(value);
            }
        }
        private void OnOperationModeIsCalled(object arg1, AACommEventArgs arg2)
        {
            _operationMode = (OperationModeType)Convert.ToInt32(arg2.MsgReceived);
            if (arg2.IsError)
            {
                // TODO:
            }
        }
        private void OnUpdateJerkTypeIsCalled(object arg1, AACommEventArgs arg2)
        {
            _jerkType = (JerkType)Convert.ToInt32(arg2.MsgReceived);
            if (arg2.IsError)
            {
                // TODO:
            }

        }
        private void OnMotionIsCalled(object arg1, AACommEventArgs arg2)
        {
            if ((!arg2.IsError) && arg2.MsgReceived == "OK")
            {

            }
            else {
                throw new Exception($"{arg2.MsgReceived}");
            }
        }


        private void OnHomingOnIsCalled(object arg1, AACommEventArgs arg2)
        {
            
        }

    */

    }
}
