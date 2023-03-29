using Essentium3D.SmartFeeder.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.SmartFeeder.HMI.Models
{
    public class CanisterStatus
    {
        public string CanisterID { get; set; }
        public CanisterState State { get; set; }
        public bool PreloadSensor { get; set; }
        public int Torque { get; set; }
    }
}
