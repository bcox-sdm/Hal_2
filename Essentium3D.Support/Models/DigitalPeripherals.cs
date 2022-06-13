using System.Collections.Generic;

namespace Essentium3D.Support.Models
{
    public class DigitalPeripherals
    {
        public List<DigitalPeripheral> Peripherals { get; }

        public DigitalPeripherals(IEnumerable<DigitalPeripheral> peripherals)
        {
            Peripherals = new List<DigitalPeripheral>(peripherals);
        }
    }
}
