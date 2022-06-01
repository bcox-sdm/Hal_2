using Essentium3D.HAL.Builder.Models;
using Essentium3D.Hse.Models;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;
using Essentium3D.Support.Settings;

using System;
using System.Collections.Generic;

namespace Essentium3D.Hse280.Settings
{
    public class DryerFanSettings280 : HseSerializableSettings<DryerFanSettings280>, IDigitalProfileSettings
    {
        #region Properties

        public virtual DigitalOutput DigitalOutput { get; set; }

        public virtual TimeSpan Interval { get; set; }

        public Dictionary<int, Cycle> DigitalProfiles { get; set; } = new Dictionary<int, Cycle>()
        {
            [0] = new Cycle(new PeriodHigh(0), new PeriodLow(0), int.MaxValue),
        };

        #endregion Properties
    }
}
