using Essentium3D.Hse.Interfaces;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Repository;
using Microsoft.Extensions.DependencyInjection;
using Realms;
using Realms.Exceptions;
using System.Diagnostics;
using System.Text;
using Essentium3D.Storage.Model.MaterialManagment;

namespace Essentium3D.Hse240.API.Configurations.RealmDB
{
    public static class RealmDBConfiguration
    {
        [Obsolete("DB move To SQLite")]
        public static void AddRealm(this IServiceCollection services, IConfiguration configuration)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }

           
            services.AddScoped<Realm>(S => {
                string key = configuration.GetValue<string>("Realm:EncryptKey");
                var byteKey = Encoding.ASCII.GetBytes(key);
                var files = Directory.GetFiles(Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName), "db.realm");
                var config = new RealmConfiguration(files[0])
                {
                    EncryptionKey = byteKey,
                    SchemaVersion = 53
                   
                    
                };
                return Realm.GetInstance(config);
            });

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
            
        }
    }
}
