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
            CreateMap<Essentium3D.Hse240.API.gRPC.HeadSetup, Essentium3D.Internal.Domain.Model.HeadSetup>()
                .ForMember(D => D.Parameters, opt => opt.MapFrom(O => O.Parameters.ToDictionary(S => S.Key, S => S.Value)));
            CreateMap<Essentium3D.Hse240.API.gRPC.BedSetup, Essentium3D.Internal.Domain.Model.BedSetup>()
                .ForMember(D => D.Parameters, opt => opt.MapFrom(O => O.Parameters.ToDictionary(S => S.Key, S => S.Value)));
            CreateMap<MachineSetupParameters, SetupParameters>()
                .ForMember(D=>D.Chamber, opt=> opt.MapFrom(O=>O.Chamber.ToDictionary(S => S.Key, S => S.Value)));
            CreateMap<ValidationError, ValidationErrorMessage>();
            CreateMap<ValidateMetaDataResults, ValidateMetaDataResult>();
        }

    }
}
