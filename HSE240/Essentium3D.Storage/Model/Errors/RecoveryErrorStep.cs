using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Model.Errors
{
    public class RecoveryErrorStep
    {
        [Key]
        public Guid Id { get; set; }
        public int Order { get; set; }
        public string StepNo { get; set; }
        public string Description { get; set; }

        [Column("ErrorID")]
        [ForeignKey("Error")]
        public Guid ErrorID { get; set; }

        public RecoveryError Error { get; set; }
    }
}
