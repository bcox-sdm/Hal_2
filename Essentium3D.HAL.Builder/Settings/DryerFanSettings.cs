using Essentium3D.HAL.Builder.Data;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.Support.Models;
using Essentium3D.Support.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Settings
{
    public class DryerFanSettings : DigitalOutputProfileSettings
    {
        public virtual DigitalOutput DigitalOutput { get; set; }

        public virtual TimeSpan Interval { get; set; }
    }
}
