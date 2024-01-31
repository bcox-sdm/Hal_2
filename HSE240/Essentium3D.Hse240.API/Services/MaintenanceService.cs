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
using Microsoft.AspNetCore.HttpOverrides;
using System.Xml.Serialization;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Hse240.API.Services.BedMappingGraph;
using Google.Protobuf;

namespace Essentium3D.Hse240.API.Services
{
    public class MaintenanceService : MaintenanceServiceBase
    {
        readonly IMaintenanceService _serviceHandler;
        private readonly IObservable<SwapToolHeadStatus> _observableSwapToolHeadStatus;
        private readonly TokenHandler _cancellationTokenSource;
        private readonly IBedMappingGraph _BedMappingGraph;
        public MaintenanceService(IMaintenanceService maintenanceService, ObserversList observableStatus, TokenHandler cancellationTokenSource, IBedMappingGraph BedMappingGraph)
        {
            _serviceHandler = maintenanceService;
            _observableSwapToolHeadStatus = observableStatus.GetObservable<SwapToolHeadStatus>();
            _cancellationTokenSource = cancellationTokenSource;
            _BedMappingGraph = BedMappingGraph;
        }

        /// <summary>
        /// Enter Maintenance Service
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public async override Task<Empty> Enter(EnterMode request, ServerCallContext context)
        {

            using CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(context.CancellationToken, _cancellationTokenSource.GetValidToken().Token);
            await _serviceHandler.Enter((MaintenanceModes)request.Mode, linkedCts.Token);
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
            using CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(context.CancellationToken, _cancellationTokenSource.GetValidToken().Token);
            await _serviceHandler.Exit(linkedCts.Token);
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
            _serviceHandler.Cancel(_cancellationTokenSource.GetValidToken());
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
            _serviceHandler.CloseDoor();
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
            _serviceHandler.OpenDoor();
            return new Empty();
        }

        /// <summary>
        /// Set the new file to be printed
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public async override Task<Empty> SelectFile(SelectFileMsg request, ServerCallContext context)
        {
            _serviceHandler.SelectFile(request.FileName);
            return new Empty();
        }

        /// <summary>
        /// Extracts the metadata from the desired file
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public async override Task<MachineSetupParameters> GetMetaData(SelectFileMsg request, ServerCallContext context)
        {
            SetupParameters setup = _serviceHandler.ExtractMetaData(request.FileName);

            if (setup == null)
            {
                return new MachineSetupParameters();
            }

            var response = new MachineSetupParameters();
            response.Bed = new gRPC.BedSetup();
            foreach (var param in setup.Bed.Parameters)
            {
                response.Bed.Parameters.Add(new KeyValue() { Key = param.Key, Value = param.Value });
            };
            foreach (var param in setup.Chamber)
            {
                response.Chamber.Add(new KeyValue() { Key = param.Key, Value = param.Value });
            };
            foreach (var head in setup.Heads)
            {

                response.Heads.Add(new gRPC.HeadSetup()
                {
                    Material = head.Material,
                    Nozzle = head.Nozzle,
                });
                foreach (var param in head.Parameters)
                {
                    response.Heads.Last().Parameters.Add(new KeyValue() { Key = param.Key, Value = param.Value });
                };
            }

            return response;
        }

        /// <summary>
        /// Service to Start Calibration routine
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public async override Task<Empty> StartCalibration(Empty request, ServerCallContext context)
        {
            using CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(context.CancellationToken, _cancellationTokenSource.GetValidToken().Token);
            await _serviceHandler.CalibrateMachine(linkedCts.Token);
            return new Empty();
        }

        public async override Task<Empty> StopCalibration(Empty request, ServerCallContext context)
        {
            _serviceHandler.StopCalibrateMachine();
            return new Empty();
        }

        /// <summary>
        /// Service to set chamber temperature
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public async override Task<Empty> SetChamberTemperature(TemperatureRequest request, ServerCallContext context)
        {
            var task = Task.Run(() => _serviceHandler.SetChamberTemperature(request.Temperature));
            await task;
            return new Empty();
        }


        /// <summary>
        /// Service to set bed temperature
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public async override Task<Empty> SetBedTemperature(TemperatureRequest request, ServerCallContext context)
        {
            var task = Task.Run(() => _serviceHandler.SetBedTemperature(request.Temperature));
            await task;
            return new Empty();
        }


