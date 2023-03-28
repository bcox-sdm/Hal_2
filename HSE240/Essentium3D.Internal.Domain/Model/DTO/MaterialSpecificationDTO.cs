using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Model.DTO
{
    public  class MaterialSpecificationDTO
    {
        public BedDTO BedSetup { get; set; }
        public ChamberDTO ChamberSetup { get; set; }
        public HeadSetupDTO HeadSetup { get; set; }
    }
}
