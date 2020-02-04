using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain.Configuration
{
    public class AxisConfiguration
    {
        public string Port { get; set; }
        public string CNCName { get; set; }
        public int MaxAcceleration { get; set; }

        public int MaxDeceleration { get; set; }

        public int EmergencyDeceleration { get; set; }

        public int MaxJerk { get; set; }

        public UserUnits UserUnits { get; set; }

        public string ArrayType { get; set; }

        public int Index { get; set; }
    }
}
