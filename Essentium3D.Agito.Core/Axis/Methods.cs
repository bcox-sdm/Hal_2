using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Core.Errors;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler.Axis;

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {


        public int CalculateInitialPosition()
        {
            return Convert.ToInt32(Position * userUnits);
        }

        public void JogDistance()
        {
            Console.WriteLine($"Starting Move with velocity: {Speed} and distance: {Distance}");
            this.MotionMode = MotionModeType.PTP;
            RelTrgt = Distance;
            Power(OnOff.ON);
            _joging = true;
            Motion();

        }

        public void JogVelocity(Directions direction)
        {

            if (direction == Directions.NEGATIVE && Speed > 0)
                Speed = Speed * -1;
            else if (direction == Directions.POSITIVE && Speed < 0)
                Speed = Speed * -1;

            MotionMode = MotionModeType.Jog;
            Power(OnOff.ON);
            _joging = true;
            Motion();
        }

        public void Motion()
        {
            Messenger.SendMessage(OnMotionIsCalled, $"{Id}Begin", MessageType.Regular);

        }

        public void Power(OnOff state, Action<object, AACommEventArgs> FunctionToDo = null)
        {
            if (FunctionToDo == (null))
                Messenger.SendMessage($"{Id}MotorOn = {Convert.ToInt32(state)}", MessageType.Regular);
            else
                Messenger.SendMessage(FunctionToDo, $"{Id}MotorOn = {Convert.ToInt32(state)}", MessageType.Regular);


            while (Motor != state)
                System.Threading.Thread.Sleep(100);
        }

        public void StartHome()
        {
            Messenger.SendMessage($"{Id}HomingOn = 1", MessageType.Regular);

        }
        public void Stop(Action<object, AACommEventArgs> FunctionToDo = null)
        {
            if (FunctionToDo == (null))
                Messenger.SendMessage(OnMotorStopIsCalled, $"{Id}Stop", MessageType.Regular);
            else
                Messenger.SendMessage(FunctionToDo += OnMotorStopIsCalled, $"{Id}Stop", MessageType.Regular);

            while (!Stopped)
            {
                System.Threading.Thread.Sleep(100);
            }
        }

        private void HomingStatus()
        {
            switch (_homingStat)
            {
                case HomingStat.NoHoming:
                    //Console.WriteLine($"No homing was done after power on or reset on {Messenger.IpAddress}-{Id}");
                    break;
                case HomingStat.HomingSuccessfully:
                    //Console.WriteLine($"Homing Successfully on {Messenger.IpAddress}-{Id}");
                    break;
                case HomingStat.Error1:
                    HomingError(_homingStat);
                    break;
                case HomingStat.Error2:
                    HomingError(_homingStat);
                    break;
                case HomingStat.Error3:
                    HomingError(_homingStat);
                    break;
                case HomingStat.Error4:
                    HomingError(_homingStat);
                    break;
                case HomingStat.Error5:
                    HomingError(_homingStat);
                    break;
                case HomingStat.Error6:
                    HomingError(_homingStat);
                    break;
                case HomingStat.Error7:
                    HomingError(_homingStat);
                    break;
                case HomingStat.Error8:
                    HomingError(_homingStat);
                    break;
                default:
                    Console.WriteLine($"Controller: {Messenger.IpAddress} Motor:{Id}, Homing is in process. currently processed step in the homing process :{_homingStat}");
                    break;
            }
        }
        private void MotionStatus()
        {
            StringBuilder sb = new StringBuilder();
            int flags = Convert.ToInt32(_motionStat);
            if (((MotionStat)flags).HasFlag(MotionStat.NotInMotion))
            {
                sb.AppendLine($"Motor: {Id}, Controller: {Messenger.IpAddress } \n MotionStatus: {MotionStat.NotInMotion}");
                //if (_joging)
                //{
                //    _joging = false;
                //}
            }
            if (((MotionStat)flags).HasFlag(MotionStat.InMotion))
                sb.AppendLine($"Motor: {Id}, Controller: {Messenger.IpAddress } \n MotionStatus: {MotionStat.InMotion}");
            if (((MotionStat)flags).HasFlag(MotionStat.Waiting))
                sb.AppendLine($"Motor: {Id}, Controller: {Messenger.IpAddress } \n MotionStatus: {MotionStat.Waiting}");
            if (((MotionStat)flags).HasFlag(MotionStat.InRepetitiveStop))
                sb.AppendLine($"Motor: {Id}, Controller: {Messenger.IpAddress } \n MotionStatus: {MotionStat.InRepetitiveStop}");
            if (((MotionStat)flags).HasFlag(MotionStat.StopRequested))
                sb.AppendLine($"Motor: {Id}, Controller: {Messenger.IpAddress } \n MotionStatus: {MotionStat.StopRequested}");
            if (((MotionStat)flags).HasFlag(MotionStat.InAcceleration))
                sb.AppendLine($"Motor: {Id}, Controller: {Messenger.IpAddress } \n MotionStatus: {MotionStat.InAcceleration}");
            if (((MotionStat)flags).HasFlag(MotionStat.InDeceleration))
                sb.AppendLine($"Motor: {Id}, Controller: {Messenger.IpAddress } \n MotionStatus: {MotionStat.InDeceleration}");
            if (((MotionStat)flags).HasFlag(MotionStat.WaitingForSmoothingToEnd))
                sb.AppendLine($"Motor: {Id}, Controller: {Messenger.IpAddress } \n MotionStatus: {MotionStat.WaitingForSmoothingToEnd}");
            if (((MotionStat)flags).HasFlag(MotionStat.InECAM))
                sb.AppendLine($"Motor: {Id}, Controller: {Messenger.IpAddress } \n MotionStatus: {MotionStat.InECAM}");
            if (((MotionStat)flags).HasFlag(MotionStat.InFIFOStop))
                sb.AppendLine($"Motor: {Id}, Controller: {Messenger.IpAddress } \n MotionStatus: {MotionStat.InFIFOStop}");
            if (((MotionStat)flags).HasFlag(MotionStat.InWaitForInput))
                sb.AppendLine($"Motor: {Id}, Controller: {Messenger.IpAddress } \n MotionStatus: {MotionStat.InWaitForInput}");

            Console.WriteLine(sb.ToString());
        }
        public void Faults(int error)
        {
            if (error != 0)
            {
                uint errorCode = Convert.ToUInt32(error);
                ErrorListSingleton.Instance.FindErrorByCode(Convert.ToUInt32(error));
                Console.WriteLine($"Error: {errorCode} in Axis: { Id}, {AAAxisFault.Error.FirstOrDefault(x => x.Key == errorCode).Value}");
                throw new AAAxisException(errorCode);
            }

        }
    }
}
