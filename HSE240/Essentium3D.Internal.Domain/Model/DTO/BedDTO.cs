using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Model.DTO
{
    public class BedDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Material { get; set; }
        public string BedType { get; set; }
        public string BedTypeID { get; set; }

        public List<ParameterDTO> Parameters { get; set; }
    }
}
