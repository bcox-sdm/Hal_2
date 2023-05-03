using Bogus;
using Essentium3D.Storage.Model.MaterialManagment;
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

        private readonly Realm _dbContext;

        public DbContextGeneration(Realm dbContext) {
            _dbContext = dbContext;
        }
        public void SeedDB()
        {
            //var fakerNozzle = new Faker<Nozzle>()
            //        .RuleFor(D => D.Description, S => S.Name.FullName())
            //        .RuleFor(D => D.Name, S => S.Name.FirstName());

            //var fakerMaterial = new Faker<Material>()
            //     .RuleFor(D => D.Description, S => S.Name.FullName())
            //     .RuleFor(D => D.Name, S => S.Name.FirstName());

            //var fakerBedType = new Faker<BedType>()
            //     .RuleFor(D => D.Description, S => S.Name.FullName())
            //     .RuleFor(D => D.Type, S => S.Name.FirstName());

            //GeneratedCanister = new List<Canister>() {
            //    new Canister(){
            //        Index=0,
            //        NameIdentification="Canister0ToolHead0"
            //    },
            //    new Canister(){
            //        Index=1,
            //        NameIdentification="Canister1ToolHead0"
            //    },
            //    new Canister(){
            //        Index=0,
            //        NameIdentification="Canister0ToolHead1"
            //    },
            //    new Canister(){
            //        Index=1,
            //        NameIdentification="Canister1ToolHead1"
            //    },
            //};

            //GeneratedToolHead = new List<ToolHead>() {
            //     new ToolHead()
            //     {
            //         Id="ToolHead0_240",
            //         Name="ToolHead 1 (T0)",
            //         Index= 0
            //     },
            //     new ToolHead()
            //     {
            //         Id="ToolHead1_240",
            //         Name="ToolHead 1 (T0)",
            //         Index= 1
            //     }
            //};

            //GeneratedToolHead[0].Canisters.Add(GeneratedCanister[0]);
            //GeneratedToolHead[0].Canisters.Add(GeneratedCanister[1]);
            //GeneratedToolHead[1].Canisters.Add(GeneratedCanister[2]);
            //GeneratedToolHead[1].Canisters.Add(GeneratedCanister[3]);

            //GeneratedNozzle = fakerNozzle.Generate(GeneratedNozzles);
            //GeneratedMaterial = fakerMaterial.Generate(GeneratedMaterials);
            //GeneratedBedType = fakerBedType.Generate(GeneratedBedTypes);

            //GeneratedPrinterModel = new PrinterModel()
            //{
            //    Model = "240",
            //    Description = "HSE 240"
            //};

            //GeneratedPrinterModel.ToolHeads.Add(GeneratedToolHead[0]);
            //GeneratedPrinterModel.ToolHeads.Add(GeneratedToolHead[1]);

            //int index = 0;
            //GeneratedNozzle.ForEach(D =>
            //{
            //    D.Name = D.Name + index.ToString();
            //    index++;
            //}
            //);
            //index = 0;
            //GeneratedMaterial.ForEach(D =>
            //{
            //    D.Name = D.Name + index.ToString();
            //    index++;
            //}
            //);

            //index = 0;
            //GeneratedBedType.ForEach(D =>
            //{
            //    D.Type = D.Type + index.ToString();
            //    index++;
            //}
            //);

            //_dbContext.Write(() =>
            //{
            //    _dbContext.Add<Nozzle>(GeneratedNozzle);
            //    _dbContext.Add<Material>(GeneratedMaterial);
            //    _dbContext.Add<BedType>(GeneratedBedType);
            //    _dbContext.Add<Canister>(GeneratedCanister);
            //    _dbContext.Add<ToolHead>(GeneratedToolHead);
            //    _dbContext.Add<PrinterModel>(GeneratedPrinterModel);

            //    _dbContext.Add<HeadSetup>(new HeadSetup
            //    {
            //        Description = "Desc1",
            //        Material = GeneratedMaterial[0],
            //        Nozzle = GeneratedNozzle[0],
            //        Name = "Name1"


            //    });

            //    _dbContext.Add<HeadSetup>(new HeadSetup
            //    {
            //        Description = "Desc2",
            //        Material = GeneratedMaterial[3],
            //        Nozzle = GeneratedNozzle[0],
            //        Name = "Name2"


            //    });

            //    _dbContext.Add<BedSetup>(new BedSetup
            //    {
            //        Description = "BedDesc",
            //        Material = GeneratedMaterial[0],
            //        Name = "BedName"
            //    });

            //    _dbContext.Add<ChamberSetup>(new ChamberSetup
            //    {
            //        Material = GeneratedMaterial[0]
            //    });


            //    _dbContext.Add<HeadSetup>(new HeadSetup
            //    {
            //        Description = "Desc3",
            //        Material = GeneratedMaterial[0],
            //        Nozzle = GeneratedNozzle[3],
            //        Name = "Name3"


            //    });



            //});
        }

        public void SeedDB_MaterialConfiguration()
        {
            Random rn = new Random();
            _dbContext.Write(() =>
            {
                GeneratedPrinterModel.BedType= GeneratedBedType.FirstOrDefault();
                GeneratedToolHead.ForEach(th => { 
                   
                    th.Nozzle = GeneratedNozzle.ElementAt(rn.Next(0, GeneratedNozzle.Count()));
                });
                int materialIndex = rn.Next(0, GeneratedMaterial.Count());
                GeneratedCanister.ForEach(cn => {
                    cn.Material = GeneratedMaterial.ElementAt(materialIndex);
                });
            });
        }

        public void SeedDB_MaterialConfigurationDistinctMaterialOnCanister()
        {
            Random rn = new Random();
            _dbContext.Write(() =>
            {
                GeneratedPrinterModel.BedType = GeneratedBedType.FirstOrDefault();
                GeneratedToolHead.ForEach(th => {

                    th.Nozzle = GeneratedNozzle.ElementAt(rn.Next(0, GeneratedNozzle.Count()));
                });
                GeneratedCanister.ForEach(cn => {
                    cn.Material = GeneratedMaterial.ElementAt(rn.Next(0, GeneratedMaterial.Count()));
                });
            });
        }

    }
}
