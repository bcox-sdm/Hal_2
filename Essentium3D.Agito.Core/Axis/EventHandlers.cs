using AAComm.Services;
using Essentium3D.Agito.Domain;
using System;

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        private void OnCheckUserUnitsIsCalled(object arg1, AACommEventArgs arg2)
        {
            _getingUsrUnits = false;
            if (!arg2.IsError)
                _userUnits = Convert.ToDouble(arg2.MsgReceived) / 65536;
            
        }
        private void OnMotorStatusChanged(object arg1, AACommEventArgs arg2)
        {
            if ((!arg2.IsError) && arg2.MsgReceived == "OK")
                Motor = (MotorStatus)Convert.ToInt32(arg2.MsgSent.Substring(11, 1));
        }
        private void OnMotorStopIsCalled(object arg1, AACommEventArgs arg2)
        {
            if ((!arg2.IsError) && arg2.MsgReceived == "OK") {
                // Console.WriteLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress}, Motor:{Id} Axis:{CNCName}... Stoped");
            }
        }
        private void OnSpeedIsCalled(object arg1, AACommEventArgs arg2)
        {
            if (!arg2.IsError)
            {
                Speed = Convert.ToInt32(arg2.MsgSent.Substring(9, arg2.MsgSent.Length - 9));
            }
        }
        private void OnMotinModeIsCalled(object arg1, AACommEventArgs arg2)
        {
            if (!arg2.IsError)
            {
                MotionMode = (MotionModeType)Convert.ToInt32(arg2.MsgSent.Substring(14, arg2.MsgSent.Length - 14));
            }
            else {
                throw new Exception();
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
        private void OnOperatioModeIsCalled(object arg1, AACommEventArgs arg2)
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

    }
}
