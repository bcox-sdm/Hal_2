using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Model.Errors
{
    public class RecoveryErrorFieldRule
    {
        [Key]
        public Guid Id { get; set; }

        public string Field { get; set; }
        public int Validation { get; set; }
        public bool Contains { get; set; }

        [Column("ErrorID")]
        [ForeignKey("Error")]
        public Guid ErrorID { get; set; }

        public RecoveryError Error { get; set; }
    }
}
