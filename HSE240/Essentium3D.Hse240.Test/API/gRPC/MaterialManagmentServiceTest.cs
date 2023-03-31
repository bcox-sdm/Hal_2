using AutoMapper;
using Bogus;
using Essentium3D.Hse240.API.Configurations.Automapper.Profiles;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.API.Services;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Hse240.Services;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Internal.Domain.Model.DTO;
using Essentium3D.Storage.ExternalServices;
using FluentAssertions;
using Moq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Realms.ThreadSafeReference;

namespace Essentium3D.Hse240.Test.API.gRPC
{
    public class MaterialManagmentServiceTest
    {
        private readonly Mock<IMaterialManagmentService> _mockMaterialManagmentService;
        private readonly IMapper _mapper;
        private readonly Faker<MaterialDTO> _fakerMaterialModel;
        private readonly Faker<NozzleDTO> _fakerNozzleModel;
        private readonly Faker<MaterialSpecificationDTO> _fakerMaterialSpecificationDTO;
        private readonly Faker<BedTypeDTO> _fakerBedType;
        private readonly Faker<ChamberDTO> _fakerChamberDTO;
        private readonly Faker<BedDTO> _fakerBedDTO;
        private readonly Faker<ParameterDTO> _fakerParameterDTO;
        private readonly Faker<HeadSetupDTO> _fakerHeadSetupDTO;
        

        public MaterialManagmentServiceTest()
        {
            _mockMaterialManagmentService = new Mock<IMaterialManagmentService>();
            var config = new MapperConfiguration(cfg => {
                cfg.AddProfile<MaterialManagmentProfile>();
            });
            _mapper = config.CreateMapper();

            Random rnd = new Random();

            _fakerMaterialModel = new Faker<MaterialDTO>()
                                            .RuleFor(D => D.Description, f => f.Random.String2(20))
                                            .RuleFor(D => D.Name, f=> f.Random.String2(20));

            _fakerNozzleModel = new Faker<NozzleDTO>()
                                          .RuleFor(D => D.Description, f => f.Random.String2(20))
                                          .RuleFor(D => D.Name, f => f.Random.String2(20));


            _fakerParameterDTO = new Faker<ParameterDTO>()
                                            .RuleFor(D => D.Value, f => f.Random.Double())
                                            .RuleFor(D => D.Parameter, f => f.Random.String2(15));

            _fakerChamberDTO = new Faker<ChamberDTO>()
                                          .RuleFor(D => D.Name, f => f.Random.String2(20))
                                          .RuleFor(D => D.Material, f => f.Random.String2(20))
                                          .RuleFor(D => D.Parameters, f => _fakerParameterDTO.Generate(rnd.Next(1,20)));

            _fakerBedDTO = new Faker<BedDTO>()
                                         .RuleFor(D => D.Name, f => f.Random.String2(20))
                                         .RuleFor(D => D.Description, f => f.Random.String2(20))
                                         .RuleFor(D => D.BedType, f => f.Random.String2(20))
                                         .RuleFor(D => D.BedTypeID, f => f.Random.String2(20))
                                         .RuleFor(D => D.Material, f => f.Random.String2(20))
                                         .RuleFor(D => D.Parameters, f => _fakerParameterDTO.Generate(rnd.Next(1, 20)));

            _fakerHeadSetupDTO = new Faker<HeadSetupDTO>()
                                         .RuleFor(D => D.Name, f => f.Random.String2(20))
                                         .RuleFor(D => D.Description, f => f.Random.String2(20))
                                         .RuleFor(D => D.Nozzle, f => f.Random.String2(20))
                                         .RuleFor(D => D.Material, f => f.Random.String2(20))
                                         .RuleFor(D => D.Parameters, f => _fakerParameterDTO.Generate(rnd.Next(1, 20)));


            _fakerMaterialSpecificationDTO = new Faker<MaterialSpecificationDTO>()
                                          .StrictMode(false)
                                          .RuleFor(D => D.BedSetup, f => _fakerBedDTO.Generate())
                                          .RuleFor(D => D.ChamberSetup, f => _fakerChamberDTO.Generate())
                                          .RuleFor(D => D.HeadSetup, f => _fakerHeadSetupDTO.Generate());

            _fakerBedType = new Faker<BedTypeDTO>()
                                         .StrictMode(false)
                                         .RuleFor(D => D.Description, f => f.Random.String2(20))
                                         .RuleFor(D => D.Type, f => f.Random.String2(20));
        }

        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 
            

            //Act 
            var obj = new Essentium3D.Hse240.API.Services.MaterialManagmentService(_mockMaterialManagmentService.Object, _mapper);

            //Assert
            obj.Should().NotBeNull();
        }

        
       

