using Essentium3D.Hse.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Hse.Interfaces.Features
{
    /// <summary>
    /// 
    /// </summary>
    public interface IMapCalibration: ICalibrate
    {
        /// <summary>
        /// Enables or disables topo
        /// </summary>
        TopoState TopoEnable { get; set; }
        /// <summary>
        /// Read/Writes regitister for user Z offset, such as thicker/thinner. 
        /// Note: On Agito, Error Map should be enabled
        /// </summary>
        double DynamicZOffset { get; set; }
        /// <summary>
        /// Set the topo disipation distance.
        /// </summary>
        double TopoDisipationDistance { get; set; }

    }
}
