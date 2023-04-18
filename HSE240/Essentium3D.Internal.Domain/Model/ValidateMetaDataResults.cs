using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Model
{
    public class ValidateMetaDataResults
    {
        public bool BedTypeOk { get; set; } = true;
        public string BedTypeMessage { get; set; }
        public bool ToolHeadsOk { get; set; } = true;
        public string ToolHeadsMessage { get; set; }
        public bool MaterialsOk { get; set; } = true;
        public string MaterialsMessage { get; set; }
    }
}
