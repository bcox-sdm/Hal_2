using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Data;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Models;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.HAL.Builder.Settings;
using Essentium3D.Support.Models;
//using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.CNCAxes;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240
{
    public class Hse240Product : Hse240, IAgitoProduct
    {
        private DryerFan DryerFan { get; set; }
        #region Constructor

        public Hse240Product()
        {
            // JJF -- Remove after using 240 to test. 
            // DryerFan = CreateDryerFan().Start();
        }

        private DryerFan CreateDryerFan()
        {
            var production = new Cycle(new PeriodHigh(2500), new PeriodLow(10000), name: "Production");
            var purge = new Cycle(new PeriodHigh(30000), new PeriodLow(10000), 1, "Purge");
            var axis = default(Axis); // DataManager.Instance.Controllers[0].AxesList[0];
            var axisId = 0;

            var settings = new DryerFanSettings()
            {
                TimingProfilesMs = new Dictionary<int, Cycle>() { [0] = purge, [1] = production },
                FileName = $@"{ConfigFilePath}\Flaggs\DryerFanSettings.json",
                DigitalOutput = new DigitalOutput(axis, axisId),
                Interval = TimeSpan.FromMilliseconds(10),
            };

            return new DryerFan(settings);
        }

        #endregion Constructor

        #region Methods

        #region Public

        public void CommutateMainAxes(ComtMode comtMode)
        {
            throw new NotImplementedException();
        }

        public void ConnectAxes()
        {
            throw new NotImplementedException();
        }

        public void ResetControllerPrograms()
        {
            throw new NotImplementedException();
        }

        public void StartRefreshData(int refreshRate = 0)
        {
            _statusMonitor.Start();
            _alarmsMonitor.Start();
        }

        /// <summary>
        /// Stop Timer that refresh machine data
        /// </summary>
        public void StopRefreshData()
        {
            _statusMonitor.Stop();
            _alarmsMonitor.Stop();
        }

        #endregion Public

        #endregion Methods
    }
}