using AAComm.Shared;
using Essentium3D.Agito.Domain;
using System;
using Essentium3D.Agito.Messaging;
using Essentium3D.Agito.ErrorHandler.Axis;
using System.Linq;

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        private HomingStat _homingStat;
        private MotionStat _motionStat;
        private MotionReason _motionReason;
        private CNCMotionStat _cncMotionStat;
        private OperationModeType _operationMode;
        private MotionModeType _motorMode;
        private JerkType _jerkType;
        private int _position;
        private double _userUnits;
        private int _speed;
        private int _emrgDec;
        private int _decel;
        private int _accel;
        private int _relTrgt;
        private bool _getingUsrUnits;
        private OnOff _motorStat;
        private bool _stoping;

        public char Id { get; set; }
        public string Port { get; set; }
        public string CNCName { get; set; }
        public OnOff Status { get; set; }
        public MotionStat MotionStat
        {
            get { return _motionStat; }
            set
            {
                if (_motionStat != value)
                {
                    _motionStat = value;
                    MotionStatus();
                }

            }
        }
        public HomingStat HomingStat
        {
            get { return _homingStat; }
            set
            {
                if (_homingStat != value)
                {
                    _homingStat = value;
                    HomingStatus();
                }

            }
        }



        public int EmergencyDeceleration { get; set; }
        public int MaxAcceleration { get; set; }
        public int Distance { get; set; }
        public int MaxDeceleration { get; set; }
        public int MaxJerk { get; set; }
        public bool Jogging { get; private set; }
        public Messenger Messenger1 { get; set; }
        public Messenger Messenger0 { get; set; }
        public MotionModeType MotionMode
        {
            get
            { return _motorMode; }
            set
            {

                Stop();
                if (_motorMode!=value)
                {
                    Messenger0.SendMessage(OnMotorModeIsCalled, $"{Id}MotionMode = {(int)value}", MessageType.Regular);
                    while (_motorMode != value)
                    {

                    }
                    Console.WriteLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress}, Motor:{Id}, Axis:{CNCName}, MotionMode:{_motorMode}");
                }
                
            }
        }
        public string PropertiesConfigurationFile { get; set; }
        
        internal int Accel
        {
            get
            {
                return _accel;
            }
            set
            {
                if ((value > 0) && (value <= MaxAcceleration))
                    Messenger0.SendMessage(OnAccelIsCalled, $"{Id}Accel = {(int)value}", MessageType.Regular);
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
                if ((value > 0) && (value <= MaxDeceleration))
                    Messenger0.SendMessage(OnDecelIsCalled, $"{Id}Decel = {(int)value}", MessageType.Regular);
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
                if ((value > 0) && (value <= EmergencyDeceleration))
                    Messenger0.SendMessage(OnUpdateEmrgDecIsCalled, $"{Id}EmrgDec = {(int)value}", MessageType.Regular);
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
                Messenger0.SendMessage(OnUpdateJerkTypeIsCalled, $"{Id}Jerk = {(int)value}", MessageType.Regular);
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


        internal OperationModeType OperationMode
        {
            get
            {
                return _operationMode;
            }
            set
            {
                Power(OnOff.OFF);
                Messenger0.SendMessage(OnOperatioModeIsCalled, $"{Id}OperationMode = {(int)value}", MessageType.Regular);
            }

        }
        internal int Position
        {
            get
            {
                return _position;
            }
            set
            {
                if (_position != value)
                {
                    _position = value;
                    Console.WriteLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress}, Motor:{Id}, Axis:{CNCName}, Position:{_position}");
                }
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
                this.Messenger0.SendMessage(OnRelTrgtIsCalled, $"{Id}RelTrgt = {(int)value}", MessageType.Regular);
            }
        }

        public UserUnits UserUnits { get; set; }
        internal double userUnits
        {
            get
            {
                _getingUsrUnits = true;
                Messenger0.SendMessage(OnCheckUserUnitsIsCalled, $"{Id}UsrUnits", MessageType.Regular);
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
                    Messenger0.SendMessage(OnUserUnitIsCalled, $"{Id}UsrUnits, {_userUnits}", MessageType.Regular);
                }
                else
                    throw new FieldAccessException($"User Units assigned to Axis {Id} is out of range: 1>={_userUnits}<=2,147,483,647");
            }
        }

        public int Velocity
        {
            set
            {
                if ((value >= int.MinValue) && (value <= int.MaxValue))
                {
                    Speed = value;
                    while (Speed != value)
                    {
                        System.Threading.Thread.Sleep(100);
                    }
                }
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
                Messenger0.SendMessage(OnSpeedIsCalled, $"{Id}Speed = {(int)value}", MessageType.Regular);
            }
        }
        public OnOff Motor
        {
            get { return _motorStat; }
            set
            {
                if (_motorStat != value)
                {
                    _motorStat = value;
                    Console.WriteLine($"{DateTime.Now}: Controller:{Messenger0.IpAddress}, Motor:{Id}, Axis:{CNCName}, Status:{_motorStat}");
                }
            }
        }
        public MotionReason MotionReason
        {
            get { return _motionReason; }
            set
            {
                if (_motionReason != value)
                {
                    _motionReason = value;
                    //Console.WriteLine($"{DateTime.Now}: Controller:{Messenger0.IpAddress}, Motor:{Id}, Axis:{CNCName}, MotionReason:{_motionReason}");
                }
            }
        }
        public CNCMotionStat CNCMotionStat
        {
            get { return _cncMotionStat; }
            set
            {
                if (_cncMotionStat != value)
                {
                    _cncMotionStat = value;
                    Console.WriteLine($"{DateTime.Now}: Controller:{Messenger0.IpAddress}, Motor:{Id}, Axis:{CNCName}, CNCMotionStat:{_cncMotionStat}");
                }
            }
        }

    }
}
