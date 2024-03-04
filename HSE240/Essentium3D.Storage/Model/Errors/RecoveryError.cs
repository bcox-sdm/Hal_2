using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Model.Errors
{
    public class RecoveryError
    {
        [Key]
        public Guid Id { get; set; }

        public string ErrorNo { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public ICollection<RecoveryErrorStep> Steps { get; set; }

        public ICollection<RecoveryErrorFieldRule> Rules { get; set; }
    }
}
