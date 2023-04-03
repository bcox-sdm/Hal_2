using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Model.DTO
{
    public class ChamberDTO
    {
        public string Name { get; set; }
        public string Material { get; set; }
        public List<ParameterDTO> Parameters { get; set; }
    }
}
