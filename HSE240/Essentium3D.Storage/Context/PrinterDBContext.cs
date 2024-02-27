using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Model.MaterialManagment;
using Essentium3D.Storage.Context.DataConfig;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using Essentium3D.Storage.Model.Errors;

namespace Essentium3D.Storage.Context
{
    public class PrinterDBContext : DbContext
    {

        private readonly string _DbPath;
        private readonly string _connection;

        #region DbSets
        public DbSet<PreHeatRanges> PreHeatRanges { get; set; }
        public DbSet<MaintenanceModeTable> MaintenanceModeTables { get; set; }
        public DbSet<LastExecutedStatus> LastExecutedStatus { get; set; }
        public DbSet<ToolHead> ToolHeads { get; set; }
        public DbSet<PrinterModel> PrinterModels { get; set; }
        public DbSet<Nozzle> Nozzles { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<HeadSetupParameter> HeadSetupParameters { get; set; }
        public DbSet<HeadSetup> HeadSetups { get; set; }
        public DbSet<ChamberSetupParameter> ChamberSetupParameters { get; set; }
        public DbSet<ChamberSetup> ChamberSetups { get; set; }
        public DbSet<Canister> Canisters { get; set; }
        public DbSet<BedType> BedTypes { get; set; }
        public DbSet<BedSetupParameter> BedSetupParameters { get; set; }
        public DbSet<BedSetup> BedSetups { get; set; }
        public DbSet<PrintJob> PrintJobs { get; set; }
        public DbSet<BedPlanarizationRanges> BedPlanarizationRanges { get; set; }


        public DbSet<RecoveryError> RecoveryErrors { get; set; }
        public DbSet<RecoveryErrorStep> RecoveryErrorSteps { get; set; }
        public DbSet<RecoveryErrorFieldRule> RecoveryErrorFieldRules { get; set; }

        public DbSet<RecoveryValuesToCheck> RecoveryValuesToChecks { get; set; }

        public DbSet<PrinterGeneralConfigurations> PrinterGeneralConfigurations { get; set; }

        #endregion

        public PrinterDBContext()
        {
            var folder = Environment.SpecialFolder.LocalApplicationData;
            var path = Environment.GetFolderPath(folder);
            _DbPath = System.IO.Path.Join(path, "Printer.db");
            _connection = $"Data Source={_DbPath};";
        }
        public PrinterDBContext(IConfiguration configuration)
        {
            var folder = Environment.SpecialFolder.LocalApplicationData;
            var path = Environment.GetFolderPath(folder);
            var essentiumFodler = System.IO.Path.Join(path, "Essentium");
            System.IO.Directory.CreateDirectory(essentiumFodler);


            _DbPath = System.IO.Path.Join(path, "Essentium", "Printer.db");
            var password = configuration.GetValue<string>("SqlLite:EncryptKey");
            _connection = $"Data Source={_DbPath};Password={password}";
        }

        public PrinterDBContext(string connection)
        {
            _connection = connection;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite(_connection);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.AddPreHeatRanges();
            modelBuilder.AddMaintenanceMode();
            modelBuilder.AddPrinterModels();
            modelBuilder.AddMaterialManagment();
            modelBuilder.AddBedPlanarizationRanges();
            modelBuilder.AddPrinterGeneralConfigurations();
            modelBuilder.AddRecoveryErrors();
        }
    }
}
