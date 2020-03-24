using AAComm.Services;
using AAComm.Shared;
using EnumsNET;
using Essentium3D.Agito.Core.Errors;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler.Axis;
using System;
using System.Linq;
using System.Text;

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
            //Console.WriteLine($"Starting Move with velocity: {Speed} and distance: {Distance}");
            SetMotionMode(MotionModeType.PTP);
            RelTrgt = Distance;
            Power(MotorStatus.ON);
            Motion();
        }

        public void JogVelocity(Directions direction)
        {

            if (direction == Directions.NEGATIVE && Speed > 0)
                SetSpeed(Speed * -1);
            else if (direction == Directions.POSITIVE && Speed < 0)
                SetSpeed(Speed * -1);

            SetMotionMode(MotionModeType.Jog);
            Power(MotorStatus.ON);

            Motion();
        }

        public void Motion()
        {
            Messenger0.SendMessage(OnMotionIsCalled, $"{Id}Begin", MessageType.Regular);

        }

        public void Power(MotorStatus state)
        {
            Messenger0.SendMessage(OnMotorStatusChanged, $"{Id}MotorOn = {Convert.ToInt32(state)}", MessageType.Regular);

            while (Motor != state)
                System.Threading.Thread.Sleep(100);
        }

        public void StartHome()
        {
            Messenger0.SendMessage(OnHomingOnIsCalled,$"{Id}HomingOn = 1", MessageType.Regular);
        }


        public void Stop()
        {
            Messenger0.SendMessage(OnMotorStopIsCalled, $"{Id}Stop", MessageType.Regular);
            while (MotionStat != MotionStat.NotInMotion)
                System.Threading.Thread.Sleep(100);
        }

        private void HomingStatus()
        {
            switch (_homingStat)
            {
                case HomingStat.NoHoming:
                    //Console.WriteLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, HomingStat:{_homingStat}, {((HomingStat)_homingStat).AsString(EnumFormat.Description)}");
                    break;
                case HomingStat.HomingSuccessfully:
                    //Console.WriteLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, HomingStat:{_homingStat}, {((HomingStat)_homingStat).AsString(EnumFormat.Description)}");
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
                    //Console.WriteLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, HomingStat:{_homingStat}");
                    break;
            }
        }
        private void MotionStatus()
        {
            StringBuilder sb = new StringBuilder();
            int flags = Convert.ToInt32(_motionStat);
            if (((MotionStat)flags).HasFlag(MotionStat.NotInMotion))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, MotionStatus: {MotionStat.NotInMotion}");
            if (((MotionStat)flags).HasFlag(MotionStat.InMotion))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, MotionStatus: {MotionStat.InMotion}");
            if (((MotionStat)flags).HasFlag(MotionStat.Waiting))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, MotionStatus: {MotionStat.Waiting}");
            if (((MotionStat)flags).HasFlag(MotionStat.InRepetitiveStop))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, MotionStatus: {MotionStat.InRepetitiveStop}");
            if (((MotionStat)flags).HasFlag(MotionStat.StopRequested))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, MotionStatus: {MotionStat.StopRequested}");
            if (((MotionStat)flags).HasFlag(MotionStat.InAcceleration))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, MotionStatus: {MotionStat.InAcceleration}");
            if (((MotionStat)flags).HasFlag(MotionStat.InDeceleration))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, MotionStatus: {MotionStat.InDeceleration}");
            if (((MotionStat)flags).HasFlag(MotionStat.WaitingForSmoothingToEnd))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, MotionStatus: {MotionStat.WaitingForSmoothingToEnd}");
            if (((MotionStat)flags).HasFlag(MotionStat.InECAM))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, MotionStatus: {MotionStat.InECAM}");
            if (((MotionStat)flags).HasFlag(MotionStat.InFIFOStop))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, MotionStatus: {MotionStat.InFIFOStop}");
            if (((MotionStat)flags).HasFlag(MotionStat.InWaitForInput))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, MotionStatus: {MotionStat.InWaitForInput}");

            //Console.WriteLine(sb.ToString());
        }
        public void Faults(int error)
        {
            if (error != 0)
            {
                uint errorCode = Convert.ToUInt32(error);
                ErrorListSingleton.Instance.FindErrorByCode(Convert.ToUInt32(error));  //TODO: Not implemented
                //Console.WriteLine($"Error: {errorCode} in Axis: { Id}, {AAAxisFault.Error.FirstOrDefault(x => x.Key == errorCode).Value}");
                throw new AxisException(errorCode);
            }

        }
        public void SetMotionMode(MotionModeType mode)
        {
            Stop();
            if (MotionMode != mode)
            {
                Messenger0.SendMessage(OnMotinModeIsCalled, $"{Id}MotionMode = {(int)mode}", MessageType.Regular);
                while (MotionMode != mode)
                {

                }
                //Console.WriteLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress}, Motor:{Id}, Axis:{CNCName}, MotionMode:{_motorMode}");
            }
        }
        public void SetMotorStatus(MotorStatus status) {
            if (Motor != status)
            {
                Messenger0.SendMessage(OnMotinModeIsCalled, $"{Id}MotorOn = {(int)status}", MessageType.Regular);
                while (Motor != status)
                {

                }
                
            }
        }
        public void SetSpeed(int speed)
        {
            if ((speed > -60000000) && (speed <= 60000000))
            {
                Messenger0.SendMessage(OnSpeedIsCalled, $"{Id}Speed = {speed}", MessageType.Regular);
                while (Speed != speed)
                {

                }
            }
            else {
                throw new Exception($"Invalid number {speed}, MaxValue: {60000000}, MinValue: {-60000000}");
            }

        }
    }
}
