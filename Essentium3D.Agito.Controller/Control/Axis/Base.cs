using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler.Axis;
using Essentium3D.Agito.Wrapper.Control;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Wrapper.Axis
{
    public class Base
    {
        private Messenger _messenger;
        private MotionModeType _motorMode;
        private JerkType _jerkType;
        private double _userUnits;
        private OperationModeType _operationMode;
        private int _speed;
        private int _emrgDec;
        private int _decel;
        private int _accel;
        private int _relTrgt;
        private MotionStat _motionStat;
        private bool _getingPos;
        private int _pos;
        private bool _getingUsrUnits;

        internal Base(char axisId, Messenger messenger)
        {
            _messenger = messenger;
            Id = axisId;
            Status = OnOff.OFF;
            Homing = false;

        }

        #region Properties
        public string FullId { get; set; }
        internal char Id { get; }
        internal OnOff Status { get; set; }
        internal MotionStat MotionStat { get { return _motionStat; } }
        public bool Homing { get; internal set; }
        internal MotionModeType MotionMode
        {
            get
            { return _motorMode; }
            set
            {
                Stop();
                _messenger.SendMessage(OnMotorModeIsCalled, $"{Id}MotionMode = {(int)value}", MessageType.Regular);
            }
        }
        internal MotionParamsType MotionParameters
        {
            get
            {
                MotionParamsType motionParams;
                motionParams.accel = Accel;
                motionParams.decel = Decel;
                motionParams.emrgDecel = EmrgDec;
                motionParams.speed = Speed;
                motionParams.jerk = Jerk;
                return motionParams;
            }
            set
            {
                Accel = value.accel;
                Decel = value.decel;
                EmrgDec = value.emrgDecel;
                Speed = value.speed;
                Jerk = value.jerk;
            }
        }
        internal JerkType Jerk
        {
            get
            {
                return _jerkType;
            }
            set
            {
                _messenger.SendMessage(OnUpdateJerkTypeIsCalled, $"{Id}Jerk = {(int)value}", MessageType.Regular);
            }
        }
        internal OperationModeType OperationMode
        {
            get
            {
                return _operationMode;
            }
            set
            {
                Motor(OnOff.OFF);
                _messenger.SendMessage(OnOperatioModeIsCalled, $"{Id}OperationMode = {(int)value}", MessageType.Regular);
            }

        }
        private int Speed
        {
            get
            {
                return _speed;
            }
            set
            {
                _messenger.SendMessage(OnSpeedIsCalled, $"{Id}Speed = {(int)value}", MessageType.Regular);
            }
        }
        internal int RelTrgt
        {
            get
            {
                return _relTrgt;
            }
            set
            {
                this._messenger.SendMessage(OnRelTrgtIsCalled, $"{Id}RelTrgt = {(int)value}", MessageType.Regular);
            }
        }
        internal int Pos
        {
            get
            {
                _getingPos = true;
                _messenger.SendMessage(OnPositionIsCalled, $"{Id}Pos", MessageType.Regular);
                while (_getingPos)
                {
                    System.Threading.Thread.Sleep(50);
                }
                return _pos;
            }
        }



        internal int Accel
        {
            get
            {
                return _accel;
            }
            set
            {
                if ((value > 0) && (value <= int.MaxValue))
                    _messenger.SendMessage(OnAccelIsCalled, $"{Id}Accel = {(int)value}", MessageType.Regular);
            }

        }
        internal int Decel
        {
            get
            {
                return _decel;
            }
            set
            {
                if ((value > 0) && (value <= int.MaxValue))
                    _messenger.SendMessage(OnDecelIsCalled, $"{Id}Decel = {(int)value}", MessageType.Regular);
            }
        }
        internal int EmrgDec
        {
            get
            {
                return _emrgDec;
            }
            set
            {
                if ((value > 0) && (value <= int.MaxValue))
                    _messenger.SendMessage(OnUpdateEmrgDecIsCalled, $"{Id}EmrgDec = {(int)value}", MessageType.Regular);
            }
        }
        internal double UserUnits
        {
            get
            {
                _getingUsrUnits = true;
                _messenger.SendMessage(OnCheckUserUnitsIsCalled, $"{Id}UsrUnits", MessageType.Regular);
                while (_getingUsrUnits)
                {
                    System.Threading.Thread.Sleep(50);
                }
                return _userUnits;
            }
            set
            {
                int _userUnits = (int)(value * 65536);
                if ((_userUnits >= 1) && (_userUnits <= 2147483647))
                {
                    _messenger.SendMessage(OnUserUnitIsCalled, $"{Id}UsrUnits, {_userUnits}", MessageType.Regular);
                }
                else
                    throw new FieldAccessException($"User Units assigned to Axis {Id} is out of range: 1>={_userUnits}<=2,147,483,647");
            }
        }
        public bool Stoped { get; private set; }
        #endregion

        #region Functions
        internal void StartHome()
        {
            _messenger.SendMessage($"{Id}HomingOn = 1", MessageType.Regular);

        }
        internal void CheckHome()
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
        internal void CheckFault(Action<object, AACommEventArgs> FunctionToDo = null)
        {
            _messenger.SendMessage(OnCheckFaultIsCalled, $"{Id}ConFlt", MessageType.Regular);
        }

        internal int CalculateInitialPosition()
        {
            return Convert.ToInt32(Pos * UserUnits);
        }
        internal void JogDistance(int distance)
        {
            // TODO: Validate software Limit
            Console.WriteLine($"Starting Move with velocity: {Speed} and distance: {distance}");
            this.MotionMode = MotionModeType.PTP;
            RelTrgt = distance;
            Motor(OnOff.ON);
            Motion();
        }
        internal void JogVelocity(Directions direction)
        {

            if (direction == Directions.NEGATIVE && Speed > 0)
                Speed = Speed * -1;
            else if (direction == Directions.POSITIVE && Speed < 0)
                Speed = Speed * -1;

            MotionMode = MotionModeType.Jog;
            Motor(OnOff.ON);
            Motion();
        }
        internal void Stop(Action<object, AACommEventArgs> FunctionToDo = null)
        {
            if (FunctionToDo == (null))
                _messenger.SendMessage(OnMotorStopIsCalled, $"{Id}Stop", MessageType.Regular);
            else
                _messenger.SendMessage(FunctionToDo += OnMotorStopIsCalled, $"{Id}Stop", MessageType.Regular);

            while (!Stoped)
            {
                System.Threading.Thread.Sleep(100);
            }
        }
        internal void Motor(OnOff state, Action<object, AACommEventArgs> FunctionToDo = null)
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
        internal void Motion()
        {
            _messenger.SendMessage(OnMotionStatCalled, $"{Id}MotionStat", MessageType.Regular);
            _messenger.SendMessage(OnMotionIsCalled, $"{Id}Begin", MessageType.Regular);


        }
        internal void Velocity(int velocity)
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
        #endregion

        #region Call Back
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

                    } while (_motionStat != MotionStat.NotInMotion);
                    Console.WriteLine($"Motor: {Id}, MotionStatus: {_motionStat}"); ;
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
                Stoped = true;
                Console.WriteLine($"Motor: {Id} stoped: {Stoped}");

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
        #endregion

        private void HomingError(HomingStat response)
        {
            Homing = false;
            var error = $"Error in one Axis during Homing. Routine Homing Status Report: {response}";
            Console.WriteLine(error);
            throw new Exception(error);
        }
    }
}
