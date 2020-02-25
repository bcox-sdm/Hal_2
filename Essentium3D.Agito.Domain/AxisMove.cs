using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    public class AxisMove
    {
        public CNCAxisId Axis { get; set; }

        public int TargetPosition { get; set; }

        public int MaxAcceleration { get; set; }

    }
}
