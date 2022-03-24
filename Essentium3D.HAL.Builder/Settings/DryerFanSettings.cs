using Essentium3D.HAL.Builder.Models;
using Essentium3D.Support.Settings;

using System;

namespace Essentium3D.HAL.Builder.Settings
{
    public class DryerFanSettings : DigitalOutputProfileSettings
    {
        public virtual DigitalOutput DigitalOutput { get; set; }

        public virtual TimeSpan Interval { get; set; }
    }
}
