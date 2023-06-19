using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Essentium3D.Storage.Model
{
    public class PreHeatRanges
    {
        [Key]
        public Guid Id { get; set; } 

        public double MinTemperature { get; set; }

        public double MaxTemperature { get; set; }

        public double PreHeatTime { get; set; }

        public double OpenDoorMultiplier { get; set; }
    }
}
