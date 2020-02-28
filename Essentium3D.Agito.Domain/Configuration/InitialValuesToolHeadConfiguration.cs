using System.Collections.Generic;

namespace Essentium3D.Agito.Domain.Configuration
{
    public class InitialValuesToolHeadConfiguration
    {
        public int Id { get; set; }
        public List<InitialConfigurationAxisValue> JumpVelocities { get; set; }

        public List<InitialConfigurationAxisValue> MaxAxisAcceleration { get; set; }
    }
}