        [Fact]
        public async Task GetAllMaterials_ShouldCallGetAllMaterialsMaintenanceService()
        {
            //Arrange 
            var resultList = (ICollection<MaterialDTO>)_fakerMaterialModel.GenerateLazy(15).ToList();

            _mockMaterialManagmentService.Setup(D => D.GetAllMaterials()).Returns(Task.FromResult(resultList));
            var expectedResult = _mapper.Map<System.Collections.Generic.List<MaterialModelDTO>>(resultList);
            var obj = new Essentium3D.Hse240.API.Services.MaterialManagmentService(_mockMaterialManagmentService.Object, _mapper);


            //Act 
            var result = await obj.GetAllMaterials( null, null);

            //Assert
            result.Should().NotBeNull();
            _mockMaterialManagmentService.Verify(D => D.GetAllMaterials(), Times.Once());
            result.Materials.Should().Equal(expectedResult);
        }


        [Fact]
        public async Task GetAllNozzles_ShouldCallGetAllNozzlesMaintenanceService()
        {
            //Arrange 
            var resultList = (ICollection<NozzleDTO>)_fakerNozzleModel.GenerateLazy(15).ToList();

            _mockMaterialManagmentService.Setup(D => D.GetAllNozzles()).Returns(Task.FromResult(resultList));
            var expectedResult = _mapper.Map<System.Collections.Generic.List<NozzleModelDTO>>(resultList);
            var obj = new Essentium3D.Hse240.API.Services.MaterialManagmentService(_mockMaterialManagmentService.Object, _mapper);


            //Act 
            var result = await obj.GetAllNozzles(null, null);

            //Assert
            result.Should().NotBeNull();
            _mockMaterialManagmentService.Verify(D => D.GetAllNozzles(), Times.Once());
            result.Nozzles.Should().Equal(expectedResult);
        }

        [Fact]
        public async Task GetMaterialsByNozzle_ShouldCallGetMaterialsByNozzleMaintenanceService()
        {
            //Arrange 
            var resultList = (ICollection<MaterialDTO>)_fakerMaterialModel.GenerateLazy(15).ToList();
            var idNozzle = Guid.NewGuid();
            
            _mockMaterialManagmentService.Setup(D => D.GetMaterialsByNozzle(It.IsAny<string>())).Returns(Task.FromResult(resultList));
            var expectedResult = _mapper.Map<System.Collections.Generic.List<MaterialModelDTO>>(resultList);
            var obj = new Essentium3D.Hse240.API.Services.MaterialManagmentService(_mockMaterialManagmentService.Object, _mapper);


            //Act 
            var result = await obj.GetMaterialsByNozzle(new GetNozzle() { Id = idNozzle.ToString() }, null);

            //Assert
            result.Should().NotBeNull();
            _mockMaterialManagmentService.Verify(D => D.GetMaterialsByNozzle(idNozzle.ToString()), Times.Once());
            result.Materials.Should().Equal(expectedResult);
        }

       

        [Fact]
        public async Task GetMaterialSpecification_ShouldCallGetMaterialSpecificationMaintenanceService()
        {
            //Arrange 
            var resultGenerated = _fakerMaterialSpecificationDTO.Generate();
            var idNozzle = Guid.NewGuid().ToString();
            var idMaterial = Guid.NewGuid().ToString();

            _mockMaterialManagmentService.Setup(D => D.GetMaterialSpecification(It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult(resultGenerated));
            var expectedResult = _mapper.Map<MachineSetupParameters>(resultGenerated);

            var obj = new Essentium3D.Hse240.API.Services.MaterialManagmentService(_mockMaterialManagmentService.Object, _mapper);


            //Act 
            var result = await obj.GetMaterialSpecification(new GetMaterialSpecificationRequest() { Nozzle = idNozzle, Material = idMaterial }, null);

            //Assert
            result.Should().NotBeNull();
            _mockMaterialManagmentService.Verify(D => D.GetMaterialSpecification(idNozzle, idMaterial), Times.Once());
            result.Should().Be(expectedResult);
        }

        [Fact]
        public async Task GetAllBedTypes_ShouldCallGetAllBedTypesMaintenanceService()
        {
            //Arrange 
            var resultList = (ICollection<BedTypeDTO>)_fakerBedType.GenerateLazy(15).ToList();

            _mockMaterialManagmentService.Setup(D => D.GetAllBedTypes()).Returns(Task.FromResult(resultList));
            var expectedResult = _mapper.Map<System.Collections.Generic.List<BedTypeDTO>>(resultList);
            var obj = new Essentium3D.Hse240.API.Services.MaterialManagmentService(_mockMaterialManagmentService.Object, _mapper);


            //Act 
            var result = await obj.GetAllBedTypes(null, null);

            //Assert
            result.Should().NotBeNull();
            _mockMaterialManagmentService.Verify(D => D.GetAllBedTypes(), Times.Once());
            result.BedTypes.ToList().Should().BeEquivalentTo(expectedResult);
        }


    }
}
