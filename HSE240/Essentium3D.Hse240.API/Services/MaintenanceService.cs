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
        readonly IMaintenanceService _serviceHandler;
        public MaintenanceService(IProduct hse240, IMaintenanceService maintenanceService)
        {
            _serviceHandler = maintenanceService;
            _hse240 = hse240;
        }

        /// <summary>
        /// Enter Maintenance Service
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public async override Task<Empty> Enter(EnterMode request, ServerCallContext context)
        {
            await _serviceHandler.Enter((MaintenanceModes)request.Mode);
            return new Empty();

        }

        /// <summary>
        /// Exit Maintenance Service
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public async override Task<Empty> Exit(Empty request, ServerCallContext context)
        {
            await _serviceHandler.Exit();
            return new Empty();
        }

        /// <summary>
        /// Cancel Processes on Maintenance Service
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public async override Task<Empty> Cancel(Empty request, ServerCallContext context)
        {
            await _serviceHandler.Cancel();
            return new Empty();
        }

        /// <summary>
        /// Close Door on Maintenance Service
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public async override Task<Empty> CloseDoor(Empty request, ServerCallContext context)
        {
            await _serviceHandler.CloseDoor();
            return new Empty();
        }

        /// <summary>
        /// Open Door on Maintenance Service
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public async override Task<Empty> OpenDoor(Empty request, ServerCallContext context)
        {
            await _serviceHandler.OpenDoor();
            return new Empty();
        }
    }
}
