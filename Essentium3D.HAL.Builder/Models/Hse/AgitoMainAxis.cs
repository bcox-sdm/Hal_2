using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Extensions;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.Hse.Models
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

        /// <summary>
        /// Creates an Agito main axis using the <see cref="HSE_AxisID"/> from the specified <see cref="AxisConfiguration"/>.
        /// </summary>
        /// <param name="configuration"></param>
        /// <param name="axisMessenger"></param>
        public AgitoMainAxis(AxisConfiguration configuration, Messenger axisMessenger) : this(configuration, axisMessenger, configuration.CNCName.ParseEnum<HSE_AxisID>())
        {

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
