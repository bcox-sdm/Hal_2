// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using Realms;

namespace Essentium3D.Storage.Model.MaterialManagment
{
    public class PrinterModel : RealmObject
    {
        [PrimaryKey]
        [Required]
        [MapTo("_PrinterModel")]
        public string Model { get; set; }

        [Required]
        [MapTo("_Description")]
        public string Description { get; set; }

        [MapTo("_ToolHeads")]
        public IList<ToolHead> ToolHeads { get; }

        [MapTo("_BedType")]
        public BedType BedType { get; set; }
    }
}
