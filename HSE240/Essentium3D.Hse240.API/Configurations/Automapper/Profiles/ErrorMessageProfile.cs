using AutoMapper;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.API.Services.FileManager;
using Essentium3D.Storage.Model.Errors;
using Google.Protobuf.WellKnownTypes;

namespace Essentium3D.Hse240.API.Configurations.Automapper.Profiles
{
    public class ErrorMessageProfile : Profile
    {

        public ErrorMessageProfile()
        {
            CreateMap<RecoveryErrorStep, ErrorSteps>();
            CreateMap<RecoveryError, ErrorMessage>()
                            .ForMember(D => D.ErrorSteps, opt => opt.MapFrom(O => O.Steps));
        }
    }
}
