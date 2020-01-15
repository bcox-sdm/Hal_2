using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;

namespace Essentium3d.Agito.Segments.Simulators
{
    class CNCStatus
    {
        
        public static readonly CNCStatus Instance = new CNCStatus();

        public void Display()
        {
            Console.WriteLine(true);
        }
        CNCStatus() { }

        #region Properties
        //public DistanceUnits Units { get; set; }
        public bool isRelativeXY { get; set; }
        
        public bool isAbsoluteXY { get; set; }
        public bool isRelativeE { get; set; }
        public bool isAbsoluteE { get; set; }
        #endregion
    }

}
