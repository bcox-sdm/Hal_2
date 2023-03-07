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

        public async override Task<Empty> CopyMaterialDashboard(MaterialDashboardModelDTO request, ServerCallContext context)
        {


            MaterialDashboardCreationModel updateModel = _mapper.Map<MaterialDashboardCreationModel>(request);
            await _service.CopyMaterialDashboard(
                    new NozzleModel() { Id = new Guid(request.NozzleId) },
                    new MaterialModel() { Id = new Guid(request.MaterialId) },
                    updateModel);
            return new Empty();
        }

        public async override Task<MaterialsList> GetAllMaterials(Empty request, ServerCallContext context)
        {
            var list = await _service.GetAllMaterials();
            MaterialsList result = new MaterialsList() ;
            result.Materials.AddRange( _mapper.Map<List<MaterialModelDTO>>(list));
            return result;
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
            var list = await _service.GetMaterialsByNozzle(new Guid(request.Id));
            MaterialsList result = new MaterialsList();
            result.Materials.AddRange(_mapper.Map<List<MaterialModelDTO>>(list));
            return result;
        }

        public async override Task<MaterialDashboardModelDTO> GetMaterialSpecification(GetMaterialSpecificationRequest request, ServerCallContext context)
        {
            Guid? DashBoardId= null;
            if (!string.IsNullOrEmpty(request.Dashboard)) {
                DashBoardId = new Guid(request.Dashboard);
            }
            var Dashboard = await _service.GetMaterialSpecification(new Guid(request.Nozzle),new Guid(request.Material), DashBoardId);
            return _mapper.Map<MaterialDashboardModelDTO>(Dashboard);
        }

        public async override Task<Empty> UpdateMaterialDashboard(MaterialDashboardModelDTO request, ServerCallContext context)
        {
            MaterialDashboardModel updateModel = _mapper.Map<MaterialDashboardModel>(request);
             await _service.UpdateMaterialDashboard(new Guid(request.MaterialId), new Guid(request.NozzleId), updateModel);
            return new Empty();
        }
    }
}
