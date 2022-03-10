using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes
{
    public class AgitoMainAxis : Axis, IMainAxisHSE
    {
        public HSE_AxisID ID { get; }
        public IDigitalInput HomeSensor { get; }
        public double HomePosition { get; set; }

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
            ID = axisId;
        }

        public void SetPosition(double position)
        {
            base.SetPosition(position);
        }
    }
}
