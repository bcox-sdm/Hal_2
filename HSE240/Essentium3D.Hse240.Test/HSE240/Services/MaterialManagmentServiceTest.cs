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
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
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
    public class MaterialManagmentServiceTest : IDisposable
    {
        private readonly PrinterDBContext _dbContext;
        private readonly IRepository<BedSetup> _repositoryBedSetup;
        private readonly IRepository<ChamberSetup> _repositoryChamberSetup;
        private readonly IRepository<HeadSetup> _repositoryHeadSetup;
        private readonly IRepository<Nozzle> _repositoryNozzle;
        private readonly IRepository<Material> _repositoryMaterial;
        private readonly IRepository<BedType> _repositoryBedType;
        private readonly IMapper _mapper;

        

        private string connectionString = $"DataSource={Guid.NewGuid().ToString()};mode=memory;cache=shared";
        private SqliteConnection keepAliveConnection;
        public MaterialManagmentServiceTest()
        {
            keepAliveConnection = new SqliteConnection(connectionString);
            keepAliveConnection.Open();

            _dbContext = new PrinterDBContext(connectionString);
            _dbContext.Database.EnsureCreated();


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
            int expectedResult = _dbContext.Nozzles.Count();

            //Act 
            var result = await obj.GetAllNozzles();

            //Assert
            result.Count.Should().Be(expectedResult);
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
            int expectedResult = _dbContext.Materials.Count();

            //Act 
            var result = await obj.GetAllMaterials();

            //Assert
            result.Count.Should().Be(expectedResult);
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
            string nozzleToSearch = (await _dbContext.Nozzles.FirstOrDefaultAsync()).Name;
            int totalMaterials = _dbContext.HeadSetups.Where(D => D.NozzleId == nozzleToSearch).Count();

            //Act 
            var result = await obj.GetMaterialsByNozzle(nozzleToSearch);

            //Assert
            result.Count.Should().Be(totalMaterials);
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
            var faker = new Faker();
            var nozzleToSearch = faker.Random.String2(10);
            //Act 
            var result = await obj.GetMaterialsByNozzle(nozzleToSearch);

            //Assert
            result.Count.Should().Be(0);
        }


        [Fact]
        public async Task GetMaterialSpecification_ReturnProperNozzle()
        {
            //Arrange 
            var obj = GenerateObj();
            string nozzleToSearch = (await _dbContext.Nozzles.FirstOrDefaultAsync()).Name;
            string materialToSearch = (await _dbContext.Materials.FirstOrDefaultAsync()).Name;

            //Act 
            var result = await obj.GetMaterialSpecification(nozzleToSearch, materialToSearch);

            //Assert
            result.HeadSetup.Should().NotBeNull();
            result.ChamberSetup.Should().NotBeNull();
            result.BedSetup.Should().NotBeNull();
            result.BedSetup.Name.Should().NotBeNullOrWhiteSpace();
            result.BedSetup.BedType.Should().NotBeNull();
        }

        [Fact]
        public async Task GetAllBedTypes_ReturnAllElements()
        {
            //Arrange 
            var obj = GenerateObj();

            int expectedResult = _dbContext.BedTypes.Count();
            //Act 
            var result = await obj.GetAllBedTypes();

            //Assert
            result.Count.Should().Be(expectedResult);
            result.Should().AllSatisfy(x =>
            {
                x.Type.Should().NotBeNullOrEmpty();
                x.Description.Should().NotBeNullOrEmpty();
            });
        }

        public void Dispose()
        {
            keepAliveConnection.Close();
            keepAliveConnection.Dispose();
            _dbContext.Dispose();
        }
    }
}
