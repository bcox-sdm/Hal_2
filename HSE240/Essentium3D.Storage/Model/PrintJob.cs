using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Model
{
    public  class PrintJob
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        public string T0Nozzle { get; set; }
        public string T1Nozzle { get; set; }

        public string T0Material { get; set; }
        public string T1Material { get; set; }
        public string Path { get;set; }
    }
}
