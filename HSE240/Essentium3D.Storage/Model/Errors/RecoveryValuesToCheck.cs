using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Model.Errors
{
    public  class RecoveryValuesToCheck
    {
        [Key]
        public int Id { get; set; }

        public string Field { get; set; }
        public int Validation { get; set; }
    }
}
