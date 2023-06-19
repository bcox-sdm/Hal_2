// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentium3D.Storage.Model.MaterialManagment
{
    public class BedSetup 
    {
        [Key]
        public Guid Id { get; set; }
        public string MaterialId { get; set; }
        [ForeignKey("MaterialId")]
        public Material Material { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }
        public IList<BedSetupParameter> Parameters { get; }
        public string BedTypeId { get; set; }
        [ForeignKey("BedTypeId")]
        public BedType BedType { get; set; }
    }
}
