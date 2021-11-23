using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System.Threading;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Domain;
using MathNet.Numerics.LinearAlgebra;

namespace Essentium3D.HAL.Builder.Interfaces
{

    public interface IHse240Peripherals : IPeripheralsBase
    {

    }

    public interface IHse280Peripherals : IPeripheralsBase
    {
        //TODO: To be broken in individual Status: VacuumBed, Lights, Mcodes
        IMiscStatus MiscStatus { get; }
    }

    // JJF -- Separate IProduct into sub-interfaces. Some sub-interfaces can be product specific without forcing all products to conform. 
    // JJF -- See examples below.
    public interface IProduct : IPeripheralsBase, IProductDepricated, IProductExtended, IProductCnc, IToolheadCalibration, IHse280 // JJF -- Remove IHse280. This is just for compilation. 
    {
        /// <summary>
        /// Manages all events and errors of the HAL layer and below
        /// </summary>
        IHAL_EventHandler HAL_EventHandler { get; set; }

        /// <summary>
        /// Start the refresh rate of pulling parameters from the controllers
        /// </summary>
        /// <param name="refreshRate"></param>
        void StartRefreshData(int refreshRate = 0);  // TODO: Move to agitoIProduct

        /// <summary>
        /// Stops the refresh of pulling parameters from the controller
        /// </summary>
        void StopRefreshData();  // TODO: Move to agitoIProduct
    }
}