using System;

namespace Essentium3D.Hardware.Models
{
    public class HardwareInstanceAttribute : Attribute
    {
        public bool IsSingleton { get; }

        public HardwareInstanceAttribute() : this(false)
        {

        }

        public HardwareInstanceAttribute(bool singleton)
        {
            IsSingleton = singleton;
        }
    }
}