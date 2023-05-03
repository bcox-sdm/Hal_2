using Bogus;
using Essentium3D.Storage.Context;
using Essentium3D.Storage.Model.MaterialManagment;
using Microsoft.EntityFrameworkCore;
using MoreLinq;
using Realms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Test.HSE240.Services
{
    public class DbContextGeneration
    {
        public const int GeneratedNozzles = 15;
        public const int GeneratedMaterials = 18;
        public const int GeneratedBedTypes = 5;

        public List<Nozzle> GeneratedNozzle;
        public List<Material> GeneratedMaterial;
        public List<BedType> GeneratedBedType;
        public List<Canister> GeneratedCanister;
        public List<ToolHead> GeneratedToolHead;
        public PrinterModel GeneratedPrinterModel;

        private readonly PrinterDBContext _dbContext;

        public DbContextGeneration(PrinterDBContext dbContext)
        {
            _dbContext = dbContext;
        }


        public void SeedDB_MaterialConfiguration()
        {
            Random rn = new Random();
            GeneratedPrinterModel = _dbContext.PrinterModels.Include(D => D.BedType).FirstOrDefault();
            GeneratedPrinterModel.BedType = _dbContext.BedTypes.FirstOrDefault();
            GeneratedToolHead = _dbContext.ToolHeads.ToList();
            GeneratedNozzle = _dbContext.Nozzles.ToList();
            GeneratedMaterial = _dbContext.Materials.ToList();
            GeneratedCanister = _dbContext.Canisters.ToList();


            GeneratedToolHead.ForEach(th =>
            {
                th.Nozzle = GeneratedNozzle.ElementAt(rn.Next(0, GeneratedNozzle.Count()));
            });
            int materialIndex = rn.Next(0, GeneratedMaterial.Count());
            GeneratedCanister.ForEach(cn =>
            {
                cn.Material = GeneratedMaterial.ElementAt(materialIndex);
            });

            _dbContext.SaveChanges();

        }

        public void SeedDB_MaterialConfigurationDistinctMaterialOnCanister()
        {
            Random rn = new Random();
            GeneratedPrinterModel = _dbContext.PrinterModels.Include(D => D.BedType).FirstOrDefault();
            GeneratedPrinterModel.BedType = _dbContext.BedTypes.FirstOrDefault();
            GeneratedToolHead = _dbContext.ToolHeads.ToList();
            GeneratedNozzle = _dbContext.Nozzles.ToList();
            GeneratedMaterial = _dbContext.Materials.ToList();
            GeneratedCanister = _dbContext.Canisters.ToList();

            GeneratedToolHead.ForEach(th =>
            {

                th.Nozzle = GeneratedNozzle.ElementAt(rn.Next(0, GeneratedNozzle.Count()));
            });
            GeneratedCanister.ForEach(cn =>
            {
                cn.Material = GeneratedMaterial.ElementAt(rn.Next(0, GeneratedMaterial.Count()));
            });
            _dbContext.SaveChanges();
        }

    }
}
