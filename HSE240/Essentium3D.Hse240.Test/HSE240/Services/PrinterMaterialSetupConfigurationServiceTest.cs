using AutoMapper;
using Bogus;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.API.Configurations.Automapper.Profiles;
using Essentium3D.Hse240.Error;
using Essentium3D.Hse240.Services;
using Essentium3D.Hse240.Test.Attributes;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Internal.Domain.Model.DTO;
using Essentium3D.Storage.Context;
using Essentium3D.Storage.Model.MaterialManagment;
using Essentium3D.Storage.Repository;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MoreLinq;
using Realms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Test.HSE240.Services
{
    [RealmDBCleanUpAttribute]
    public class PrinterMaterialSetupConfigurationServiceTest
    {
        private readonly PrinterDBContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IRepository<PrinterModel> _repository;
        private readonly IRepository<BedType> _repositoryBedType;
        private readonly IRepository<Material> _repositoryMaterial;
        private readonly IRepository<Nozzle> _repositoryNozzle;

        private readonly DbContextGeneration _dbGenerator;
        private readonly Random _rnd;
       private string connectionString = $"DataSource={Guid.NewGuid().ToString()};mode=memory;cache=shared";
        private SqliteConnection keepAliveConnection;
        public PrinterMaterialSetupConfigurationServiceTest()
        {

            keepAliveConnection = new SqliteConnection(connectionString);
            keepAliveConnection.Open();

            _dbContext = new PrinterDBContext(connectionString);
            _dbContext.Database.EnsureCreated();

            var configMapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MaterialManagmentProfile>();
            });
            _mapper = configMapper.CreateMapper();
            _repository = new GenericRepository<PrinterModel>(_dbContext);
            _repositoryBedType = new GenericRepository<BedType>(_dbContext);
            _repositoryMaterial = new GenericRepository<Material>(_dbContext);
            _repositoryNozzle = new GenericRepository<Nozzle>(_dbContext);
            _dbGenerator = new DbContextGeneration(_dbContext);
            //_dbGenerator.SeedDB();
            _rnd = new Random();
        }

        private PrinterMaterialSetupConfigurationService GenerateObject()
        {
            return new PrinterMaterialSetupConfigurationService(_repository, _repositoryBedType, _repositoryMaterial, _repositoryNozzle, _mapper);
        }

        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 

            //Act 
            var obj = GenerateObject();

            //Assert
            obj.Should().NotBeNull();
        }


        [Fact]
        public async Task Save_ShouldRise_ArgumentNullException_printerModelDTO()
        {
            //Arrange 
            var obj = GenerateObject();

            PrinterModelDTO parameter = null;
            var action = new Func<Task>(async () => await obj.Save(parameter));
            //Act 

            (await action.Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("printerModelDTO");

            //Assert

        }

        [Fact]
        public async Task Save_ShouldRise_ArgumentNullException_ToolHeads()
        {
            //Arrange 
            var obj = GenerateObject();

            PrinterModelDTO parameter = new PrinterModelDTO();
            var action = new Func<Task>(async () => await obj.Save(parameter));
            //Act 

            (await action.Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("ToolHeads");

            //Assert

        }

        [Fact]
        public async Task Save_ShouldRise_ArgumentNullException_ToolHeads_WithEmptyArray()
        {
            //Arrange 
            var obj = GenerateObject();

            PrinterModelDTO parameter = new PrinterModelDTO();
            parameter.ToolHeads = new List<ToolHeadDTO>();
            var action = new Func<Task>(async () => await obj.Save(parameter));
            //Act 

            (await action.Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("ToolHeads");

            //Assert

        }

        private PrinterModelDTO GetPrinterModelDTO(int IndexComplex)
        {

            var toolHead = new ToolHeadDTO()
            {
                ID = "ToolHead0_240",
                Name = "ToolHead 1 (T0)",
                Index = 0,

            };
            var toolHead2 = new ToolHeadDTO()
            {
                ID = "ToolHead1_240",
                Name = "ToolHead 2 (T1)",
                Index = 1,
            };

            if (IndexComplex >= 1)
            {
                toolHead.Canisters = new List<CanisterDTO>();
                toolHead2.Canisters = new List<CanisterDTO>();
            }

            if (IndexComplex >= 2)
            {
                toolHead.Canisters = new List<CanisterDTO>()
                {
                    new CanisterDTO()
                    {
                        Index=0,
                        NameIdentification="Canister0ToolHead0"
                    },
                    new CanisterDTO()
                    {
                        Index=1,
                        NameIdentification="Canister1ToolHead0"
                    }
                };
                toolHead2.Canisters = new List<CanisterDTO>()
                {
                    new CanisterDTO()
                    {
                        Index=0,
                        NameIdentification="Canister0ToolHead1"
                    },
                    new CanisterDTO()
                    {
                        Index=1,
                        NameIdentification="Canister1ToolHead1"
                    }
                };
            }

            if (IndexComplex >= 3)
            {
                toolHead.Nozzle = "GEN_V_0.8_Error";
                toolHead2.Nozzle = "GEN_V_0.8_Error3";
            }

            if (IndexComplex >= 4)
            {
                toolHead.Canisters[0].Material = "HTN_CF_Error";
            }

            var printerModelDTO = new PrinterModelDTO();

            if (IndexComplex >= 5)
            {
                var bedTypes = _dbContext.BedTypes.ToList();
                printerModelDTO.BedTypeID = bedTypes[_rnd.Next(0, bedTypes.Count())].Type;
            }

            if (IndexComplex >= 6)
            {
                var nozzles = _dbContext.Nozzles.ToList();
                toolHead.Nozzle = nozzles[_rnd.Next(0, nozzles.Count())].Name;
                toolHead2.Nozzle = nozzles[_rnd.Next(0, nozzles.Count())].Name;


            }

            if (IndexComplex >= 7)
            {
                var materials = _dbContext.Materials.ToList();
                toolHead.Canisters[0].Material = materials[_rnd.Next(0, materials.Count())].Name;
                toolHead.Canisters[1].Material = materials[_rnd.Next(0, materials.Count())].Name;
                toolHead2.Canisters[0].Material = materials[_rnd.Next(0, materials.Count())].Name;
                toolHead2.Canisters[1].Material = materials[_rnd.Next(0, materials.Count())].Name;


            }

            if (IndexComplex >= 8)
            {
                var materials = _dbContext.Materials.ToList();
                toolHead.Canisters[0].Material = materials[_rnd.Next(0, materials.Count())].Name;
                toolHead.Canisters[1].Material = string.Empty;
                toolHead2.Canisters[0].Material = materials[_rnd.Next(0, materials.Count())].Name;
                toolHead2.Canisters[1].Material = null;


            }


            printerModelDTO.ToolHeads = new List<ToolHeadDTO>
            {
                toolHead,
                toolHead2
            };

            return printerModelDTO;
        }

        [Fact]
        public async Task Save_ShouldRise_ArgumentNullException_Canisters()
        {
            //Arrange 
            var obj = GenerateObject();

            PrinterModelDTO parameter = GetPrinterModelDTO(0);

            var action = new Func<Task>(async () => await obj.Save(parameter));
            //Act 

            (await action.Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("Canisters");

            //Assert

        }

        [Fact]
        public async Task Save_ShouldRise_ArgumentNullException_Canisters_WithEmptyArray()
        {
            //Arrange 
            var obj = GenerateObject();

            PrinterModelDTO parameter = GetPrinterModelDTO(1);

            var action = new Func<Task>(async () => await obj.Save(parameter));
            //Act 

            (await action.Should().ThrowAsync<ArgumentNullException>()).Which.ParamName.Should().Be("Canisters");

            //Assert

        }

        [Fact]
        public async Task Save_ShouldRise_ArgumentNullException_70013()
        {
            //Arrange 
            var obj = GenerateObject();

            PrinterModelDTO parameter = GetPrinterModelDTO(2);

            var action = new Func<Task>(async () =>  await obj.Save(parameter));
            //Act 

            (await action.Should().ThrowAsync<EssentiumHSE240Exception>()).Which.ErrorCode.Should().Be(70013);

            //Assert

        }

        [Fact(Skip = "Now we can set empty materials on the canisters")]
        public async Task Save_ShouldRise_ArgumentNullException_70014()
        {
            //Arrange 
            var obj = GenerateObject();

            PrinterModelDTO parameter = GetPrinterModelDTO(3);

            var action = new Func<Task>(async () => await obj.Save(parameter));
            //Act 

            (await action.Should().ThrowAsync<EssentiumHSE240Exception>()).Which.ErrorCode.Should().Be(70014);

            //Assert

        }

        [Fact]
        public async Task Save_ShouldRise_ArgumentNullException_70015()
        {
            //Arrange 
            var obj = GenerateObject();

            PrinterModelDTO parameter = GetPrinterModelDTO(4);

            var action = new Func<Task>(async () => await obj.Save(parameter));
            //Act 

            (await action.Should().ThrowAsync<EssentiumHSE240Exception>()).Which.ErrorCode.Should().Be(70015);

            //Assert

        }

        [Fact]
        public async Task Save_ShouldRise_ArgumentNullException_70016()
        {
            //Arrange 
            var obj = GenerateObject();

            PrinterModelDTO parameter = GetPrinterModelDTO(5);

            var action = new Func<Task>(async () => await obj.Save(parameter));
            //Act 

            (await action.Should().ThrowAsync<EssentiumHSE240Exception>()).Which.ErrorCode.Should().Be(70016);

            //Assert

        }

        [Fact]
        public async Task Save_ShouldRise_ArgumentNullException_70017()
        {
            //Arrange 
            var obj = GenerateObject();

            PrinterModelDTO parameter = GetPrinterModelDTO(6);

            var action = new Func<Task>(async () => await obj.Save(parameter));
            //Act 

            (await action.Should().ThrowAsync<EssentiumHSE240Exception>()).Which.ErrorCode.Should().Be(70017);

            //Assert

        }


        [Fact]
        public async Task Save_WorkProperly()
        {
            //Arrange 
            var obj = GenerateObject();

            PrinterModelDTO expectedResult = GetPrinterModelDTO(7);
            expectedResult.Model = "240";
            expectedResult.Description = "HSE 240";


            PrinterModelDTO parameter = GetPrinterModelDTO(7);

            //Act 
            var result = await obj.Save(parameter);

            //Assert
            result.Model.Should().Be("240");
            result.Description.Should().Be("HSE 240");

            result.BedType.Should().Be(result.BedType);

            result.ToolHeads[0].Nozzle.Should().Be(result.ToolHeads[0].Nozzle);
            result.ToolHeads[1].Nozzle.Should().Be(result.ToolHeads[1].Nozzle);

            result.ToolHeads[0].Canisters[0].Material.Should().Be(result.ToolHeads[0].Canisters[0].Material);
            result.ToolHeads[0].Canisters[1].Material.Should().Be(result.ToolHeads[0].Canisters[1].Material);
            result.ToolHeads[1].Canisters[0].Material.Should().Be(result.ToolHeads[1].Canisters[0].Material);
            result.ToolHeads[1].Canisters[1].Material.Should().Be(result.ToolHeads[1].Canisters[1].Material);
        }

        [Fact]
        public async Task Save_WorkProperly_WithSomeMateriaslOnNullValue()
        {
            //Arrange 
            var obj = GenerateObject();

            PrinterModelDTO expectedResult = GetPrinterModelDTO(7);
            expectedResult.Model = "240";
            expectedResult.Description = "HSE 240";


            PrinterModelDTO parameter = GetPrinterModelDTO(8);

            //Act 
            var result = await obj.Save(parameter);

            //Assert
            result.Model.Should().Be("240");
            result.Description.Should().Be("HSE 240");

            result.BedType.Should().Be(result.BedType);

            result.ToolHeads[0].Nozzle.Should().Be(result.ToolHeads[0].Nozzle);
            result.ToolHeads[1].Nozzle.Should().Be(result.ToolHeads[1].Nozzle);

            result.ToolHeads[0].Canisters[0].Material.Should().Be(result.ToolHeads[0].Canisters[0].Material);
            result.ToolHeads[0].Canisters[1].Material.Should().BeNull();
            result.ToolHeads[1].Canisters[0].Material.Should().Be(result.ToolHeads[1].Canisters[0].Material);
            result.ToolHeads[1].Canisters[1].Material.Should().BeNull();
        }



        [Fact]
        public async void Get()
        {
            //Arrange 
            var obj = GenerateObject();

            PrinterModelDTO parameter = GetPrinterModelDTO(7);
            var expectedResult = await obj.Save(parameter);

            //Act 
            var result = await obj.Get();

            //Assert
            result.Should().BeEquivalentTo(expectedResult);
        }

        [Fact]
        public void ValidateBedType_ReturnTrueWithRecomendedBedType_Empty()
        {
            //Arrange 
            var obj = GenerateObject();
            string bedType = new Faker().Random.String2(15);

            //Act 
            var result = obj.ValidateBedType(bedType, string.Empty);

            //Assert
            result.Item1.Should().BeTrue();
            result.Item2.Should().Be(string.Empty);
        }

        [Fact]
        public void ValidateBedType_ReturnTrueWithRecomendedBedType_SameValue()
        {
            //Arrange 
            var obj = GenerateObject();
            string bedType = new Faker().Random.String2(15);

            //Act 
            var result = obj.ValidateBedType(bedType, bedType);

            //Assert
            result.Item1.Should().BeTrue();
            result.Item2.Should().Be(string.Empty);
        }

        [Fact]
        public void ValidateBedType_ReturnFalseWithRecomendedBedTypeDistinct()
        {
            //Arrange 
            var obj = GenerateObject();
            string bedType = new Faker().Random.String2(15);
            string bedTypeRecommended = new Faker().Random.String2(18);
            //Act 
            var result = obj.ValidateBedType(bedType, bedTypeRecommended);

            //Assert
            result.Item1.Should().BeFalse();
            result.Item2.Should().Be($"The recommended Bed Type needs to be {bedTypeRecommended}");
        }

        [Fact]
        public void ValidateToolHeadNozzle_ReturnTrueWithRecomendedNozzle_Empty()
        {
            //Arrange 
            var obj = GenerateObject();
            string Nozzle = new Faker().Random.String2(15);
            string ToolHeadID = new Faker().Random.String2(15);

            //Act 
            var result = obj.ValidateToolHeadNozzle(Nozzle, string.Empty, ToolHeadID);

            //Assert
            result.Item1.Should().BeTrue();
            result.Item2.Should().Be(string.Empty);
        }

        [Fact]
        public void ValidateToolHeadNozzle_ReturnTrueWithRecomendedNozzle_SameValue()
        {
            //Arrange 
            var obj = GenerateObject();
            string Nozzle = new Faker().Random.String2(15);
            string ToolHeadID = new Faker().Random.String2(18);

            //Act 
            var result = obj.ValidateToolHeadNozzle(Nozzle, Nozzle, ToolHeadID);

            //Assert
            result.Item1.Should().BeTrue();
            result.Item2.Should().Be(string.Empty);
        }

        [Fact]
        public void ValidateToolHeadNozzle_ReturnFalseWithRecomendedNozzleDistinct()
        {
            //Arrange 
            var obj = GenerateObject();
            string Nozzle = new Faker().Random.String2(15);
            string NozzleRecommended = new Faker().Random.String2(18);
            string ToolHeadID = new Faker().Random.String2(15);
            //Act 
            var result = obj.ValidateToolHeadNozzle(Nozzle, NozzleRecommended, ToolHeadID);

            //Assert
            result.Item1.Should().BeFalse();
            result.Item2.Should().Be($"The recommended Nozzle for the ToolHead {ToolHeadID} needs to be {NozzleRecommended}");
        }

        [Fact]
        public void ValidateMaterial_ReturnTrueWithRecomendedMaterial_Empty()
        {
            //Arrange 
            var obj = GenerateObject();
            string Material = new Faker().Random.String2(15);
            string CanisterID = new Faker().Random.String2(15);
            bool NeedMaterial = false;

            //Act 
            var result = obj.ValidateMaterial(Material, string.Empty, CanisterID, NeedMaterial);

            //Assert
            result.Item1.Should().BeTrue();
            result.Item2.Should().Be(string.Empty);
        }


        [Fact]
        public void ValidateMaterial_ReturnTrueWithMaterial_Empty()
        {
            //Arrange 
            var obj = GenerateObject();
            string Material = new Faker().Random.String2(15);
            string CanisterID = new Faker().Random.String2(15);
            bool NeedMaterial = false;

            //Act 
            var result = obj.ValidateMaterial(string.Empty, Material, CanisterID, NeedMaterial);

            //Assert
            result.Item1.Should().BeTrue();
            result.Item2.Should().Be(string.Empty);
        }

        [Fact]
        public void ValidateMaterial_ReturnFalseWithMaterial_EmptyAndNeedMaterialTrue()
        {
            //Arrange 
            var obj = GenerateObject();
            string Material = new Faker().Random.String2(15);
            string MaterialRecommended = new Faker().Random.String2(18);
            string CanisterID = new Faker().Random.String2(15);
            bool NeedMaterial = true;

            //Act 
            var result = obj.ValidateMaterial(Material, MaterialRecommended, CanisterID, NeedMaterial);

            //Assert
            result.Item1.Should().BeFalse();
            result.Item2.Should().Be($"The recommended Material for the Canister {CanisterID} needs to be {MaterialRecommended}");
        }

        [Fact]
        public void ValidateMaterial_ReturnTrueWithRecomendedMaterial_SameValue()
        {
            //Arrange 
            var obj = GenerateObject();
            string Material = new Faker().Random.String2(15);
            string CanisterID = new Faker().Random.String2(18);
            bool NeedMaterial = true;

            //Act 
            var result = obj.ValidateMaterial(Material, Material, CanisterID, NeedMaterial);

            //Assert
            result.Item1.Should().BeTrue();
            result.Item2.Should().Be(string.Empty);
        }

        [Fact]
        public void ValidateMaterial_ReturnFalseWithRecomendedMaterialDistinct()
        {
            //Arrange 
            var obj = GenerateObject();
            string Material = new Faker().Random.String2(15);
            string MaterialRecommended = new Faker().Random.String2(18);
            string CanisterID = new Faker().Random.String2(15);
            bool NeedMaterial = true;

            //Act 
            var result = obj.ValidateMaterial(Material, MaterialRecommended, CanisterID, NeedMaterial);

            //Assert
            result.Item1.Should().BeFalse();
            result.Item2.Should().Be($"The recommended Material for the Canister {CanisterID} needs to be {MaterialRecommended}");
        }

        [Fact]
        public async Task ValidateMetaData_ALLSameValues()
        {
            //Arrange 
            _dbGenerator.SeedDB_MaterialConfiguration();
            var obj = GenerateObject();

            var printerModel = _dbContext.PrinterModels.FirstOrDefault();

            SetupParameters objParam = new SetupParameters();
            objParam.Bed.BedType = printerModel.BedType.Description;
            printerModel.ToolHeads.ToList().ForEach(th =>
            {
                objParam.Heads.Add(new Internal.Domain.Model.HeadSetup()
                {
                    Nozzle = th.Nozzle.Name,
                    Material = th.Canisters.FirstOrDefault().Material.Name,
                });
            });

            //Act 
            var result = await obj.ValidateMetaData(objParam);

            //Assert
            result.BedTypeOk.Should().BeTrue();
            result.BedTypeMessage.Should().Be(string.Empty);
            result.ToolHeadsOk.Should().BeTrue();
            result.ToolHeadsMessage.Should().Be(string.Empty);
            result.MaterialsOk.Should().BeTrue();
            result.MaterialsMessage.Should().Be(string.Empty);
        }

        [Fact]
        public async Task ValidateMetaData_ALLDistinctValues()
        {
            //Arrange 
            _dbGenerator.SeedDB_MaterialConfigurationDistinctMaterialOnCanister();
            var obj = GenerateObject();

            var printerModel = _dbContext.PrinterModels.FirstOrDefault();

            SetupParameters objParam = new SetupParameters();
            objParam.Bed.BedType = printerModel.BedType.Description + "1";
            printerModel.ToolHeads.ToList().ForEach(th =>
            {
                objParam.Heads.Add(new Internal.Domain.Model.HeadSetup()
                {
                    Nozzle = th.Nozzle.Name + "1",
                    Material = th.Canisters.FirstOrDefault().Material.Name + "1",
                });
            });

            StringBuilder expectedMessageError = new StringBuilder();
            StringBuilder expectedMessageErrorCanister = new StringBuilder();
            printerModel.ToolHeads.ToList().ForEach(th =>
            {
                expectedMessageError.Append("\r\n");
                expectedMessageError.Append($"The recommended Nozzle for the ToolHead {th.Name} needs to be {th.Nozzle.Name + "1"}");
                th.Canisters.ForEach(cn =>
                {
                    expectedMessageErrorCanister.Append("\r\n");
                    expectedMessageErrorCanister.Append($"The recommended Material for the Canister {cn.NameIdentification} needs to be {th.Canisters.FirstOrDefault().Material.Name + "1"}");

                });
            });
            //Act 
            var result = await obj.ValidateMetaData(objParam);

            //Assert
            result.BedTypeOk.Should().BeFalse();
            result.ToolHeadsOk.Should().BeFalse();
            result.ToolHeadsMessage.Should().Be(expectedMessageError.ToString());
            result.MaterialsOk.Should().BeFalse();
            result.MaterialsMessage.Should().Be(expectedMessageErrorCanister.ToString());
        }
    }
}
