using AutoMapper;
using Essentium3D.Hse240.API.Services.FileManager;
using Google.Protobuf.WellKnownTypes;

namespace Essentium3D.Hse240.API.Configurations.Automapper.Profiles
{
    public class FileManagerProfile : Profile
    {

        public FileManagerProfile() {
            CreateMap<Timestamp, DateTime>().ConvertUsing(x => x.ToDateTime());
            CreateMap< DateTime, Timestamp>().ConvertUsing(x => x.ToUniversalTime().ToTimestamp());
            CreateMap<Essentium3D.Hse240.API.gRPC.ItemGcode, FileManagersDetails>();
            CreateMap<FileManagersDetails,Essentium3D.Hse240.API.gRPC.ItemGcode>();
        } 
    }
}
