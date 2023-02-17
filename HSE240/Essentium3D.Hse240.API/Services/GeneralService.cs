using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.Interfaces;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static Essentium3D.Hse240.API.gRPC.GeneralService;

namespace Essentium3D.Hse240.API.Services
{
    public class GeneralService : GeneralServiceBase
    {
        readonly IProduct _hse240;
        public GeneralService(IProduct hse240)
        {
            _hse240 = hse240;
        }
        public async override Task<gRPC.Version> GetVersion(Empty request, ServerCallContext context)
        {
            var versions = _hse240.GetVersions();
            return new gRPC.Version()
            {
                Controller = versions["Controller101"].ToString(),
            };

        }
    }
}
