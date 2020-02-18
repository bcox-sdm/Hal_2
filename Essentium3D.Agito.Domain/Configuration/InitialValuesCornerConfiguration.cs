using Essentium3D.Agito.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain.Configuration
{
    public class InitialValuesCornerConfiguration
    {
        public CornerType Type { get; set; }
        public RadiusMethod RadiusMethod { get; set; }
        public RadiusOnError RadiusOnError { get; set; }

        public int AxisAcceleration { get; set; }
        public int MinimalAngle { get; set; }

        public AxisAccelerationLimitType LimitType { get; set; }
    }
}
