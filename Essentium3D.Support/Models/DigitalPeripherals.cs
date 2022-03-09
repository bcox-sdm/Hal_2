using Essentium3D.Support.Models;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Models
{
    public class DigitalPeripherals
    {
        public List<DigitalPeripheral> Peripherals { get;  }

        public DigitalPeripherals(IEnumerable<DigitalPeripheral> peripherals)
        {
            Peripherals = new List<DigitalPeripheral>(peripherals);
        }
    }
}
