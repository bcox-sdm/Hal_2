using AutoMapper;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Storage.ExternalServices;
using Essentium3D.Storage.Model;
using Google.Protobuf.WellKnownTypes;
using PrinterModel = Essentium3D.Hse240.API.gRPC.PrinterModel;
using PrinterModelDB = Essentium3D.Storage.Model.PrinterModel;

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
            CreateMap<MaterialDashboardModel, MaterialDashboardModelDTO>().ForMember(D=>D.DateCreated, n=>n.MapFrom(s=> s.DateCreated.ToTimestamp()));

            CreateMap<Canister, CanisterModel>();
            CreateMap<Nozzle, NozzleListModel>();
            CreateMap< PrinterModelDB, PrinterModel>();
        }
    }
}
