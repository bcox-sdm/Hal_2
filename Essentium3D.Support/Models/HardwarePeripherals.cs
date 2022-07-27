using System.Collections.Generic;
using System.Linq;
using System;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    public class HardwarePeripherals
    {
        #region Members
        
        private List<IHardwarePeripheral> _peripherals = new List<IHardwarePeripheral>();

        #endregion Members

        #region Constructor
        
        public HardwarePeripherals(IEnumerable<IHardwarePeripheral> peripherals)
        {
            Add(peripherals);
        }

        public HardwarePeripherals()
        {

        }

        #endregion Constructor

        #region Methods
        
        public HardwarePeripherals Add(IEnumerable<IHardwarePeripheral> peripherals)
        {
            foreach (var peripheral in peripherals.Distinct())
            {
                Add(peripheral);
            }

            return this;
        }

        public HardwarePeripherals Add(IHardwarePeripheral peripheral)
        {
            if (_peripherals.Contains(peripheral))
            {
                throw new Exception($"Cannot add peripheral {peripheral.GetType().Name} because it has already been added.");
            }

            _peripherals.Add(peripheral);

            return this;
        }

        public T GetByType<T>() where T : IHardwarePeripheral
        {
            return (T)_peripherals.Single(t => t is T);
        }
     
        #endregion Methods
    }
}
