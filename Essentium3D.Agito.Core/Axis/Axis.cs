using System;
using EnumsNET;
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
        private bool _joging;

        public Axis()
        {
            InitializeUserUnits();
        }

        public Axis(char axisId, Messenger messenger)
        {
            InitializeUserUnits();
            this.Messenger = messenger;
            Id = axisId;
            Status = OnOff.OFF;

        }

        public Axis(string propertiesConfigurationFile, char axisId, Messenger messenger)
        {
            InitializeUserUnits();
            Id = axisId;
            PropertiesConfigurationFile = propertiesConfigurationFile;
            this.Messenger = messenger;
            Status = OnOff.OFF;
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
            this.Messenger = messenger;

        }

        public Axis(AxisConfiguration configuration, Messenger messenger)
        {
            InitializeUserUnits();
            SetParameters(configuration);
            this.Messenger = messenger;
        }

        public Axis(AxisConfiguration configuration, Messenger messenger, Messenger cncMessenger)
        {
            InitializeUserUnits();
            SetParameters(configuration);
            this.Messenger = messenger;
            CNCMessenger = cncMessenger; 
        }

        private void InitializeUserUnits()
        {
            UserUnits = new UserUnits(); 
        }

        private void HomingError(HomingStat response)
        {
            var error = $"Error in one Axis during Homing. Routine Homing Status Report: {((HomingStat)response).AsString(EnumFormat.Description)}";
            Console.WriteLine(error);
            throw new Exception(error);
        }
    }
}
