using System.Collections.Generic;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{
    public class AgitoMiscStatus : IMiscStatus
    {
        public IStatusItem<bool> CalibrationSensor { get; private set; }

        private List<Messenger> _messengers;
        private readonly IProduct _product;

        public AgitoMiscStatus(List<Messenger> messengers, IProduct product)
        {
            _messengers = messengers;
            _product = product;
        }

        public List<IStatusItemBase> CreateStatusList()
        {
            DigitalInput calibrationSensor = _product.CalibrationSensor as DigitalInput;

            CalibrationSensor = new AgitoStatusItem<bool>(calibrationSensor.Axis, "DInPort", x => (x & (1 << calibrationSensor.InputNum - 1)) != 0);

            List<IStatusItemBase> statusItems = new List<IStatusItemBase>
            {
                CalibrationSensor
            };

            return statusItems;
        }
    }
}