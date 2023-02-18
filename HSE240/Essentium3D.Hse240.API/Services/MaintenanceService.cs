using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Interfaces;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Newtonsoft.Json.Linq;
using System.Runtime.CompilerServices;
using static Essentium3D.Hse240.API.gRPC.MaintenanceService;
using Essentium3D.Hse240.Models;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Internal.Domain.Model;

namespace Essentium3D.Hse240.API.Services
{
    public class MaintenanceService : MaintenanceServiceBase
    {
        readonly IProduct _hse240;
        readonly IMaintenanceService _service;
        public MaintenanceService(IProduct hse240, IMaintenanceService maintenanceService)
        {
            _service = maintenanceService;
            _hse240 = hse240;
        }

        /// <summary>
        /// GetVersion service
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public async override Task<Empty> Enter(EnterMode request, ServerCallContext context)
        {
            await _service.Enter((MaintenanceModes)request.Mode);
            return new Empty();

        }
    }
}
