using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Model
{
    public class ValidateMetaDataResults
    {
        public ValidateMetaDataResults () {
            CanisterErrors = new List<ValidationError>();
            ToolHeadsErrors= new List<ValidationError>();

        }
        public bool BedTypeOk { get; set; } = true;
        public string BedTypeMessage { get; set; } = string.Empty;
        public bool ToolHeadsOk { get; set; } = true;
        public string ToolHeadsMessage { get; set; } = string.Empty;
        public bool MaterialsOk { get; set; } = true;
        public string MaterialsMessage { get; set; } = string.Empty;
        
        public List<ValidationError> CanisterErrors { get; set; }
        public List<ValidationError> ToolHeadsErrors { get; set; }
        public ValidationError BedError { get; set; }
    }

    public class ValidationError { 
        public int Index { get; set; }
        public string ExpectedValue { get; set; }
        public string CurrentValue { get; set; }
    }
}
