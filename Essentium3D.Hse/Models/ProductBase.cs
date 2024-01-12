using Common;
using Common.Events;
using Common.GatedEvents;
using CommonNet6.Settings;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Features;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Logger = Common.Logger;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// This should be used in all products
    /// </summary>
    public abstract class ProductBase : DeviceBase , IProduct
    {
        public abstract Dictionary<string, Version> GetVersions();

        public virtual string Describe(string preface = "") { return $"{preface} ProductBase"; }

    }
}
