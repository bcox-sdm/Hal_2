using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class AgitoParametersType
    {
        public bool DisableBulkSegments { get; set; }
        public char CalibrationSensorPort { get; set; }
        public int CalibrationSensorInput { get; set; }
        public char BuildVolumeLights1Port { get; set; }
        public int BuildVolumeLights1Output { get; set; }
        public char BuildVolumeLights2Port { get; set; }
        public int BuildVolumeLights2Output { get; set; }
        public char VaccumBedPort { get; set; }
        public int VaccumBedOutput { get; set; }
        public char PressureSensorPort { get; set; }
        public int PressureSensorInput { get; set; }
    }
}
