using AutoMapper;
using Essentium3D.Hse240.API.Configurations.Automapper.Profiles.Converters;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Internal.Domain.Model.DTO;
using Essentium3D.Storage.ExternalServices;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.MaterialManagment;
using Google.Protobuf.WellKnownTypes;



namespace Essentium3D.Hse240.API.Configurations.Automapper.Profiles
{
    public class MaterialManagmentProfile : Profile
    {
        public MaterialManagmentProfile()
        {
            CreateMap<MaterialModel, MaterialModelDTO>();
            CreateMap<NozzleModel, NozzleModelDTO>();

            CreateMap<BedTypeDTO, BedTypeModelDTO>();
            CreateMap<BedType, BedTypeDTO>();

            CreateMap<MaterialDTO, MaterialModelDTO>();
            CreateMap<NozzleDTO, NozzleModelDTO>();

            CreateMap<ParameterDTO, KeyValue>()
                 .ForMember(D => D.Key, opt => opt.MapFrom(O => O.Parameter));

            CreateMap<MaterialSpecificationDTO, MachineSetupParameters>().ConvertUsing<MachineSetupParametersConverter>();

            CreateMap<Material, MaterialDTO>();
            CreateMap<Nozzle, NozzleDTO>();
            CreateMap<HeadSetupParameters, ParameterDTO>();
            CreateMap<BedSetupPArameter, ParameterDTO>();
            CreateMap<ChamberSetupParameter, ParameterDTO>();

            CreateMap<Essentium3D.Storage.Model.MaterialManagment.HeadSetup, HeadSetupDTO>()
                        .ForMember(D => D.Material, opt => opt.MapFrom(O => O.Material.Name))
                        .ForMember(D => D.Nozzle, opt => opt.MapFrom(O => O.Nozzle.Name))
                        .ForMember(D => D.Parameters, opt => opt.MapFrom(O => O.Parameters));

            CreateMap<Essentium3D.Storage.Model.MaterialManagment.ChamberSetup, ChamberDTO>()
                       .ForMember(D => D.Material, opt => opt.MapFrom(O => O.Material.Name))
                       .ForMember(D => D.Parameters, opt => opt.MapFrom(O => O.Parameters));

            CreateMap<Essentium3D.Storage.Model.MaterialManagment.BedSetup, BedDTO>()
                      .ForMember(D => D.Material, opt => opt.MapFrom(O => O.Material.Name))
                      .ForMember(D => D.Parameters, opt => opt.MapFrom(O => O.Parameters))
                      .ForMember(D => D.BedTypeID, opt => opt.MapFrom(O => O.BedType.Type))
                      .ForMember(D => D.BedType, opt => opt.MapFrom(O => O.BedType.Description));


            CreateMap<Essentium3D.Storage.Model.MaterialManagment.Canister, CanisterDTO>()
                      .ForMember(D => D.Material, opt => opt.MapFrom(O => O.Material == null ? null : O.Material.Name));

            CreateMap<Essentium3D.Storage.Model.MaterialManagment.ToolHead, ToolHeadDTO>()
                       .ForMember(D => D.Nozzle, opt => opt.MapFrom(O => O.Nozzle == null ? null : O.Nozzle.Name));


            CreateMap<Essentium3D.Storage.Model.MaterialManagment.PrinterModel, PrinterModelDTO>()
                      .ForMember(D => D.BedTypeID, opt => opt.MapFrom(O => O.BedType == null ? null : O.BedType.Type))
                      .ForMember(D => D.BedType, opt => opt.MapFrom(O => O.BedType == null ? null : O.BedType.Description));

            CreateMap<CanisterModel, CanisterDTO>();
            CreateMap<CanisterDTO, CanisterModel>();

            CreateMap<ToolHeadModel, ToolHeadDTO>();
            CreateMap<ToolHeadDTO, ToolHeadModel>();

            CreateMap<PrinterMaterialSetupConfiguration, PrinterModelDTO>();
            CreateMap<PrinterModelDTO, PrinterMaterialSetupConfiguration>();


        }
    }
}
