using AutoMapper;
using Essentium3D.Hse240.API.Services.FileManager;
using Google.Protobuf.WellKnownTypes;
using System.Reactive;
using YamlDotNet.Core.Tokens;

namespace Essentium3D.Hse240.API.Configurations.Automapper.Profiles
{
    public class FileManagerProfile : Profile
    {

        public FileManagerProfile() {
            
            CreateMap<Timestamp, DateTime>().ConvertUsing(x => x.ToDateTime());
            CreateMap< DateTime, Timestamp>().ConvertUsing(x => Timestamp.FromDateTime(x.ToUniversalTime()));
            CreateMap<Essentium3D.Hse240.API.gRPC.ItemGcode, FileManagersDetails>();
            CreateMap<FileManagersDetails,Essentium3D.Hse240.API.gRPC.ItemGcode>()
                                .ForMember(D=>D.Timestamp, opt => opt.MapFrom(O => O.LastUpdate))
                                .ForMember(D => D.SizeKB, opt => opt.MapFrom(O => O.Size / 1024)); 
        } 
    }
}
