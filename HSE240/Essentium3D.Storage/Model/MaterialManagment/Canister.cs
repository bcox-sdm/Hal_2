// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentium3D.Storage.Model.MaterialManagment
{
    public class Canister 
    {
        [Key]
        public string Id { get; set; }

        public string MaterialId { get; set; }
        [ForeignKey("MaterialId")]
        public Material Material { get; set; }
        
        public long Index { get; set; }

        public string NameIdentification { get; set; }

        public string ToolHeadId { get; set; }
        [ForeignKey("ToolHeadId")]
        public ToolHead ToolHead { get; set; }
    }
}
