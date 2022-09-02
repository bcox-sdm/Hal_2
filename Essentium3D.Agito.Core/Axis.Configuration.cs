using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using System.Xml;
using System;

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        /// <summary>
        /// Only put parameters in here that do not directly write to the controller, because it is called before connection. 
        /// Configure axis parameters based on <paramref name="configuration"/>
        /// </summary>
        /// <param name="configuration"></param>
        public void SetParameters(AxisConfiguration configuration)
        {
            UserUnits.Numerator = configuration.UserUnitsNumerator;
            UserUnits.Denominator = configuration.UserUnitsDenominator;
            CNCName = configuration.CNCName;
            PortId = (PortId)((int)(configuration.Port[0] - 'A'));
            JumpVelocity = configuration.JumpVelocity;
        }

        /// <summary>
        /// Put parameters in here that write to the controller, because it is called aafter connection. 
        /// Configure axis parameters based on <paramref name="configuration"/>
        /// </summary>
        /// <param name="configuration"></param>
        public void DownloadParameters(AxisConfiguration configuration)
        {
            MaxPositionLimit = configuration.MaxPositionLimit;
            MinPositionLimit = configuration.MinPositionLimit;
            UserUnits.Numerator = configuration.UserUnitsNumerator;
            UserUnits.Denominator = configuration.UserUnitsDenominator;
            MaxAcceleration = configuration.MaxAcceleration;
            Acceleration = configuration.MaxAcceleration;
            Deceleration = configuration.MaxDeceleration;
            EmergencyDeceleration = configuration.EmergencyDeceleration;
            MaxJerk = configuration.MaxJerk;
            if(PortId.D != (PortId)((int)(configuration.Port[0] - 'A')))
            {
                Jerk = JerkType.us1952;
            }
            InTargetTol = configuration.InTargetTol;
            InTargetTime = configuration.InTargetTime;
        }
    }
}
