using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;

namespace Essentium3d.Agito.Segments.Simulators
{
    internal class CNCStatus
    {
        
        //public static readonly CNCStatus Instance = new CNCStatus();

        private CNCStatus()//ToolHead toolhead)
        {
            //TODO Method to Load Defaults Values from XML CNCInitConfig.xml
            // Tool Configuration
            // Can't add ToolHead due problem with Circular Reference
            //ToolHead = toolHead;  
            ToolId = 0; // 0 -> ToolHead/ToolId
        }
        #region Properties
        //public DistanceUnits Units { get; set; }
        public int ToolId { get; set; }
        //public ToolHead ToolHead { get; set; }

        //TODO Corner

        #endregion
    }

}
