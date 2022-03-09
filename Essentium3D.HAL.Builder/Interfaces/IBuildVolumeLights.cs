using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.Support.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IBuildVolumeLights
    {
        /// <summary>
        /// Controls the Build Volume Lights
        /// </summary>
        IDigitalOutput[] BuildVolumeLights { get; set; }

        IStatusItem<bool>[] BuildVolumeLightsStatus { get; }
    }
}
