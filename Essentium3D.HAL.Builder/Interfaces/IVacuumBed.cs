using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.Support.Interfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IVacuumBed
    {

        IStatusItem<bool> PressureSensorStatus { get; }
        IStatusItem<bool> VacuumBedStatus { get; }

        /// <summary>
        /// Controls the Vacuum Bed Pump
        /// </summary>
        IDigitalOutput VacuumBed { get; set; }

        /// <summary>
        /// Sensor for pressure issues
        /// </summary>
        IDigitalInput PressureAlarm { get; }
    }
}
