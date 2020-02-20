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
        private int _cncMotionStat;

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
        public bool Jogging { get { return _joging; } }

        public int Numerator { get; set; }
        public int Denominator { get; set; }
        //TODO: change Port into ControllerPort

        public Messenger CNCMessenger { get; set; }
        public Messenger Messenger { get; set; }
        public MotionModeType MotionMode
        {
            get
            { return _motorMode; }
            set
            {
                Stop();
                Messenger.SendMessage(OnMotorModeIsCalled, $"{Id}MotionMode = {(int)value}", MessageType.Regular);
            }
        }
        public string PropertiesConfigurationFile { get; set; }
        public bool Stopped { get; private set; }
        internal int Accel
        {
            get
            {
                return _accel;
            }
            set
            {
                if ((value > 0) && (value <= MaxAcceleration))
                    Messenger.SendMessage(OnAccelIsCalled, $"{Id}Accel = {(int)value}", MessageType.Regular);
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
                    Messenger.SendMessage(OnDecelIsCalled, $"{Id}Decel = {(int)value}", MessageType.Regular);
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
                    Messenger.SendMessage(OnUpdateEmrgDecIsCalled, $"{Id}EmrgDec = {(int)value}", MessageType.Regular);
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
                Messenger.SendMessage(OnUpdateJerkTypeIsCalled, $"{Id}Jerk = {(int)value}", MessageType.Regular);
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
                Messenger.SendMessage(OnOperatioModeIsCalled, $"{Id}OperationMode = {(int)value}", MessageType.Regular);
            }

        }
        internal int Position { set; get; }

        internal int RelTrgt
        {
            get
            {
                return _relTrgt;
            }
            set
            {
                this.Messenger.SendMessage(OnRelTrgtIsCalled, $"{Id}RelTrgt = {(int)value}", MessageType.Regular);
            }
        }

        public UserUnits UserUnits { get; set; }
        internal double userUnits
        {
            get
            {
                _getingUsrUnits = true;
                Messenger.SendMessage(OnCheckUserUnitsIsCalled, $"{Id}UsrUnits", MessageType.Regular);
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
                    Messenger.SendMessage(OnUserUnitIsCalled, $"{Id}UsrUnits, {_userUnits}", MessageType.Regular);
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
                Messenger.SendMessage(OnSpeedIsCalled, $"{Id}Speed = {(int)value}", MessageType.Regular);
            }
        }

        public OnOff Motor { get; set; }
        public MotionReason MotionReason
        {
            get { return _motionReason; }
            set
            {
                if (_motionReason != value)
                {
                    _motionReason = value;
                    Console.WriteLine($"{Messenger.IpAddress}: {Id }, New MotionReason: { _motionReason }");
                }
            }
        }
        public int CNCMotionStat
        {
            get { return _cncMotionStat; }
            set
            {
                value &= 0x1;
                if (_cncMotionStat != value)
                {
                    _cncMotionStat = value;
                    //return inMotion == 1 ? true : false;
                    Console.WriteLine($"{DateTime.Now} - Controller: {Messenger.IpAddress}, Motor: {Id } MotionStatus:{_cncMotionStat}");
                }
            }
        }

    }
}
