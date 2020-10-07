using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes
{
    public class MainAxis : Axis, IAxisHSE
    {
        public HSE_AxisID ID { get; }
        public IDigitalInput HomeSensor { get; }

        public MainAxis(AxisConfiguration configuration, Messenger axisMessenger, HSE_AxisID axisId) : base(configuration, axisMessenger)
        {
            HomeSensor = new DigitalInput(this, configuration.HomeSensorInput);
            ID = axisId;
        }

        
    }
}
