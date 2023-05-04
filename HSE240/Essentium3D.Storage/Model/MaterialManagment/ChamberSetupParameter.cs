// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentium3D.Storage.Model.MaterialManagment
{
    public class ChamberSetupParameter 
    {
        [Key]
        public string Id_Combination { get; set; }

        public string Parameter { get; set; }

        public double Value { get; set; }

        public Guid ChamberSetupId { get; set; }
        [ForeignKey("ChamberSetupId")]
        public ChamberSetup ChamberSetup { get; set; }
    }
}
