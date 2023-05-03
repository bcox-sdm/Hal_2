using AutoMapper;
using Bogus;
using Essentium3D.Hse240.API.Configurations.Automapper.Profiles;
using Essentium3D.Hse240.Services;
using Essentium3D.Hse240.Test.Attributes;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model.Config;
using Essentium3D.Storage.Context;
using Essentium3D.Storage.Model.MaterialManagment;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Repository;
using FluentAssertions;
using Moq;
using MoreLinq;
using Realms;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Test.HSE240.Services
{
    [RealmDBCleanUpAttribute]
    public class MaterialManagmentServiceTest
    {
        private readonly PrinterDBContext _dbContext;
        private readonly IRepository<BedSetup> _repositoryBedSetup;
        private readonly IRepository<ChamberSetup> _repositoryChamberSetup;
        private readonly IRepository<HeadSetup> _repositoryHeadSetup;
        private readonly IRepository<Nozzle> _repositoryNozzle;
        private readonly IRepository<Material> _repositoryMaterial;
        private readonly IRepository<BedType> _repositoryBedType;
        private readonly IMapper _mapper;

        private readonly DbContextGeneration _dbGenerator;

      
        public MaterialManagmentServiceTest()
        {
            var config = new InMemoryConfiguration(Guid.NewGuid().ToString());
            _dbContext = new PrinterDBContext("Data Source=:memory:");



            _repositoryBedSetup = new GenericRepository<BedSetup>(_dbContext);
            _repositoryChamberSetup = new GenericRepository<ChamberSetup>(_dbContext);
            _repositoryHeadSetup = new GenericRepository<HeadSetup>(_dbContext);
            _repositoryNozzle = new GenericRepository<Nozzle>(_dbContext);
            _repositoryMaterial = new GenericRepository<Material>(_dbContext);
            _repositoryBedType = new GenericRepository<BedType>(_dbContext);

            var configMapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MaterialManagmentProfile>();
            });
            _mapper = configMapper.CreateMapper();

          //  _dbGenerator = new DbContextGeneration(_dbContext);
          //  _dbGenerator.SeedDB(); 
            
        }

        private MaterialManagmentService GenerateObj() {
           return  new MaterialManagmentService(_repositoryBedSetup, _repositoryChamberSetup, _repositoryHeadSetup, _repositoryNozzle, _repositoryMaterial, _repositoryBedType, _mapper);
        }


        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 

            //Act 
            var obj = GenerateObj();

            //Assert
            obj.Should().NotBeNull();
        }

        [Fact]
        public async Task GetAllNozzles_ReturnAllElements()
        {
            //Arrange 
            var obj = GenerateObj();


            //Act 
            var result = await obj.GetAllNozzles();

            //Assert
            result.Count.Should().Be(DbContextGeneration.GeneratedNozzles);
            result.Should().AllSatisfy(x =>
            {
                x.Name.Should().NotBeNullOrEmpty();
                x.Description.Should().NotBeNullOrEmpty();
            });
        }


        [Fact]
        public async Task GetAllMaterials_ReturnAllElements()
        {
            //Arrange 
            var obj = GenerateObj();


            //Act 
            var result = await obj.GetAllMaterials();

            //Assert
            result.Count.Should().Be(DbContextGeneration.GeneratedMaterials);
            result.Should().AllSatisfy(x =>
            {
                x.Name.Should().NotBeNullOrEmpty();
                x.Description.Should().NotBeNullOrEmpty();
            });
        }


        [Fact]
        public async Task GetMaterialsByNozzle_ReturnProperNozzle()
        {
            //Arrange 
            var obj = GenerateObj();


            //Act 
            var result = await obj.GetMaterialsByNozzle(_dbGenerator.GeneratedNozzle[0].Name);

            //Assert
            result.Count.Should().Be(2);
            result.Should().AllSatisfy(x =>
            {
                x.Name.Should().NotBeNullOrEmpty();
                x.Description.Should().NotBeNullOrEmpty();
            });
        }

        [Fact]
        public async Task GetMaterialsByNozzle_ReturnEmpty()
        {
            //Arrange 
            var obj = GenerateObj();


            //Act 
            var result = await obj.GetMaterialsByNozzle(_dbGenerator.GeneratedNozzle[7].Name);

            //Assert
            result.Count.Should().Be(0);
        }


        [Fact]
        public async Task GetMaterialSpecification_ReturnProperNozzle()
        {
            //Arrange 
            var obj = GenerateObj();


            //Act 
            var result = await obj.GetMaterialSpecification(_dbGenerator.GeneratedNozzle[0].Name, _dbGenerator.GeneratedMaterial[0].Name);

            //Assert
            result.HeadSetup.Should().NotBeNull();
            result.ChamberSetup.Should().NotBeNull();
            result.BedSetup.Should().NotBeNull();
            result.BedSetup.Name.Should().Be("BedName");
        }

        [Fact]
        public async Task GetAllBedTypes_ReturnAllElements()
        {
            //Arrange 
            var obj = GenerateObj();


            //Act 
            var result = await obj.GetAllBedTypes();

            //Assert
            result.Count.Should().Be(DbContextGeneration.GeneratedBedTypes);
            result.Should().AllSatisfy(x =>
            {
                x.Type.Should().NotBeNullOrEmpty();
                x.Description.Should().NotBeNullOrEmpty();
            });
        }

    }
}
