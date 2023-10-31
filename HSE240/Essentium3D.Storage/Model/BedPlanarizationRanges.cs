using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Model
{
    public class BedPlanarizationRanges
    {
        [Key]
        public Guid Id { get; set; }
        public double MinValue { get;set; }
        public double MaxValue { get; set; }

        public int R { get; set; }
        public int G { get; set; }
        public int B { get; set; }

    }
}
