using AutoMapper;
using Bogus;
using Essentium3D.Hse240.API.Configurations.Automapper.Profiles;
using Essentium3D.Hse240.Services;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model.Config;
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
    public class MaterialManagmentServiceTest
    {
        private readonly Realm _dbContext;
        private readonly IRepository<BedSetup> _repositoryBedSetup;
        private readonly IRepository<ChamberSetup> _repositoryChamberSetup;
        private readonly IRepository<HeadSetup> _repositoryHeadSetup;
        private readonly IRepository<Nozzle> _repositoryNozzle;
        private readonly IRepository<Material> _repositoryMaterial;
        private readonly IMapper _mapper;

        private const int GeneratedNozzles = 15;
        private const int GeneratedMaterials = 18;
        private List<Nozzle> GeneratedNozzle;
        private List<Material> GeneratedMaterial;
        public MaterialManagmentServiceTest()
        {
            var config = new InMemoryConfiguration(Guid.NewGuid().ToString());
            _dbContext = Realm.GetInstance(config);

            _repositoryBedSetup = new GenericRepository<BedSetup>(_dbContext);
            _repositoryChamberSetup = new GenericRepository<ChamberSetup>(_dbContext);
            _repositoryHeadSetup = new GenericRepository<HeadSetup>(_dbContext);
            _repositoryNozzle = new GenericRepository<Nozzle>(_dbContext);
            _repositoryMaterial = new GenericRepository<Material>(_dbContext);

            var configMapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MaterialManagmentProfile>();
            });
            _mapper = configMapper.CreateMapper();
            SeedDB();
        }

        private void SeedDB()
        {
            var fakerNozzle = new Faker<Nozzle>()
                    .RuleFor(D => D.Description, S => S.Name.FullName())
                    .RuleFor(D => D.Name, S => S.Name.FirstName());

            var fakerMaterial = new Faker<Material>()
                 .RuleFor(D => D.Description, S => S.Name.FullName())
                 .RuleFor(D => D.Name, S => S.Name.FirstName());
            GeneratedNozzle = fakerNozzle.Generate(GeneratedNozzles);
            GeneratedMaterial = fakerMaterial.Generate(GeneratedMaterials);
            
            int index = 0;
            GeneratedNozzle.ForEach(D =>
            {
                D.Name = D.Name + index.ToString();
                index++;
            }
            );
            index = 0;
            GeneratedMaterial.ForEach(D =>
            {
                D.Name = D.Name + index.ToString();
                index++;
            }
            );

            _dbContext.Write(() =>
            {
                _dbContext.Add<Nozzle>(GeneratedNozzle);
                _dbContext.Add<Material>(GeneratedMaterial);

                _dbContext.Add<HeadSetup>(new HeadSetup
                {
                    Description = "Desc1",
                    Material = GeneratedMaterial[0],
                    Nozzle = GeneratedNozzle[0],
                    Name = "Name1"


                });

                _dbContext.Add<HeadSetup>(new HeadSetup
                {
                    Description = "Desc2",
                    Material = GeneratedMaterial[3],
                    Nozzle = GeneratedNozzle[0],
                    Name = "Name2"


                });

                _dbContext.Add<BedSetup>(new BedSetup
                {
                    Description = "BedDesc",
                    Material = GeneratedMaterial[0],
                    Name = "BedName"
                });

                _dbContext.Add<ChamberSetup>(new ChamberSetup
                {
                    Material = GeneratedMaterial[0]
                });


                _dbContext.Add<HeadSetup>(new HeadSetup
                {
                    Description = "Desc3",
                    Material = GeneratedMaterial[0],
                    Nozzle = GeneratedNozzle[3],
                    Name = "Name3"


                });
            });
        }

        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 

            //Act 
            var obj = new MaterialManagmentService(_repositoryBedSetup, _repositoryChamberSetup, _repositoryHeadSetup, _repositoryNozzle, _repositoryMaterial, _mapper);

            //Assert
            obj.Should().NotBeNull();
        }

        [Fact]
        public async Task GetAllNozzles_ReturnAllElements()
        {
            //Arrange 
            var obj = new MaterialManagmentService(_repositoryBedSetup, _repositoryChamberSetup, _repositoryHeadSetup, _repositoryNozzle, _repositoryMaterial, _mapper);


            //Act 
            var result = await obj.GetAllNozzles();

            //Assert
            result.Count.Should().Be(GeneratedNozzles);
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
            var obj = new MaterialManagmentService(_repositoryBedSetup, _repositoryChamberSetup, _repositoryHeadSetup, _repositoryNozzle, _repositoryMaterial, _mapper);


            //Act 
            var result = await obj.GetAllMaterials();

            //Assert
            result.Count.Should().Be(GeneratedMaterials);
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
            var obj = new MaterialManagmentService(_repositoryBedSetup, _repositoryChamberSetup, _repositoryHeadSetup, _repositoryNozzle, _repositoryMaterial, _mapper);


            //Act 
            var result = await obj.GetMaterialsByNozzle(GeneratedNozzle[0].Name);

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
            var obj = new MaterialManagmentService(_repositoryBedSetup, _repositoryChamberSetup, _repositoryHeadSetup, _repositoryNozzle, _repositoryMaterial, _mapper);


            //Act 
            var result = await obj.GetMaterialsByNozzle(GeneratedNozzle[7].Name);

            //Assert
            result.Count.Should().Be(0);
        }


        [Fact]
        public async Task GetMaterialSpecification_ReturnProperNozzle()
        {
            //Arrange 
            var obj = new MaterialManagmentService(_repositoryBedSetup, _repositoryChamberSetup, _repositoryHeadSetup, _repositoryNozzle, _repositoryMaterial, _mapper);


            //Act 
            var result = await obj.GetMaterialSpecification(GeneratedNozzle[0].Name, GeneratedMaterial[0].Name);

            //Assert
            result.HeadSetup.Should().NotBeNull();
            result.ChamberSetup.Should().NotBeNull();
            result.BedSetup.Should().NotBeNull();
            result.BedSetup.Name.Should().Be("BedName");
        }

    }
}
