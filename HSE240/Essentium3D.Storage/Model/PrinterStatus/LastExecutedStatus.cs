using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Essentium3D.Storage.Model.PrinterStatus
{
    public class LastExecutedStatus 
    {
        [Key]
        public Guid Id { get; set; }
        public int PreviousStatus { get; set; }

        public int LastStatus { get; set; }

        public DateTimeOffset ExceutionTime { get; set; }
        
    }
}
