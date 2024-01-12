// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 

using System.Collections.Generic;
using Common.GatedEvents;
using CommonNet6.Settings;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Features;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Features;

namespace Essentium3D.Hse.Interfaces
{
    /// <summary>
    /// Impements all interfaces needed for HseBase to be used on the service automation layer
    /// This allows to intialize the service with an HSEBase interface that later could be cast to HSE280, HSE240
    /// </summary>
    public interface IHseBase : IHse, ICnc, IMachine, IAgitoProduct, IDescribe, IProduct
    {

    }
}
