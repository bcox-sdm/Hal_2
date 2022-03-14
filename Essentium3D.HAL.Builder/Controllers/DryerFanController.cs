using Essentium3D.HAL.Builder.Settings;
using Essentium3D.Support.Controllers;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Controllers
{
    public class DryerFanController : DigitalOutputController
    {
        #region Properties

        public DryerFanSettings DryerFanSettings { get; private set; }

        #endregion Properties

        #region Constructor

        public DryerFanController(DryerFanSettings settings) : base(settings, settings.Interval)
        {
            DryerFanSettings = settings ?? throw new Exception($"Settings cannot be null");
            OutputChanged += DryerFan_OutputChanged;
        }

        #endregion Constructor

        #region Events

        private void DryerFan_OutputChanged(object sender, Support.Models.ValueChangeEventArgs<bool> e)
        {
            throw new NotImplementedException($"JJF -- Need to map correct digital output in DryerFanSettings object ");

            DryerFanSettings.DigitalOutput.Set(e.Current);
        }

        #endregion Events

        #region Methods

        public DryerFanController Start()
        {
            Start(false);

            return this;
        }

        #endregion Methods
    }
}
