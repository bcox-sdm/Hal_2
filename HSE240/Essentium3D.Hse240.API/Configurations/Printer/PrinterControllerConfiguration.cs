using Essentium3D.Hardware.Models;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Services;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model.Config;
using Essentium3D.Storage.ExternalServices;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Repository;
using Essentium3D.Support.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Stateless;
using Essentium3D.Hse240.API.Emulators;
using Essentium3D.Hse240.Services.EventProcessors;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Hse240.API.Services.FileManager;
using Essentium3D.Hse240.API.Services.BedMappingGraph;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.Hse240.API.Services.SnapShot;
using Essentium3D.Gnode;

namespace Essentium3D.Hse240.API.Configurations.Printer
{
    public static class PrinterControllerConfiguration
    {

      
        public static void AddPrinterHandlers(this IServiceCollection services, IConfiguration configuration)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }
            services.AddSingleton<IProduct, Essentium3D.Hse240.Models.Hse240>();
            services.AddSingleton<IHseBase>(x => (IHseBase)x.GetRequiredService<IProduct>());
            services.AddSingleton<IHse240>(x => (IHse240)x.GetRequiredService<IProduct>());
            services.AddSingleton<IWorkflowFlags>(x => (IWorkflowFlags)x.GetRequiredService<IProduct>());
            services.AddSingleton<IHse240Peripherals>(x => (IHse240Peripherals)x.GetRequiredService<IProduct>());


            //State Machine
    
            var stateMachine = new StateMachineIsolated();
            stateMachine.Fire(MainTrigger.INITIALIZED);
            services.AddSingleton<IStateMachineIsolated>(stateMachine);

            //State Services
            services.AddScoped<IPrinterStartupService, PrinterStartupService>();
            services.AddScoped<IMaintenanceService, MaintenanceServiceHandler>();
            services.AddScoped<IPrintService, PrintService>();
            services.AddScoped<IMaterialManagmentService, MaterialManagmentService>();
            services.AddScoped<IPrinterMaterialSetupConfigurationService, PrinterMaterialSetupConfigurationService>();
            services.AddScoped<IRecoveryService, RecoveryService>();
            services.AddScoped<IMaterialConfigurationService, MaterialConfigurationService>();
            services.AddScoped<IAdvanceService, AdvanceService>();

            
            //Material Managment Service
            string MaterialManagmentAPIURL = configuration.GetValue<string>("MaterialManagment:URLBase");
            services.AddScoped<System.Net.Http.HttpClient>();
            services.AddScoped<MaterialManagmentAPI>(x => new MaterialManagmentAPI(MaterialManagmentAPIURL, x.GetRequiredService<System.Net.Http.HttpClient>()));


            //Override FLows
            services.AddSingleton<OverrideFlows>();

            //Critical Event Processor
            services.AddSingleton<AllEventsProcessor>();

            //CancelationToken Source
           
            services.AddSingleton<TokenHandler>();

            //review if we need to use Emulator
            bool SerialPwmDeviceV1Emulator = configuration.GetValue<bool>("OverrideFlows:SerialPwmDeviceV1");
            if (SerialPwmDeviceV1Emulator)
            {
                SerialPwmDeviceV1.ForceCommunicationHandler(new SerialPwmDeviceV1Emulator());
                IoBoardV1.ForceCommunicationHandler(new IOBoardV1Emulator());
            }


            //Vacuum Event Processor
            services.AddSingleton<VacuumService>();


            // Status Light Event Processor
            services.AddSingleton<StateLightsService>();

            //FileManager Handler
            services.AddScoped<IFileManagerHandler, FileManagerHandler>();


            //Graph
            services.AddScoped<IBedMappingGraph, BedMappingGraph>();

            //Light TurnOff Event Processor
            services.AddSingleton<LightService>();

            //Snapshot
            services.AddScoped<ISnapshotHandler, SnapshotHandler>();
            services.AddScoped<IRecoveryErrorMessageService, RecoveryErrorMessageService>();

            //Metadata 
            services.AddScoped<GnodeFactory>();

        }
    }
}
