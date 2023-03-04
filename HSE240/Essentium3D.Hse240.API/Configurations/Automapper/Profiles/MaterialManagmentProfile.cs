using AutoMapper;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Storage.ExternalServices;

namespace Essentium3D.Hse240.API.Configurations.Automapper.Profiles
{
    public class MaterialManagmentProfile : Profile
    {
        public MaterialManagmentProfile() {
            CreateMap<MaterialDashboardModelDTO, MaterialDashboardCreationModel>();
            CreateMap< MaterialDashboardCreationModel, MaterialDashboardModelDTO>();
            CreateMap<MaterialModel, MaterialModelDTO>();
            CreateMap<NozzleModel, NozzleModelDTO>();
            CreateMap<MaterialDashboardModelDTO, MaterialDashboardModel>();
            CreateMap<MaterialDashboardModel, MaterialDashboardModelDTO>();
        }
    }
}
