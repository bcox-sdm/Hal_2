using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.ConfigurationReader;
using System.Xml;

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
            Port = configuration.Port;
            CNCName = configuration.CNCName;
            Id = Port[0];
            MaxAcceleration = configuration.MaxAcceleration;
            MaxDeceleration = configuration.MaxDeceleration;
            EmergencyDeceleration = configuration.EmergencyDeceleration;
            MaxJerk = configuration.MaxJerk;
            UserUnits.Numerator = configuration.UserUnitsNumerator;
            UserUnits.Denominator = configuration.UserUnitsDenominator;
        }
    }
}
