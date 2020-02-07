using System;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Messaging;

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        /// <summary>
        /// When connecting to the State Machine, make sure this configuration is sent to the controller
        /// </summary>
        //AxisId

        
        private MotionModeType _motorMode;
        private JerkType _jerkType;
        private double _userUnits;
        private OperationModeType _operationMode;
        private int _speed;
        private int _emrgDec;
        private int _decel;
        private int _accel;
        private int _relTrgt;
        private bool _getingPos;
        private int _pos;
        private bool _getingUsrUnits;
        
        public Axis()
        {
            InitializeUserUnits();
        }

        public Axis(char axisId, Messenger messenger)
        {
            InitializeUserUnits();
            this.messenger = messenger;
            Id = axisId;
            Status = OnOff.OFF;
            Homing = false;

        }

        public Axis(string propertiesConfigurationFile, char axisId, Messenger messenger)
        {
            InitializeUserUnits();
            Id = axisId;
            PropertiesConfigurationFile = propertiesConfigurationFile;
            this.messenger = messenger;
            Status = OnOff.OFF;
            Homing = false;
            SetParameters(propertiesConfigurationFile);
        }

        public Axis(string propertiesConfigurationFile)
        {
            InitializeUserUnits();
            PropertiesConfigurationFile = propertiesConfigurationFile;
            SetParameters(propertiesConfigurationFile);
        }

        public Axis(string propertiesConfigurationFile, Messenger messenger)
        {
            InitializeUserUnits();
            PropertiesConfigurationFile = propertiesConfigurationFile;
            SetParameters(propertiesConfigurationFile);
            this.messenger = messenger;

        }

        public Axis(AxisConfiguration configuration, Messenger messenger)
        {
            InitializeUserUnits();
            SetParameters(configuration);
            this.messenger = messenger;
        }

        public Axis(AxisConfiguration configuration, Messenger messenger, Messenger cncMessenger)
        {
            InitializeUserUnits();
            SetParameters(configuration);
            this.messenger = messenger;
            CNCMessenger = cncMessenger; 
        }

        private void InitializeUserUnits()
        {
            UserUnits = new UserUnits(); 
        }

        private void HomingError(HomingStat response)
        {
            Homing = false;
            var error = $"Error in one Axis during Homing. Routine Homing Status Report: {response}";
            Console.WriteLine(error);
            throw new Exception(error);
        }
    }
}
