using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IMachineCalibration
    {
        void CalibrateMaxLimit(int axis = -1);
    }
}
