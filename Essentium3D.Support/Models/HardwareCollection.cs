using System.Collections.Generic;
using System.Linq;
using System;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    public class HardwareCollection
    {
        #region Members
        
        private List<IHardware> _peripherals = new List<IHardware>();

        #endregion Members

        #region Constructor
        
        public HardwareCollection(IEnumerable<IHardware> peripherals)
        {
            Add(peripherals);
        }

        public HardwareCollection()
        {

        }

        #endregion Constructor

        #region Methods
        
        public HardwareCollection Add(IEnumerable<IHardware> peripherals)
        {
            foreach (var peripheral in peripherals.Distinct())
            {
                Add(peripheral);
            }

            return this;
        }

        public HardwareCollection Add(IHardware peripheral)
        {
            if (_peripherals.Contains(peripheral))
            {
                throw new Exception($"Cannot add peripheral {peripheral.GetType().Name} because it has already been added.");
            }

            _peripherals.Add(peripheral);

            return this;
        }

        public IEnumerable<T> All<T>() where T : IHardware
        {
            return _peripherals.Where(t => t is T).Cast<T>();
        }

        public T Single<T>() where T : IHardware
        {
            return (T)_peripherals.Single(t => t is T);
        }
     
        #endregion Methods
    }
}
