using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Essentium3D.Storage.Model
{
    public class MaintenanceModeTable 
    {
        [Key]
        public Guid Id { get; set; } 

        public int MaintenanceModeId { get; set; }

        public double PosX { get; set; }
        public double PosY { get; set; }
        public double PosZ { get; set; }
    }
}
