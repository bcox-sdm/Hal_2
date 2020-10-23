using System.Collections.Generic;

namespace Essentium3D.Agito.Domain.Configuration
{
    public class InitialValuesToolHeadConfiguration
    {
        public int Id { get; set; }
        public double Offset_X { get; set; }
        public double Offset_Y { get; set; }
        public double Offset_Z { get; set; }
        public double Offset_H { get; set; }
        public double Park_X { get; set; }
        public double Park_Y { get; set; }
        public double Park_Z { get; set; }
        public double Park_E { get; set; }
        public char TouchSensorPort { get; set; }
        public int TouchSensorInputNum { get; set; }
        public int HozzleSafetyInputNum { get; set; }

        public int HozzleSafetyOutputNum { get; set; }
    }
}
