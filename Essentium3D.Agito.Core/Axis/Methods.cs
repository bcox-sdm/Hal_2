using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Domain;
namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        public void StartHome()
        {
            _messenger.SendMessage($"{Id}HomingOn = 1", MessageType.Regular);

        }
        public void CheckHome()
        {
            Task.Run(() =>
            {
                do
                {
                    _messenger.SendMessage(OnCheckHomingStatIsCalled, $"{Id}HomingStat", MessageType.Regular);
                    System.Threading.Thread.Sleep(1000);
                } while (Homing != true);
            });
        }
        public void CheckFault(Action<object, AACommEventArgs> FunctionToDo = null)
        {
            _messenger.SendMessage(OnCheckFaultIsCalled, $"{Id}ConFlt", MessageType.Regular);
        }
        public int CalculateInitialPosition()
        {
            return Convert.ToInt32(Pos * UserUnits);
        }
        public void JogDistance(int distance)
        {
            // TODO: Validate software Limit
            Console.WriteLine($"Starting Move with velocity: {Speed} and distance: {distance}");
            this.MotionMode = MotionModeType.PTP;
            RelTrgt = distance;
            Motor(OnOff.ON);
            Motion();
        }
        public void JogVelocity(Directions direction)
        {

            if (direction == Directions.NEGATIVE && Speed > 0)
                Speed = Speed * -1;
            else if (direction == Directions.POSITIVE && Speed < 0)
                Speed = Speed * -1;

            MotionMode = MotionModeType.Jog;
            Motor(OnOff.ON);
            Motion();
        }
        public void Stop(Action<object, AACommEventArgs> FunctionToDo = null)
        {
            if (FunctionToDo == (null))
                _messenger.SendMessage(OnMotorStopIsCalled, $"{Id}Stop", MessageType.Regular);
            else
                _messenger.SendMessage(FunctionToDo += OnMotorStopIsCalled, $"{Id}Stop", MessageType.Regular);

            while (!Stopped)
            {
                System.Threading.Thread.Sleep(100);
            }
        }
        public void Motor(OnOff state, Action<object, AACommEventArgs> FunctionToDo = null)
        {
            if (FunctionToDo == (null))
                _messenger.SendMessage(OnMotorStatusChanged, $"{Id}MotorOn = {Convert.ToInt32(state)}", MessageType.Regular);
            else
            {
                FunctionToDo += OnMotorStatusChanged;
                _messenger.SendMessage(FunctionToDo, $"{Id}MotorOn = {Convert.ToInt32(state)}", MessageType.Regular);
            }

            while (Status != state)
            {
                System.Threading.Thread.Sleep(100);
            }
        }
        public void Motion()
        {
            _messenger.SendMessage(OnMotionStatCalled, $"{Id}MotionStat", MessageType.Regular);
            _messenger.SendMessage(OnMotionIsCalled, $"{Id}Begin", MessageType.Regular);


        }
        public void Velocity(int velocity)
        {
            if ((velocity >= int.MinValue) && (velocity <= int.MaxValue))
            {
                Speed = velocity;
                while (Speed != velocity)
                {
                    System.Threading.Thread.Sleep(100);
                }
            }
        }
        
    }
}
