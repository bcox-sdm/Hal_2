using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Messaging;

using System;

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        /// <summary>
        /// When connecting to the State Machine, make sure this configuration is sent to the controller
        /// </summary>
        //AxisId

        public Messenger messenger { get; set; }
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

        public string PropertiesConfigurationFile { get; set; }
        public Axis()
        {

        }

        public Axis(char axisId, Messenger messenger)
        {
            this.messenger = messenger;
            Id = axisId;
            Status = OnOff.OFF;
            Homing = false;

        }

        public Axis(string propertiesConfigurationFile, char axisId, Messenger messenger)
        {
            Id = axisId;
            PropertiesConfigurationFile = propertiesConfigurationFile;
            this.messenger = messenger;
            Status = OnOff.OFF;
            Homing = false;
            SetParameters(propertiesConfigurationFile);
        }

        public Axis(string propertiesConfigurationFile)
        {
            PropertiesConfigurationFile = propertiesConfigurationFile;
            SetParameters(propertiesConfigurationFile);

        }

        public Axis(string propertiesConfigurationFile, Messenger messenger)
        {
            PropertiesConfigurationFile = propertiesConfigurationFile;
            SetParameters(propertiesConfigurationFile);
            this.messenger = messenger;

        }

        public Axis(AxisConfiguration configuration, Messenger messenger)
        {
            SetParameters(configuration);
            this.messenger = messenger;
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
