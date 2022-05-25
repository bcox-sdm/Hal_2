// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
using Essentium3D.Hse.Interfaces;

namespace Essentium3D.Hse280.Interfaces
{
    /// <summary>
    /// Machine parameters specific to the 280. 
    /// // JJF -- Create new ISyncBed interface and move all sync methods there. 
    /// </summary>
    public interface IHse280 : IHseBase, IHse280Peripherals, IProductCncHse, IToolheadCalibrationHse, IAgitoProductHse, IProductDepricatedHse
    {

    }
}
