using AutoMapper;
using Bogus;
using Essentium3D.Hse240.API.Configurations.Automapper.Profiles;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.API.Services;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Hse240.Services;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Model;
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
        private readonly Faker<MaterialModel> _fakerMaterialModel;
        private readonly Faker<NozzleModel> _fakerNozzleModel;
        private readonly Faker<MaterialDashboardModel> _fakerMaterialDashboardModel;
        
        public MaterialManagmentServiceTest()
        {
            _mockMaterialManagmentService = new Mock<IMaterialManagmentService>();
            var config = new MapperConfiguration(cfg => {
                cfg.AddProfile<MaterialManagmentProfile>();
            });
            _mapper = config.CreateMapper();

            _fakerMaterialModel = new Faker<MaterialModel>()
                                            .RuleFor(D => D.Id, Guid.NewGuid())
                                            .RuleFor(D => D.Name, f=> f.Random.String2(20));

            _fakerNozzleModel = new Faker<NozzleModel>()
                                          .RuleFor(D => D.Id, Guid.NewGuid())
                                          .RuleFor(D => D.Name, f => f.Random.String2(20));

            _fakerMaterialDashboardModel = new Faker<MaterialDashboardModel>()
                                          .StrictMode(false)
                                          .RuleFor(D => D.Id, Guid.NewGuid())
                                          .RuleFor(D => D.Name, f => f.Random.String2(20));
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

        /*
        [Fact]
        public async Task CopyMaterialDashboard_ShouldCallCopyMaterialDashboardMaintenanceService()
        {
            //Arrange 
            
            var obj = new Essentium3D.Hse240.API.Services.MaterialManagmentService(_mockMaterialManagmentService.Object, _mapper);


            //Act 
            var result = await obj.CopyMaterialDashboard(new Hse240.API.gRPC.MaterialDashboardModelDTO() { NozzleId = Guid.NewGuid().ToString(), MaterialId = Guid.NewGuid().ToString() }, null); 

            //Assert
            result.Should().NotBeNull();
            _mockMaterialManagmentService.Verify(D=>D.CopyMaterialDashboard(It.IsAny<NozzleModel>(), It.IsAny<MaterialModel>(), It.IsAny<MaterialDashboardCreationModel>()), Times.Once());
        }

        [Fact]
        public async Task GetAllMaterials_ShouldCallGetAllMaterialsMaintenanceService()
        {
            //Arrange 
            var resultList = (ICollection<MaterialModel>)_fakerMaterialModel.GenerateLazy(15).ToList();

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
            var resultList = (ICollection<NozzleModel>)_fakerNozzleModel.GenerateLazy(15).ToList();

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
            var resultList = (ICollection<MaterialModel>)_fakerMaterialModel.GenerateLazy(15).ToList();
            var idNozzle = Guid.NewGuid();
            
            _mockMaterialManagmentService.Setup(D => D.GetMaterialsByNozzle(It.IsAny<Guid>())).Returns(Task.FromResult(resultList));
            var expectedResult = _mapper.Map<System.Collections.Generic.List<MaterialModelDTO>>(resultList);
            var obj = new Essentium3D.Hse240.API.Services.MaterialManagmentService(_mockMaterialManagmentService.Object, _mapper);


            //Act 
            var result = await obj.GetMaterialsByNozzle(new GetNozzle() { Id = idNozzle.ToString() }, null);

            //Assert
            result.Should().NotBeNull();
            _mockMaterialManagmentService.Verify(D => D.GetMaterialsByNozzle(idNozzle), Times.Once());
            result.Materials.Should().Equal(expectedResult);
        }

        [Fact]
        public async Task GetMaterialSpecification_ShouldCallGetMaterialSpecificationMaintenanceService_WithNullDashboard()
        {
            //Arrange 
            var resultGenerated = _fakerMaterialDashboardModel.Generate();
            var idNozzle = Guid.NewGuid();
            var idMaterial = Guid.NewGuid();
            var idDashboard = Guid.NewGuid();

            _mockMaterialManagmentService.Setup(D => D.GetMaterialSpecification(It.IsAny<Guid>(), It.IsAny<Guid>(), null)).Returns(Task.FromResult(resultGenerated));
            var expectedResult = _mapper.Map<MaterialDashboardModelDTO>(resultGenerated);

            var obj = new Essentium3D.Hse240.API.Services.MaterialManagmentService(_mockMaterialManagmentService.Object, _mapper);


            //Act 
            var result = await obj.GetMaterialSpecification( new GetMaterialSpecificationRequest() { Nozzle= idNozzle.ToString(), Material= idMaterial.ToString() } , null);

            //Assert
            result.Should().NotBeNull();
            _mockMaterialManagmentService.Verify(D => D.GetMaterialSpecification(idNozzle, idMaterial ,null), Times.Once());
            result.Should().Be(expectedResult);
        }

        [Fact]
        public async Task GetMaterialSpecification_ShouldCallGetMaterialSpecificationMaintenanceService()
        {
            //Arrange 
            var resultGenerated = _fakerMaterialDashboardModel.Generate();
            var idNozzle = Guid.NewGuid();
            var idMaterial = Guid.NewGuid();
            var idDashboard = Guid.NewGuid();

            _mockMaterialManagmentService.Setup(D => D.GetMaterialSpecification(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid?>())).Returns(Task.FromResult(resultGenerated));
            var expectedResult = _mapper.Map<MaterialDashboardModelDTO>(resultGenerated);

            var obj = new Essentium3D.Hse240.API.Services.MaterialManagmentService(_mockMaterialManagmentService.Object, _mapper);


            //Act 
            var result = await obj.GetMaterialSpecification(new GetMaterialSpecificationRequest() { Nozzle = idNozzle.ToString(), Material = idMaterial.ToString(), Dashboard= idDashboard.ToString() }, null);

            //Assert
            result.Should().NotBeNull();
            _mockMaterialManagmentService.Verify(D => D.GetMaterialSpecification(idNozzle, idMaterial, idDashboard), Times.Once());
            result.Should().Be(expectedResult);
        }

        [Fact]
        public async Task UpdateMaterialDashboard_ShouldCallUpdateMaterialDashboardMaintenanceService()
        {
            //Arrange 
            var idNozzle = Guid.NewGuid();
            var idMaterial = Guid.NewGuid();
            _mockMaterialManagmentService.Setup(D => D.UpdateMaterialDashboard(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<MaterialDashboardModel>()));

            var obj = new Essentium3D.Hse240.API.Services.MaterialManagmentService(_mockMaterialManagmentService.Object, _mapper);


            //Act 
            var result = await obj.UpdateMaterialDashboard(new MaterialDashboardModelDTO() { NozzleId = idNozzle.ToString(), MaterialId = idMaterial.ToString() }, null);

            //Assert
            result.Should().NotBeNull();
            _mockMaterialManagmentService.Verify(D => D.UpdateMaterialDashboard( idMaterial, idNozzle, It.IsAny<MaterialDashboardModel>()), Times.Once());
            
        }*/
    }
}
