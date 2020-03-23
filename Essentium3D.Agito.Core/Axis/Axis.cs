using EnumsNET;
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

        
        

        public Axis()
        {
            InitializeUserUnits();
        }

        public Axis(char axisId, Messenger messenger)
        {
            InitializeUserUnits();
            this.Messenger0 = messenger;
            Id = axisId;
            Status = MotorStatus.OFF;

        }

        public Axis(string propertiesConfigurationFile, char axisId, Messenger messenger)
        {
            InitializeUserUnits();
            Id = axisId;
            PropertiesConfigurationFile = propertiesConfigurationFile;
            this.Messenger0 = messenger;
            Status = MotorStatus.OFF;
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
            this.Messenger0 = messenger;

        }

        public Axis(AxisConfiguration configuration, Messenger messenger)
        {
            InitializeUserUnits();
            SetParameters(configuration);
            this.Messenger0 = messenger;
        }

        public Axis(AxisConfiguration configuration, Messenger messenger, Messenger cncMessenger)
        {
            InitializeUserUnits();
            SetParameters(configuration);
            this.Messenger0 = messenger;
            Messenger1 = cncMessenger; 
        }

        private void InitializeUserUnits()
        {
            UserUnits = new UserUnits(); 
        }

        private void HomingError(HomingStat response)
        {
            var error = $"Error in one Axis during Homing. Routine Homing Status Report: {((HomingStat)response).AsString(EnumFormat.Description)}";
            // Console.WriteLine(error);
            throw new Exception(error);
        }
    }
}
