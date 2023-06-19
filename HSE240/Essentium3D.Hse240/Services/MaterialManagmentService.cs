using AutoMapper;
using Essentium3D.Hse240.Error;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model.DTO;
using Essentium3D.Storage.ExternalServices;
using Essentium3D.Storage.Model.MaterialManagment;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public class MaterialManagmentService : IMaterialManagmentService
    {
        private readonly IRepository<BedSetup> _repositoryBedSetup;
        private readonly IRepository<ChamberSetup> _repositoryChamberSetup;
        private readonly IRepository<HeadSetup> _repositoryHeadSetup;
        private readonly IRepository<Nozzle> _repositoryNozzle;
        private readonly IRepository<Material> _repositoryMaterial;
        private readonly IRepository<BedType> _repositoryBedType;
        private readonly IMapper _mapper;

        public MaterialManagmentService(IRepository<BedSetup> repositoryBedSetup,
                                        IRepository<ChamberSetup> repositoryChamberSetup,
                                        IRepository<HeadSetup> repositoryHeadSetup,
                                        IRepository<Nozzle> repositoryNozzle,
                                        IRepository<Material> repositoryMaterial,
                                        IRepository<BedType> repositoryBedType,
                                        IMapper mapper)
        {
            _repositoryBedSetup = repositoryBedSetup;
            _repositoryChamberSetup = repositoryChamberSetup;
            _repositoryHeadSetup = repositoryHeadSetup;
            _repositoryNozzle = repositoryNozzle;
            _repositoryMaterial = repositoryMaterial;
            _repositoryBedType = repositoryBedType;
            _mapper = mapper;
        }

        public async Task<ICollection<BedTypeDTO>> GetAllBedTypes()
        {
            var bedTypes = _repositoryBedType.All().ToList();
            return _mapper.Map<List<BedTypeDTO>>(bedTypes);
        }

        public async Task<ICollection<MaterialDTO>> GetAllMaterials()
        {
            var materials = _repositoryMaterial.All().ToList();
            return _mapper.Map<List<MaterialDTO>>(materials);
        }

        public async Task<ICollection<NozzleDTO>> GetAllNozzles()
        {
            var nozzles = _repositoryNozzle.All().ToList();
            return _mapper.Map<List<NozzleDTO>>(nozzles);
        }



        public async Task<ICollection<MaterialDTO>> GetMaterialsByNozzle(string Nozzle)
        {
            var materials = _repositoryHeadSetup.All().Include(D=>D.Nozzle).Where(D => D.Nozzle.Name == Nozzle).Select(S=>S.Material).ToList();
            return _mapper.Map<List<MaterialDTO>>(materials);
        }

        public async Task<MaterialSpecificationDTO> GetMaterialSpecification(string Nozzle, string Material)
        {
            var headSetup = _repositoryHeadSetup.All().Include(D => D.Parameters).Include(D => D.Material).Include(D => D.Nozzle).Where(D=>D.Material.Name == Material && D.Nozzle.Name == Nozzle).FirstOrDefault();
            var BedSetup = _repositoryBedSetup.All().Include(D => D.BedType).Include(D => D.Parameters).Include(D => D.Material).Where(D => D.Material.Name == Material ).FirstOrDefault();
            var ChamberSetup = _repositoryChamberSetup.All().Include(D => D.Parameters).Include(D => D.Material).Where(D => D.Material.Name == Material).FirstOrDefault();

            MaterialSpecificationDTO result = new MaterialSpecificationDTO();
            result.HeadSetup = _mapper.Map<HeadSetupDTO>(headSetup);
            result.ChamberSetup = _mapper.Map<ChamberDTO>(ChamberSetup);
            result.BedSetup = _mapper.Map<BedDTO>(BedSetup);

            return result; 
        }
    }
}
