using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces.Peripherals
{
    public interface IVacuumBedStatus
    {
        IStatusItem<bool> PressureSensor { get; }
        IStatusItem<bool> VacuumBed { get;}
    }
}