        /// <summary>
        /// Service to set bed temperature
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public async override Task<Empty> SetNozzleTemperature(TemperatureRequest request, ServerCallContext context)
        {
            var task = Task.Run(() => _serviceHandler.SetNozzleTemperature(request.Temperature, request.Id));
            await task;
            return new Empty();
        }

        public async override Task SwapNozzlePrepareToolHead(SwapNozzlePrepareToolHeadMessage request, IServerStreamWriter<SwapNozzlePrepareToolHeadStatusMessage> responseStream, ServerCallContext context)
        {
            var subscription = _observableSwapToolHeadStatus.Subscribe(async s =>
            {
                try
                {
                    if (!context.CancellationToken.IsCancellationRequested)
                    {

                        await responseStream.WriteAsync(new SwapNozzlePrepareToolHeadStatusMessage
                        {
                            Status = s.Status,
                            Percentage = s.Percentage
                        });
                    }
                }
                catch { }
            });
            using CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(context.CancellationToken, _cancellationTokenSource.GetValidToken().Token);
            try
            {
                await _serviceHandler.SwapNozzlePrepareToolHead(request.ToolHead, linkedCts.Token);
            }
            finally
            {
                subscription.Dispose();
            }
        }

        public async override Task<Empty> EndSwapNozzleToolHead(SwapNozzlePrepareToolHeadMessage request, ServerCallContext context)
        {
            using CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(context.CancellationToken, _cancellationTokenSource.GetValidToken().Token);
            await _serviceHandler.EndSwapNozzlePrepareToolHead(request.ToolHead, request.Nozzle, linkedCts.Token);
            return new Empty();
        }


        public async override Task<Empty> UnloadCanister(LoadUnloadCanisterMessage request, ServerCallContext context)
        {
            using CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(context.CancellationToken, _cancellationTokenSource.GetValidToken().Token);
            await _serviceHandler.UnloadRoutine(request.Canister, linkedCts.Token);
            return new Empty();
        }

        public async override Task<Empty> LoadCanister(LoadUnloadCanisterMessage request, ServerCallContext context)
        {
            using CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(context.CancellationToken, _cancellationTokenSource.GetValidToken().Token);
            await _serviceHandler.LoadRoutine(request.Canister, linkedCts.Token);
            return new Empty();
        }

        public async override Task<Empty> PurgeCanister(LoadUnloadCanisterMessage request, ServerCallContext context)
        {
            using CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(context.CancellationToken, _cancellationTokenSource.GetValidToken().Token);
            await _serviceHandler.LoadRoutine(request.Canister, linkedCts.Token, true);
            return new Empty();
        }

        public async override Task<Empty> ReplaceSpool(ReplaceSpoolMessage request, ServerCallContext context)
        {
            using CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(context.CancellationToken, _cancellationTokenSource.GetValidToken().Token);
            await _serviceHandler.ReplaceSpool(request.Canister, request.Material, linkedCts.Token);
            return new Empty();
        }

        public async override Task<Empty> ConfigureControllerWithPrinterConfiguration(Empty request, ServerCallContext context)
        {
            await _serviceHandler.ConfigureControllerWithPrinterConfiguration();
            return new Empty();
        }

        public async override Task<Empty> InitializeCanisters(Empty request, ServerCallContext context)
        {
            await _serviceHandler.InitializeCanisters();
            return new Empty();
        }

        public async override Task<Empty> StopCanisters(LoadUnloadCanisterMessage request, ServerCallContext context)
        {

            _serviceHandler.StopCanisters(request.Canister);
            return new Empty();
        }

        public async override Task<SvgBedMappingMessage> GetSvgBedMapping(ToolHeadMessage request, ServerCallContext context)
        {
            using MemoryStream stream = new MemoryStream();
            _BedMappingGraph.GenerateSvg(request.ToolHead, stream);
            SvgBedMappingMessage result = new SvgBedMappingMessage();
            var array = stream.ToArray();
            byte[] Result = array.Skip(3).ToArray();
            result.Svg = ByteString.CopyFrom(Result);
            return result;
        }

    }
}
