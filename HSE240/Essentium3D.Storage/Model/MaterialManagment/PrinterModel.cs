// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentium3D.Storage.Model.MaterialManagment
{
    public class PrinterModel
    {
        [Key]
        public string Model { get; set; }

        public string Description { get; set; }

        public IList<ToolHead> ToolHeads { get; }
        public string BedTypeId { get; set; }
        [ForeignKey("BedTypeId")]
        public BedType BedType { get; set; }
    }
}
