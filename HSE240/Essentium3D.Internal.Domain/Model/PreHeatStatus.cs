using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Model
{
    public class PreHeatStatus
    {
        public int RemaningTimeMinutes { get; set; }
        public double TargetTemperature { get; set; }
        public DateTime StartTime { get; set; }
    }
}
