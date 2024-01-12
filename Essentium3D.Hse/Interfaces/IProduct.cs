using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Models.Features;
using System;
using System.Collections.Generic;
using System.Threading;

// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
namespace Essentium3D.Hse.Interfaces
{
    /// <summary>
    /// Higher-level product. Common to all products
    /// </summary>
    public interface IProduct
    {
        /// <summary>
        /// Returns dictionary of devices and versions
        /// </summary>
        /// <returns></returns>
        Dictionary<string, Version> GetVersions();

    }
}
