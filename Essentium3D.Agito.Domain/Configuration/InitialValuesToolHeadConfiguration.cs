using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain.Configuration
{
    public class InitialValuesToolHeadConfiguration
    {
        public int Id { get; set; }
        public List<InitialConfigurationAxisValue> JumpVelocities { get; set; }

        public List<InitialConfigurationAxisValue> MaxAxisAcceleration { get; set; }
    }
}
