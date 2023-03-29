using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Model.DTO
{
    public class PrinterModelDTO
    {
        public string Model { get; set; }

        public string Description { get; set; }

        public string BedTypeID { get; set; }
        public string BedType { get; set; }

        public List<ToolHeadDTO> ToolHeads { get; set; }
    }
}
