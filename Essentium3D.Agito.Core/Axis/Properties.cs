using AAComm.Shared;
using Essentium3D.Agito.Domain;
using System;
using Essentium3D.Agito.Messaging;

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {


        internal char Id { get; set; }
        public OnOff Status { get; set; }
        internal MotionStat MotionStat { get; }
        public bool Homing { get; internal set; }
        public string Port { get; set; }
        public string CNCName { get; set; }
        public int EmergencyDeceleration { get; set; }
        public int MaxAcceleration { get; set; }
        public int Distance { get; set; }
        public int MaxDeceleration { get; set; }
        public int MaxJerk { get; set; }


        public int Numerator { get; set; }
        public int Denominator { get; set; }
        //TODO: change Port into ControllerPort

        public Messenger CNCMessenger { get; set; }
        public Messenger messenger { get; set; }
        public MotionModeType MotionMode
        {
            get
            { return _motorMode; }
            set
            {
                Stop();
                messenger.SendMessage(OnMotorModeIsCalled, $"{Id}MotionMode = {(int)value}", MessageType.Regular);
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
                    messenger.SendMessage(OnAccelIsCalled, $"{Id}Accel = {(int)value}", MessageType.Regular);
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
                    messenger.SendMessage(OnDecelIsCalled, $"{Id}Decel = {(int)value}", MessageType.Regular);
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
                    messenger.SendMessage(OnUpdateEmrgDecIsCalled, $"{Id}EmrgDec = {(int)value}", MessageType.Regular);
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
                messenger.SendMessage(OnUpdateJerkTypeIsCalled, $"{Id}Jerk = {(int)value}", MessageType.Regular);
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
                Motor(OnOff.OFF);
                messenger.SendMessage(OnOperatioModeIsCalled, $"{Id}OperationMode = {(int)value}", MessageType.Regular);
            }

        }
        internal int Pos
        {
            get
            {
                _getingPos = true;
                messenger.SendMessage(OnPositionIsCalled, $"{Id}Pos", MessageType.Regular);
                while (_getingPos)
                {
                    System.Threading.Thread.Sleep(50);
                }
                return _pos;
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
                this.messenger.SendMessage(OnRelTrgtIsCalled, $"{Id}RelTrgt = {(int)value}", MessageType.Regular);
            }
        }

        public UserUnits UserUnits { get; set; }
        internal double userUnits
        {
            get
            {
                _getingUsrUnits = true;
                messenger.SendMessage(OnCheckUserUnitsIsCalled, $"{Id}UsrUnits", MessageType.Regular);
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
                    messenger.SendMessage(OnUserUnitIsCalled, $"{Id}UsrUnits, {_userUnits}", MessageType.Regular);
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
                messenger.SendMessage(OnSpeedIsCalled, $"{Id}Speed = {(int)value}", MessageType.Regular);
            }
        }
    }
}
