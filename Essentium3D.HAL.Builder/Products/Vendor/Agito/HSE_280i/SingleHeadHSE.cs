using System;
using System.Collections.Generic;

using Essentium3D.HAL.Builder.Interfaces;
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
    }
}
