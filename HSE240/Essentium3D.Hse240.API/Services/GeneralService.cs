using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Interfaces;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Newtonsoft.Json.Linq;
using System.Runtime.CompilerServices;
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

        /// <summary>
        /// GetVersion service
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public async override Task<gRPC.ProductVersion> GetVersion(Empty request, ServerCallContext context)
        {
            var versions = _hse240.GetVersions();
            Version value;
            return new gRPC.ProductVersion()
            {
                Controller = versions.TryGetValue("Controller", out value) ? value.ToString() : new Version().ToString(),
                EssentiumFunction = versions.TryGetValue("EssentiumFunction", out value) ? value.ToString() : new Version().ToString(),
                FilamentFeed = versions.TryGetValue("FilamentFeed", out value) ? value.ToString() : new Version().ToString(),
                InterfaceBoard = versions.TryGetValue("InterfaceBoard", out value) ? value.ToString() : new Version().ToString(),
                IOBoard = versions.TryGetValue("IOBoard", out value) ? value.ToString() : new Version().ToString(),
                MaterialMaster = versions.TryGetValue("MaterialMaster", out value) ? value.ToString() : new Version().ToString(),
                UserPrograms = versions.TryGetValue("UserPrograms", out value) ? value.ToString() : new Version().ToString(),
            };

        }

        public async override Task<gRPC.ConfigPath> GetConfigPath(Empty request, ServerCallContext context)
        {
            return new gRPC.ConfigPath()
            {
                Path = _hse240.ConfigFilePath,
            };
        }
    }
}
