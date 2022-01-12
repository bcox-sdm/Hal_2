// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
namespace Essentium3D.HAL.Builder.Interfaces
{
    /// <summary>
    /// Machine parameters specific to the 240. 
    /// </summary>
    public interface IHse240 : IHseBase, IHse240Peripherals, IToolheadCalibration//, IProductCnc, IToolheadCalibration, IAgitoProduct, IProductDepricated
    {

    }
}
