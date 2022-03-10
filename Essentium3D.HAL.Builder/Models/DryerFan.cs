using Essentium3D.HAL.Builder.Settings;
using Essentium3D.Support.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Models
{
    public class DryerFan : DigitalOutputController
    {
        public DryerFanSettings DryerFanSettings { get; private set; }

        public DryerFan(DryerFanSettings settings) : base(settings, settings.Interval)
        {
            DryerFanSettings = settings ?? throw new Exception($"Settings cannot be null");
        }

        public DryerFan Start()
        {
            OutputChanged += (s, e) =>
            {
                DryerFanSettings.DigitalOutput.Set(e.Current);
            };

            Start(false);

            return this;
        }
    }
}
