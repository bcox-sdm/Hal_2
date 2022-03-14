using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.Support.Controllers;
using Essentium3D.Support.Extensions;
using Essentium3D.Support.Models;
using Essentium3D.Support.Settings;
using System;
using System.Collections.Generic;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Data;
using Essentium3D.HAL.Builder.Settings;
using Essentium3D.HAL.Builder.Controllers;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class Hse280iProduct : HSE280iBase, IHse280
    {
        #region Properties

        public DryerFanController DryerFan { get; private set; }

        #endregion Properties    

        #region Constructor

        public Hse280iProduct()
        {
            DryerFan = CreateDryerFan().Start();
        }

        #endregion Constructor

        #region Methods

        [Obsolete("This method is depricated", true)]
        public bool IsJogging(HSE_AxisID axisId)
        {
            throw new NotImplementedException();
        }

        [Obsolete("This method is depricated", true)]
        public void SetHeaterTemp(double temp)
        {
            throw new NotImplementedException();
        }

        private DryerFanController CreateDryerFan()
        {
            var production = new Cycle(new PeriodHigh(2500), new PeriodLow(10000), name: "Production");
            var purge = new Cycle(new PeriodHigh(30000), new PeriodLow(10000), 1, "Purge");
            var axis = DataManager.Instance.Controllers[0].AxesList[0];
            var axisId = 0;

            var settings = new DryerFanSettings()
            {
                TimingProfilesMs = new Dictionary<int, Cycle>() { [0] = purge, [1] = production },
                FileName = $@"{DryerFanSettingsPath}\DryerFanSettings.json",
                DigitalOutput = new DigitalOutput(axis, axisId),
                Interval = TimeSpan.FromMilliseconds(10),
            };

            return new DryerFanController(settings);
        }

        #endregion Methods
    }
}
