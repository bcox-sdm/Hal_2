using System;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Interfaces.Peripherals;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class SingleHeadHSE : IAgitoProduct
    {
        /// <summary>
        /// Constructor, starts build Single Head Product
        /// </summary>
        public SingleHeadHSE(string configBasePath = null, string configDirName = null)
        {
            if (configBasePath != null)
            {
                HSEFilePaths.CONFIG_BASE_PATH = configBasePath;
            }

            if (configDirName != null)
            {
                HSEFilePaths.CONFIG_FOLDER = configDirName;
            }

            Build();
        }

        #region NewEventHandler exposed methods
        public EventParametersType EventConfiguration { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public HSE_Events Events { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public HSE_Events DisableEvents { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string Location { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string EventMessage { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public ISyncAxesAlarms SyncAxesAlarms => throw new NotImplementedException();

        public IPeripheralsAlarms PeripheralsAlarms => throw new NotImplementedException();

        public event EventHandler<HAL_EventArgs> NonCriticalEvent;
        public event EventHandler<HAL_EventArgs> CriticalEvent;

        public void OnCriticalErrorEvent(HAL_EventArgs args)
        {
            throw new NotImplementedException();
        }

        public void OnNonCriticalErrorEvent(HAL_EventArgs args)
        {
            throw new NotImplementedException();
        }

        public string ReportVendorSpecificError()
        {
            throw new NotImplementedException();
        }
        #endregion

    }
}
