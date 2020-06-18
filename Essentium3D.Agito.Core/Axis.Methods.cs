using AAComm.Services;
using AAComm.Shared;
using EnumsNET;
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
            //Logger.WriteLine($"Starting Move with velocity: {Speed} and distance: {Distance}");
            SetMotionMode(MotionModeType.PTP);
            RelTrgt = Distance;
            Power(ON_OFF.ON);
            Motion();
        }

        public void JogVelocity(Directions direction)
        {

            if (direction == Directions.NEGATIVE && Speed > 0)
                SetSpeed(Speed * -1);
            else if (direction == Directions.POSITIVE && Speed < 0)
                SetSpeed(Speed * -1);

            SetMotionMode(MotionModeType.Jog);
            Power(ON_OFF.ON);

            Motion();
        }

        public void Motion()
        {
            Messenger.SendMessage(new AACommMessage(OnMotionIsCalled, $"{PortId}Begin", MessageType.Regular));
        }

        public void Power(ON_OFF state)
        {
            Messenger.SendMessage(new AACommMessage(OnMotorStatusChanged, $"{PortId}MotorOn = {Convert.ToInt32(state)}", MessageType.Regular));

            while (Motor != state)
                System.Threading.Thread.Sleep(100);
        }

        public void StartHoming()
        {
            Messenger.SendMessage(new AACommMessage(OnHomingOnIsCalled, $"{PortId}HomingOn = 1", MessageType.Regular));
        }


        public void Stop()
        {
            Messenger.SendMessage(new AACommMessage(OnMotorStopIsCalled, $"{PortId}Stop", MessageType.Regular));
            while (MotionStat != MotionStat.NotInMotion)
                System.Threading.Thread.Sleep(100);
        }

        private void HomingStatus()
        {
            switch (_homingStat)
            {
                case HomingStat.NoHoming:
                    //Logger.WriteLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, HomingStat:{_homingStat}, {((HomingStat)_homingStat).AsString(EnumFormat.Description)}");
                    break;
                case HomingStat.HomingSuccessfully:break;
                case HomingStat.Error1:
                case HomingStat.Error2:
                case HomingStat.Error3:
                case HomingStat.Error4:
                case HomingStat.Error5:
                case HomingStat.Error6:
                case HomingStat.Error7:
                case HomingStat.Error8:
                  //  HomingError(_homingStat);
                    break;
                default:
                    //Logger.WriteLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress }, Motor: {Id}, Axis:{CNCName}, HomingStat:{_homingStat}");
                    break;
            }
        }
        private void MotionStatus()
        {
            StringBuilder sb = new StringBuilder();
            int flags = Convert.ToInt32(_motionStat);
            if (((MotionStat)flags).HasFlag(MotionStat.NotInMotion))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger.IpAddress }, Motor: {PortId}, Axis:{CNCName}, MotionStatus: {MotionStat.NotInMotion}");
            if (((MotionStat)flags).HasFlag(MotionStat.InMotion))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger.IpAddress }, Motor: {PortId}, Axis:{CNCName}, MotionStatus: {MotionStat.InMotion}");
            if (((MotionStat)flags).HasFlag(MotionStat.Waiting))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger.IpAddress }, Motor: {PortId}, Axis:{CNCName}, MotionStatus: {MotionStat.Waiting}");
            if (((MotionStat)flags).HasFlag(MotionStat.InRepetitiveStop))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger.IpAddress }, Motor: {PortId}, Axis:{CNCName}, MotionStatus: {MotionStat.InRepetitiveStop}");
            if (((MotionStat)flags).HasFlag(MotionStat.StopRequested))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger.IpAddress }, Motor: {PortId}, Axis:{CNCName}, MotionStatus: {MotionStat.StopRequested}");
            if (((MotionStat)flags).HasFlag(MotionStat.InAcceleration))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger.IpAddress }, Motor: {PortId}, Axis:{CNCName}, MotionStatus: {MotionStat.InAcceleration}");
            if (((MotionStat)flags).HasFlag(MotionStat.InDeceleration))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger.IpAddress }, Motor: {PortId}, Axis:{CNCName}, MotionStatus: {MotionStat.InDeceleration}");
            if (((MotionStat)flags).HasFlag(MotionStat.WaitingForSmoothingToEnd))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger.IpAddress }, Motor: {PortId}, Axis:{CNCName}, MotionStatus: {MotionStat.WaitingForSmoothingToEnd}");
            if (((MotionStat)flags).HasFlag(MotionStat.InECAM))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger.IpAddress }, Motor: {PortId}, Axis:{CNCName}, MotionStatus: {MotionStat.InECAM}");
            if (((MotionStat)flags).HasFlag(MotionStat.InFIFOStop))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger.IpAddress }, Motor: {PortId}, Axis:{CNCName}, MotionStatus: {MotionStat.InFIFOStop}");
            if (((MotionStat)flags).HasFlag(MotionStat.InWaitForInput))
                sb.AppendLine($"{DateTime.Now}: Controller: {Messenger.IpAddress }, Motor: {PortId}, Axis:{CNCName}, MotionStatus: {MotionStat.InWaitForInput}");

            //Logger.WriteLine(sb.ToString());
        }

        internal void Start()
        {
            Messenger.SendMessage(new AACommMessage(string.Format($"{this.PortIdChar}Begin")));
        }
    

        public void SetMotionMode(MotionModeType mode)
        {
            Stop();
            if (MotionMode != mode)
            {
                Messenger.SendMessage(new AACommMessage(OnMotionModeIsCalled, $"{PortId}MotionMode = {(int)mode}", MessageType.Regular));
            }
        }

        internal void Disable()
        {
            throw new NotImplementedException();
        }

        internal void Enable()
        {
            throw new NotImplementedException();
        }

        public void SetMotorStatus(ON_OFF status) {
            Messenger.SendMessage(new AACommMessage(OnMotorOnIsCalled, $"{PortId}MotorOn = {(int)status}", MessageType.Regular));
        }


        public void SetSpeed(int speed)
        {
            if ((speed > -60000000) && (speed <= 60000000))
            {
                Messenger.SendMessage(new AACommMessage(OnSpeedIsCalled, $"{PortId}Speed = {speed}", MessageType.Regular));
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
