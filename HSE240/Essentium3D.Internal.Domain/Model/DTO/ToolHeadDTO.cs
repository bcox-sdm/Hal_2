using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Model.DTO
{
    public class ToolHeadDTO
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public long Index { get; set; }
        public string NameIdentification { get; set; }
        public string Nozzle { get; set; }

        public List<CanisterDTO> Canisters { get; set; }
    }
}
