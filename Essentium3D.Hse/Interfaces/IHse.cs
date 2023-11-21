// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 

using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces
{
    /// <remarks> This is FFF printing</remarks>
    public interface IHse : IProduct, ICnc, IEventHandling, IMachineCalibration
    {
        bool UnloadToolhead(int toolheadId, double tempRef, double speed, double length);
        bool LoadToolhead(int toolheadId, double tempRef, double speed, double length);
        public bool EnableHeaterAndWaitTemperature(int toolheadId, double tempRef);
        public bool EnableHeaterWithoutWaitToReachTemperature(int toolheadId, double tempRef);
        List<int> GetInvolvedToolheadsOnGcode(string gcode);

        bool IsPrinting { get; }


    }
}
