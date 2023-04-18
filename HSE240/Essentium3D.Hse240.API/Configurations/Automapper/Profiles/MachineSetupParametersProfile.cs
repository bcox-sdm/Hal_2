using AutoMapper;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Internal.Domain.Model;
using System.Linq;

namespace Essentium3D.Hse240.API.Configurations.Automapper.Profiles
{
    public class MachineSetupParametersProfile : Profile
    {
        public MachineSetupParametersProfile()
        {
            CreateMap<Essentium3D.Hse240.API.gRPC.HeadSetup, Essentium3D.Internal.Domain.Model.HeadSetup>();
            CreateMap<Essentium3D.Hse240.API.gRPC.BedSetup, Essentium3D.Internal.Domain.Model.BedSetup>();
            CreateMap<MachineSetupParameters, SetupParameters>();
            CreateMap<ValidateMetaDataResults, ValidateMetaDataResult>();
        }

    }
}
