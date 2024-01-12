// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Features;

namespace Essentium3D.Hse280.Interfaces
{
    /// <summary>
    /// Machine parameters specific to the 280. 
    /// // JJF -- Create new ISyncBed interface and move all sync methods there. 
    /// </summary>
    public interface IHse280 : IHse, IHse280Peripherals, ICnc, IToolheadCalibration, IAgitoProduct
    {

    }
}
