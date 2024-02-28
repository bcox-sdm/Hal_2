using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model.MaterialManagment;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Repository;
using Realms;
using System.Diagnostics;
using System.Text;
using Essentium3D.Storage.Context;
using Microsoft.Extensions.DependencyInjection;
using Essentium3D.Hse.Interfaces;
using Microsoft.EntityFrameworkCore;
using Essentium3D.Storage.Model.Errors;

namespace Essentium3D.Hse240.API.Configurations.DB
{
    public static class DBContextConfig
    {
        public static void AddDBContext(this IServiceCollection services, IConfiguration configuration)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }

            services.AddScoped<PrinterDBContext>(S => {
                return new PrinterDBContext(configuration);
            });
            services.AddScoped<DbContext>(x => (DbContext)x.GetRequiredService<PrinterDBContext>());


            //Repositories
            services.AddScoped<IRepository<LastExecutedStatus>, GenericRepository<LastExecutedStatus>>();
            services.AddScoped<IRepository<MaintenanceModeTable>, GenericRepository<MaintenanceModeTable>>();
            services.AddScoped<IRepository<PreHeatRanges>, GenericRepository<PreHeatRanges>>();
            services.AddScoped<IRepository<BedSetup>, GenericRepository<BedSetup>>();
            services.AddScoped<IRepository<ChamberSetup>, GenericRepository<ChamberSetup>>();
            services.AddScoped<IRepository<HeadSetup>, GenericRepository<HeadSetup>>();
            services.AddScoped<IRepository<Nozzle>, GenericRepository<Nozzle>>();
            services.AddScoped<IRepository<Material>, GenericRepository<Material>>();
            services.AddScoped<IRepository<BedType>, GenericRepository<BedType>>();
            services.AddScoped<IRepository<PrinterModel>, GenericRepository<PrinterModel>>();
            services.AddScoped<IRepository<PrintJob>, GenericRepository<PrintJob>>();
            services.AddScoped<IRepository<BedPlanarizationRanges>, GenericRepository<BedPlanarizationRanges>>();
            services.AddScoped<IRepository<PrinterGeneralConfigurations>, GenericRepository<PrinterGeneralConfigurations>>();

            services.AddScoped<IRepository<RecoveryValuesToCheck>, GenericRepository<RecoveryValuesToCheck>>();
            services.AddScoped<IRepository<RecoveryErrorFieldRule>, GenericRepository<RecoveryErrorFieldRule>>();
            services.AddScoped<IRepository<RecoveryError>, GenericRepository<RecoveryError>>();
        }
    }
}
