using AutoMapper;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Internal.Domain.Model.DTO;
using Essentium3D.Storage.Context;
using Essentium3D.Storage.Model;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Realms.Sync.ErrorHandling;
using System.Reflection;
using System.Runtime.CompilerServices;
using static Essentium3D.Hse240.API.gRPC.GeneralService;


namespace Essentium3D.Hse240.API.Services
{
    public class GeneralService : GeneralServiceBase
    {
        private readonly IHseBase _hse240;
        private readonly IMapper _mapper;
        private readonly IPrinterMaterialSetupConfigurationService _printerMaterialSetupConfigurationService;
        private readonly IMaintenanceService _maintenanceService;
        private readonly PrinterDBContext _dbContext; 

        public GeneralService(IHseBase hse240, IMapper mapper, IPrinterMaterialSetupConfigurationService printerMaterialSetupConfigurationService, IMaintenanceService MaintenanceService, PrinterDBContext dbContext)
        {
            _hse240 = hse240;
            _mapper= mapper;
            _printerMaterialSetupConfigurationService = printerMaterialSetupConfigurationService;
            _maintenanceService = MaintenanceService;
            _dbContext = dbContext;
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

            var dbVersions = await this._dbContext.Database.GetAppliedMigrationsAsync();
            string dbverion= dbVersions.OrderByDescending(D=>D).FirstOrDefault().Split("_").FirstOrDefault();
            return new gRPC.ProductVersion()
            {
                Controller = versions.TryGetValue("Controller", out value) ? value.ToString() : new Version().ToString(),
                EssentiumFunction = versions.TryGetValue("EssentiumFunction", out value) ? value.ToString() : new Version().ToString(),
                FilamentFeed = versions.TryGetValue("FilamentFeed", out value) ? value.ToString() : new Version().ToString(),
                InterfaceBoard = versions.TryGetValue("InterfaceBoard", out value) ? value.ToString() : new Version().ToString(),
                IOBoard = versions.TryGetValue("IOBoard", out value) ? value.ToString() : new Version().ToString(),
                MaterialMaster = versions.TryGetValue("MaterialMaster", out value) ? value.ToString() : new Version().ToString(),
                UserPrograms = versions.TryGetValue("UserPrograms", out value) ? value.ToString() : new Version().ToString(),
                APIVersion = this.GetType().Assembly.GetName().Version.ToString(),
                DBVersion = dbverion
            };

        }

        public async override Task<gRPC.ConfigPath> GetConfigPath(Empty request, ServerCallContext context)
        {
            string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            return new gRPC.ConfigPath()
            {
                Path = _hse240.ConfigFilePath,
                APIPath = path,
                APILogsPath = Path.Combine(path, "Logs", "controllerLog.txt")
            };
        }

        //TODO: Move to StatusHse240.proto 
        public async override Task<gRPC.IOBoardStatus> GetIOBoardStatus(Empty request, ServerCallContext context)
        {
            gRPC.SafetyStatus safetyStatus;
            IHse240 hse = (_hse240 as IHse240);
            switch (hse.SafetyStatus)
            {
                case IOBoard.IOBoardLib.Enums.SafetyStatus.Normal:
                default:
                    safetyStatus = gRPC.SafetyStatus.Normal;
                    break;
                case IOBoard.IOBoardLib.Enums.SafetyStatus.OpenThermalFuse:
                    safetyStatus = gRPC.SafetyStatus.OpenThermalFuse;
                    break;
                case IOBoard.IOBoardLib.Enums.SafetyStatus.OpenThermostat:
                    safetyStatus = gRPC.SafetyStatus.OpenThermostat;
                    break;
                case IOBoard.IOBoardLib.Enums.SafetyStatus.OpenFrontDoor:
                    safetyStatus = gRPC.SafetyStatus.OpenFrontDoor;
                    break;
                case IOBoard.IOBoardLib.Enums.SafetyStatus.OpenLid:
                    safetyStatus = gRPC.SafetyStatus.OpenLid;
                    break;
                case IOBoard.IOBoardLib.Enums.SafetyStatus.OpenEStop:
                    safetyStatus = gRPC.SafetyStatus.OpenEstop;
                    break;
            }
            return new gRPC.IOBoardStatus()
            {
                SafetyChecks = safetyStatus,
                Heater1Temp = hse.IOBoardHeaterStatus.BedInTemperature,
                Heater2Temp = hse.IOBoardHeaterStatus.BedOutTemperature,
                Heater3Temp = hse.IOBoardHeaterStatus.IR1Temperature,
                Heater4Temp = hse.IOBoardHeaterStatus.IR2Temperature,

            };
        }

        public async override Task<PrinterMaterialSetupConfiguration> GetStorePrinterMaterialSetupConfiguration(Empty request, ServerCallContext context)
        {
            var result = await _printerMaterialSetupConfigurationService.Get();
            await _maintenanceService.PushCanisterStatus();
            return _mapper.Map<PrinterMaterialSetupConfiguration>(result);
        }

        public async override Task<PrinterMaterialSetupConfiguration> StorePrinterMaterialSetupConfiguration(PrinterMaterialSetupConfiguration request, ServerCallContext context)
        {
            var result = await _printerMaterialSetupConfigurationService.Save(_mapper.Map<PrinterModelDTO>(request));
            await _maintenanceService.PushCanisterStatus();
            return _mapper.Map<PrinterMaterialSetupConfiguration>(result);
        }

        public async override Task<ValidateMetaDataResult> ValidateMetaData(MachineSetupParameters request, ServerCallContext context)
        {
            var result = await _printerMaterialSetupConfigurationService.ValidateMetaData(_mapper.Map<SetupParameters>(request));
            var test = _mapper.Map<ValidateMetaDataResult>(result);
            return _mapper.Map<ValidateMetaDataResult>(result);
        }

    }
}
