using AAComm.Shared;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Core;
using System;
using AAComm.Services;

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {

        #region AllStat data

        #endregion
        private HomingStat _homingStat;
        private MotionStat _motionStat;
        private MotionReason _motionReason;
        private CNCMotionStat _cncMotionStat;
        private OperationModeType _operationMode;
        private JerkType _jerkType;
        private int _position;
        private double _userUnits;
        private int _emrgDec;
        private int _decel;
        private int _accel;
        private int _relTrgt;
        private bool _getingUsrUnits;
        private ON_OFF _motorStat;


        public int EmergencyDeceleration { get; set; }
        public int MaxAcceleration { get; set; }
        public int Distance { get; set; }
        public int MaxDeceleration { get; set; }
        public int MaxJerk { get; set; }
        public Messenger Messenger { get; set; }
        public MotionModeType MotionMode { get; set; }
        public string PropertiesConfigurationFile { get; set; }
        public PortId PortId { get; set; }
        public string CNCName { get; set; }
        public ON_OFF Status { get; set; }


        public MessageData testData { get; set; }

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
        //public Error MotorFault { get; set; }

        internal int Accel
        {
            get
            {
                return _accel;
            }
            set
            {
                if ((value > 0) && (value <= MaxAcceleration))
                    Messenger.SendMessage(new AACommMessage(OnAccelIsCalled, $"{PortId}Accel = {(int)value}", MessageType.Regular));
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
                    Messenger.SendMessage(new AACommMessage(OnDecelIsCalled, $"{PortId}Decel = {(int)value}", MessageType.Regular));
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
                    Messenger.SendMessage(new AACommMessage(OnUpdateEmrgDecIsCalled, $"{PortId}EmrgDec = {(int)value}", MessageType.Regular));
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
                Messenger.SendMessage(new AACommMessage(OnUpdateJerkTypeIsCalled, $"{PortId}Jerk = {(int)value}", MessageType.Regular));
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
                SetSpeed(value.speed);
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
                Power(ON_OFF.OFF);
                Messenger.SendMessage(new AACommMessage(OnOperationModeIsCalled, $"{PortId}OperationMode = {(int)value}", MessageType.Regular));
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
                    // Logger.WriteLine($"{DateTime.Now}: Controller: {Messenger0.IpAddress}, Motor:{Id}, Axis:{CNCName}, Position:{_position}");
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
                this.Messenger.SendMessage(new AACommMessage(OnRelTrgtIsCalled, $"{PortId}RelTrgt = {(int)value}", MessageType.Regular));
            }
        }

        public UserUnits UserUnits { get; set; }
        internal double userUnits
        {
            get
            {
                MessageData message = new MessageData();
                _getingUsrUnits = true;
                Messenger.SendMessage(new AACommMessage(OnCheckUserUnitsIsCalled, $"{PortId}UsrUnits", MessageType.Regular));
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
                    Messenger.SendMessage(new AACommMessage(OnUserUnitIsCalled, $"{PortId}UsrUnits, {_userUnits}", MessageType.Regular));
                }
                else
                    throw new FieldAccessException($"User Units assigned to Axis {PortId} is out of range: 1>={_userUnits}<=2,147,483,647");
            }
        }
        private int Speed { get; set; }

        public ON_OFF Motor
        {
            get { return _motorStat; }
            set
            {
                if (_motorStat != value)
                {
                    _motorStat = value;
                    //Logger.WriteLine($"{DateTime.Now}: Controller:{Messenger0.IpAddress}, Motor:{Id}, Axis:{CNCName}, Status:{_motorStat}");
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
                    //Logger.WriteLine($"{DateTime.Now}: Controller:{Messenger0.IpAddress}, Motor:{Id}, Axis:{CNCName}, MotionReason:{_motionReason}");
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
                    //Logger.WriteLine($"{DateTime.Now}: Controller:{Messenger0.IpAddress}, Motor:{Id}, Axis:{CNCName}, CNCMotionStat:{_cncMotionStat}");
                }
            }
        }

    }
}
