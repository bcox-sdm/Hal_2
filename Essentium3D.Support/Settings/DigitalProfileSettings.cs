using Common.Config;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;
using System.Collections.Generic;

namespace Essentium3D.Support.Settings
{
    public class DigitalProfileSettings : SerializableSettingsBase, IDigitalProfileSettings
    {
        #region Properties

        public Dictionary<int, Cycle> DigitalProfiles { get; set; } = new Dictionary<int, Cycle>()
        {
            [0] = new Cycle(new PeriodHigh(0), new PeriodLow(0), int.MaxValue),
        };

        #endregion Properties
    }
}
