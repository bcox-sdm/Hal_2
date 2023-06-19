using Essentium3D.Internal.Domain.Model.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Internal.Domain.Interfaces.Service
{
    public interface IMaterialManagmentService
    {
        Task<ICollection<NozzleDTO>> GetAllNozzles();
        Task<ICollection<MaterialDTO>> GetAllMaterials();
        Task<ICollection<BedTypeDTO>> GetAllBedTypes();
        Task<ICollection<MaterialDTO>> GetMaterialsByNozzle(string Nozzle);
        Task<MaterialSpecificationDTO> GetMaterialSpecification(string Nozzle, string Material);
    }
}
