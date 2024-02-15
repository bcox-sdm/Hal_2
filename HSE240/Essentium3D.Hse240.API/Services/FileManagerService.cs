using AutoMapper;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.API.Services.FileManager;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using NLog.Config;
using static Essentium3D.Hse240.API.gRPC.FileManagerService;

namespace Essentium3D.Hse240.API.Services
{
    public class FileManagerService : FileManagerServiceBase
    {
        private readonly IFileManagerHandler _fileManagerHandler;
        private readonly IMapper _mapper;
        public FileManagerService(IFileManagerHandler fileManagerHandler
                                  , IMapper mapper)
        {
            _fileManagerHandler = fileManagerHandler;
            _mapper = mapper;
        }



        public async override Task<ListGcodes> GetSources(Empty request, ServerCallContext context)
        {
            ListGcodes result = new ListGcodes();
            var sources = _fileManagerHandler.GetSources();
            result.Gcodes.AddRange(_mapper.Map<List<ItemGcode>>(sources));
            return result;
        }

        public async override Task<ListGcodes> GetChilds(GetChildsMessage request, ServerCallContext context)
        {
            ListGcodes result = new ListGcodes();
            var sources =await _fileManagerHandler.GetChilds(request.ParentId,request.Filter);
            result.Gcodes.AddRange(_mapper.Map<List<ItemGcode>>(sources));
            var test = new ItemGcode();
            return result;

        }

        public async override Task<Empty> ChangeName(ChangeNameRequest request, ServerCallContext context)
        {
            await _fileManagerHandler.ChangeName(request.Id,request.NewName);
            return new Empty(); 
        }

        public async override Task<Empty> Delete(ItemGcodeID request, ServerCallContext context)
        {
            await _fileManagerHandler.Delete(request.Id);
            return new Empty();
        }

    }
}
