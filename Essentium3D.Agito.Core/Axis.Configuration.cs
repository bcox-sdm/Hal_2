using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.ConfigurationReader;
using System.Xml;
using System;

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        /// <summary>
        /// Configure axis parameters based on <paramref name="configuration"/>
        /// </summary>
        /// <param name="configuration"></param>
        public void SetParameters(AxisConfiguration configuration)
        {
            CNCName = configuration.CNCName;
            PortId = (PortId)((int)(configuration.Port[0] - 'A'));
            MaxAcceleration = configuration.MaxAcceleration;
            MaxDeceleration = configuration.MaxDeceleration;
            EmergencyDeceleration = configuration.EmergencyDeceleration;
            MaxJerk = configuration.MaxJerk;
            UserUnits.Numerator = configuration.UserUnitsNumerator;
            UserUnits.Denominator = configuration.UserUnitsDenominator;
        }
    }
}
