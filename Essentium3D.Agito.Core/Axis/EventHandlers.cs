using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AAComm.Services;
using AAComm.Shared;
using Essentium3D.HAL.Builder.Enum;
using Essentium3D.Agito.Messaging;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler.Axis;
namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        private void OnCheckUserUnitsIsCalled(object arg1, AACommEventArgs arg2)
        {
            _getingUsrUnits = false;
            if (!arg2.IsError)
            {
                _userUnits = Convert.ToDouble(arg2.MsgReceived) / 65536;
            }
        }
        private void OnMotionIsCalled(object arg1, AACommEventArgs arg2)
        {
            if ((!arg2.IsError) && arg2.MsgReceived == "OK")
            {
                Task.Run(() =>
                {

                    do
                    {
                        _messenger.SendMessage(OnMotionStatCalled, $"{Id}MotionStat", MessageType.Regular);
                        System.Threading.Thread.Sleep(100);

                    } while (MotionStat != MotionStat.NotInMotion);
                    Console.WriteLine($"Motor: {Id}, MotionStatus: {MotionStat}"); ;
                });

            }
        }
        private void OnMotionStatCalled(object arg1, AACommEventArgs arg2)
        {
            if ((!arg2.IsError))
            {
                StringBuilder sb = new StringBuilder();
                int response = Convert.ToInt32(arg2.MsgReceived);
                System.Collections.BitArray ba = new System.Collections.BitArray(new int[] { response });

                for (int i = 0; i < ba.Count; i++)
                {
                    if (ba[i])
                        sb.AppendLine($"Motor: {Id}, MotionStatus: {(MotionStat)Convert.ToInt16(Math.Pow(2, i))}");
                }

                Console.WriteLine(sb.ToString());
            }
        }
        private void OnMotorStatusChanged(object arg1, AACommEventArgs arg2)
        {
            if ((!arg2.IsError) && arg2.MsgReceived == "OK")
            {
                var status = arg2.MsgSent.Substring(11, 1);
                Status = (OnOff)Convert.ToInt32(status);
                Console.WriteLine($"Motor: {Id} with Status : {(OnOff)Convert.ToInt32(status)}");
            }
        }
        private void OnMotorStopIsCalled(object arg1, AACommEventArgs arg2)
        {
            if ((!arg2.IsError) && arg2.MsgReceived == "OK")
            {
                Stopped = true;
                Console.WriteLine($"Motor: {Id} Stopped: {Stopped}");

            }
        }
        private void OnSpeedIsCalled(object arg1, AACommEventArgs arg2)
        {
            if (!arg2.IsError)
            {
                _speed = Convert.ToInt32(arg2.MsgSent.Substring(9, arg2.MsgSent.Length - 9));
            }
        }
        private void OnCheckHomingStatIsCalled(object arg1, AACommEventArgs arg2)
        {

            if (!arg2.IsError)
            {
                var response = (HomingStat)Convert.ToInt32(arg2.MsgReceived);
                switch (response)
                {
                    case HomingStat.NoHoming:
                        Homing = false;
                        Console.WriteLine($"No homing was done after power on or reset on {_messenger.IpAddress}-{Id}");
                        break;
                    case HomingStat.HomingSuccessfully:
                        Homing = true;
                        Console.WriteLine($"Homing Successfully on {_messenger.IpAddress}-{Id}");
                        break;
                    case HomingStat.Error1:
                        HomingError(response);
                        break;
                    case HomingStat.Error2:
                        HomingError(response);
                        break;
                    case HomingStat.Error3:
                        HomingError(response);
                        break;
                    case HomingStat.Error4:
                        HomingError(response);
                        break;
                    case HomingStat.Error5:
                        HomingError(response);
                        break;
                    case HomingStat.Error6:
                        HomingError(response);
                        break;
                    case HomingStat.Error7:
                        HomingError(response);
                        break;
                    case HomingStat.Error8:
                        HomingError(response);
                        break;
                    default:
                        Console.WriteLine($"Homing %{response} on {_messenger.IpAddress}-{Id}");
                        break;
                }
            }
        }
        private void OnMotorModeIsCalled(object arg1, AACommEventArgs arg2)
        {
            if (!arg2.IsError)
            {
                var response = arg2.MsgSent.Substring(14, arg2.MsgSent.Length - 14);
                _motorMode = (MotionModeType)Convert.ToInt32(response);
            }
            else
            {

            }
        }
        private void OnCheckFaultIsCalled(object arg1, AACommEventArgs arg2)
        {
            if (!arg2.IsError)
            {
                uint errorCode = Convert.ToUInt32(arg2.MsgReceived);
                if (errorCode != 0)
                {
                    Console.WriteLine($"Error: {errorCode} in Axis: { Id}, {AAAxisFault.Error.FirstOrDefault(x => x.Key == errorCode).Value}");
                    throw new AAAxisException(errorCode);
                }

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
        private void OnPositionIsCalled(object arg1, AACommEventArgs arg2)
        {
            _getingPos = false;
            if (!arg2.IsError)
            {
                _pos = Convert.ToInt32(arg2.MsgReceived);
            }

        }
        
    }
}
