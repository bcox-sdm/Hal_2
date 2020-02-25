using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain.Configuration
{
    public class InitialValuesConfiguration
    {
        public string Units { get; set; }
        
        public Double MaxAcceleration { get; set; }

        public Double MaxDesacceleration { get; set; }

        public Double SpeedPercent { get; set; }

        public Double Jerk { get; set; }

        public int ComputerBufferSize { get; set; }

        public InitialValuesCornerConfiguration Corner { get; set; }

        public List<InitialValuesToolHeadConfiguration> ToolHeads { get; set; }
    }
}
