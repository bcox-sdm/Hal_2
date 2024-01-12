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
    public interface IMachineCalibration: ICalibrate
    {
        void CalibrateAxesMaxLimit();

    }
}
