using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces.Peripherals
{
    public interface IVacuumBed
    {
        /// <summary>
        /// Needed parameters to configure a VacuumBed Inputs Outputs
        /// </summary>
        //VacuumBedConfig VacuumBedConfig { get; set; }  //Only Needed at Build time, no need to be exposed

        IVacuumBedStatus VacuumBedStatus { get;}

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
