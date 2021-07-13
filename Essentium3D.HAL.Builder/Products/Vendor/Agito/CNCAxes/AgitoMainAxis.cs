using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Configuration;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes
{
    public class AgitoMainAxis : Axis, IMainAxisHSE, IAxisConvertable
    {
        public HSE_AxisID ID { get; }
        public IDigitalInput HomeSensor { get; }
        public double HomePosition { get; set; }

        public double MaxPositionLimit { get; }

        public double MinPositionLimit { get; }

        public double MapErrOffset
        {
            get
            {
                return ErrorMap.MapErrOffset;
            }
            set
            {
                ErrorMap.MapErrOffset = value;
            }
        }

        public AgitoMainAxis(AxisConfiguration configuration, Messenger axisMessenger, HSE_AxisID axisId) : base(configuration, axisMessenger)
        {
            HomeSensor = new DigitalInput(this, configuration.HomeSensorInput);
            HomePosition = configuration.HomePosition;
            MaxPositionLimit = configuration.MaxPositionLimit;
            MinPositionLimit = configuration.MinPositionLimit;
            ID = axisId;
        }

        public void SetPosition(double position)
        {
            base.SetPosition(position);
        }
    }
}
