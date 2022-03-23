using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters.Features;

namespace Essentium3D.HAL.Builder.Interfaces
{

    public interface IHse240Peripherals : IPeripheralsBase, IBuildVolumeLights, IMcodeStatus, ICalibrationSensor, IAutoFilamentSwap, ISwapAxis
    {

        // TODO: JM: Move to Base after refactoring StatusHandler
        // IStatusItem<LoggerState> LoggerState { get; }


    }


    
}