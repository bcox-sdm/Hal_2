using Essentium3D.Agito.Segments;
using Essentium3D.Agito.Segments.GnodeToSegments.Segment;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.Agito.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using Essentium3D.Agito.ErrorHandler.Axis;
using Essentium3D.Agito.ErrorHandler.Register;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.Agito.Domain.Utilities;
using System.Numerics;
using System.Threading;
using Essentium3D.Algorithms.BedLeveling;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using System.Text;
using System.Diagnostics;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public partial class SingleHeadHSE : IProduct
    {

        /// <summary>
        /// Constructor, starts build Single Head Product
        /// </summary>
        public SingleHeadHSE()
        {
            Build();
        }
    }
}
