using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Model
{
    public class PrinterGeneralConfigurations
    {
        [Key]
        public Guid Id { get; set; }

        public int TurnOffLightTime { get; set; }
    }
}
