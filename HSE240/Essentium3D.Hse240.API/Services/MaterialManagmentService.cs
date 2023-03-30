using AutoMapper;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.Services;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Storage.ExternalServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static Essentium3D.Hse240.API.gRPC.MaterialManagmentService;

namespace Essentium3D.Hse240.API.Services
{
    public class MaterialManagmentService : MaterialManagmentServiceBase
    {
        private readonly IMaterialManagmentService _service;
        private readonly IMapper _mapper;

        public MaterialManagmentService(IMaterialManagmentService service, IMapper mapper) {
            _service = service;
            _mapper = mapper;
        }

        public async override Task<GetAllNozzlesResponse> GetAllNozzles(Empty request, ServerCallContext context)
        {
            var list = await _service.GetAllNozzles();
            GetAllNozzlesResponse result = new GetAllNozzlesResponse();
            result.Nozzles.AddRange(_mapper.Map<List<NozzleModelDTO>>(list));
            return result;
        }

        public async override Task<MaterialsList> GetMaterialsByNozzle(GetNozzle request, ServerCallContext context)
        {
            var list = await _service.GetMaterialsByNozzle(request.Id);
            MaterialsList result = new MaterialsList();
            result.Materials.AddRange(_mapper.Map<List<MaterialModelDTO>>(list));
            return result;
        }

        public async override Task<MaterialsList> GetAllMaterials(Empty request, ServerCallContext context)
        {
            var list = await _service.GetAllMaterials();
            MaterialsList result = new MaterialsList();
            result.Materials.AddRange(_mapper.Map<List<MaterialModelDTO>>(list));
            return result;
        }

        public async override Task<MachineSetupParameters> GetMaterialSpecification(GetMaterialSpecificationRequest request, ServerCallContext context)
        {
            var result = await _service.GetMaterialSpecification(request.Nozzle, request.Material);
            return _mapper.Map<MachineSetupParameters>(result);
        }

        public async override Task<BedTypeList> GetAllBedTypes(Empty request, ServerCallContext context)
        {
            var list = await _service.GetAllBedTypes();
            BedTypeList result = new BedTypeList();
            result.BedTypes.AddRange(_mapper.Map<List<BedTypeModelDTO>>(list));
            return result;
        }


    }
}
