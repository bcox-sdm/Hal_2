// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Essentium3D.Storage.Model.MaterialManagment
{
    public class ToolHead 
    {
        [Key]
        public string Id { get; set; }

        public string Name { get; set; }

        public int Index { get; set; }

        public string NozzleId { get; set; }
        [ForeignKey("NozzleId")]
        public Nozzle Nozzle { get; set; }

        public IList<Canister> Canisters { get; }

        public string PrinterModelId { get; set; }
        [ForeignKey("PrinterModelId")]
        public PrinterModel PrinterModel { get; set; }
    }
}
