using AAComm.Shared;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Core;
using System;
using AAComm.Services;
using Essentium3D.Agito.Core.Keywords;

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        /// <summary>
        /// Use to configure the Port Id of the Axis
        /// </summary>
        public PortId PortId { get; private set; }

        /// <summary>
        /// Returns Port Id as Char
        /// </summary>
        public char PortIdChar => this.PortId.ToString()[0];

        /// <summary>
        /// Contains all position parameters
        /// </summary>
        public PositionParameters PositionParams { get; private set; }

        /// <summary>
        /// Contains all velocity parameters
        /// </summary>
        public VelocityParameters VelocityParams { get; private set; }

        /// <summary>
        /// Contains all force parameters
        /// </summary>
        public ForceParameters ForceParams { get; private set; }

        /// <summary>
        /// Contains all current parameters
        /// </summary>
        public CurrentParameters CurrentParams { get; private set; }

        /// <summary>
        /// Contains all voltage parameters
        /// </summary>
        public VoltageParameters VoltageParams { get; private set; }

        /// <summary>
        /// Contains all analog parameters
        /// </summary>
        public AnalogParameters AnalogParams { get; private set; }

        /// <summary>
        /// Contains all status parameters
        /// </summary>
        public StatusParameters StatusParams { get; private set; }
        /// <summary>
        /// Contains all motion parameters
        /// </summary>
        public MotionParameters MotionParams { get; private set; }


        private int _speed;

        /// <summary>
        /// Configure the Motion speed for the Axis
        /// </summary>
        public int Speed
        {
            get
            {
                _speed = Messenger.GetParameter<int>("Speed", this.PortIdChar);
                return _speed;
            }
            set
            {
                if (Messenger.SetParameter("Speed", value, this.PortIdChar))
                    _speed = value;
            }
        }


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
