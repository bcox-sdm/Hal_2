using Essentium3D.Hse240.API.Services;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Model;
using FluentAssertions;
using Grpc.Core.Testing;
using MathNet.Numerics;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Moq;

namespace Essentium3D.Hse240.Test.API.gRPC
{
    public class MaintenanceServiceTest
    {
        private readonly Mock<IMaintenanceService> mockMaintenanceService;
        private readonly ObserversList _observersList;
        private readonly CancellationTokenSource _cancellationTokenSource;
        private readonly TokenHandler _tokenHandler;
        public MaintenanceServiceTest() {

            mockMaintenanceService = new Mock<IMaintenanceService>();
            _observersList = new ObserversList();
            _cancellationTokenSource = new CancellationTokenSource();
            _tokenHandler = new TokenHandler();
        }

      

        private MaintenanceService GenerateObj() {

            return new MaintenanceService(mockMaintenanceService.Object, _observersList, _tokenHandler,null);
        }

        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 
            MaintenanceService obj;

            //Act 
            obj = GenerateObj();

            //Assert
            obj.Should().NotBeNull();

        }

        [Fact]
        public async Task Enter_ShouldCallOnEnterMaintenanceService()
        {
            //Arrange 
            //Arrange 
            MaintenanceService obj;
            var context = TestServerCallContext.Create("","",DateTime.Now,null,new CancellationTokenSource().Token,"",null,null,null,null,null);
            mockMaintenanceService.Setup(S => S.Enter(MaintenanceModes.General,  It.IsAny<CancellationToken>()));
            //Act 
            obj = GenerateObj();

            //Act 
            var mode = new Hse240.API.gRPC.EnterMode() { Mode = Hse240.API.gRPC.MaintenanceModesEnum.General };
            var result = await obj.Enter(mode, context);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S=>S.Enter(MaintenanceModes.General, It.IsAny<CancellationToken>()), Times.Once());
        }

        [Fact]
        public async Task Exit_ShouldCallOnExitMaintenanceService()
        {
            //Arrange 
            //Arrange 
            MaintenanceService obj;
            var context = TestServerCallContext.Create("", "", DateTime.Now, null, new CancellationTokenSource().Token, "", null, null, null, null, null);
            mockMaintenanceService.Setup(S => S.Exit(It.IsAny<CancellationToken>()));
            //Act 
            obj = GenerateObj();

            //Act 
            var result = await obj.Exit(null, context);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S => S.Exit(It.IsAny<CancellationToken>()), Times.Once());
        }

        [Fact]
        public async Task Cancel_ShouldCallOnCancelMaintenanceService()
        {
            //Arrange 
            //Arrange 
            MaintenanceService obj;

            mockMaintenanceService.Setup(S => S.Cancel(It.IsAny<CancellationTokenSource>()));
           
            obj = GenerateObj();

            //Act 
            var result = await obj.Cancel(null, null);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S => S.Cancel(It.IsAny<CancellationTokenSource>()), Times.Once());
        }

        [Fact]
        public async Task OpenDoor_ShouldCallOnOpenDoorMaintenanceService()
        {
            //Arrange 
            //Arrange 
            MaintenanceService obj;

            mockMaintenanceService.Setup(S => S.OpenDoor());
            //Act 
            obj = GenerateObj();

            //Act 
            var result = await obj.OpenDoor(null, null);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S => S.OpenDoor(), Times.Once());
        }

        [Fact]
        public async Task CloseDoor_ShouldCallOnCloseDoorMaintenanceService()
        {
            //Arrange 
            //Arrange 
            MaintenanceService obj;

            mockMaintenanceService.Setup(S => S.CloseDoor());
            //Act 
            obj = GenerateObj();

            //Act 
            var result = await obj.CloseDoor(null, null);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S => S.CloseDoor(), Times.Once());
        }

        [Fact]
        public async Task SelectFile_ShouldCallOnSelectFileMaintenanceService()
        {
            //Arrange 
            //Arrange 
            MaintenanceService obj;

            mockMaintenanceService.Setup(S => S.SelectFile(""));
            //Act 
            obj = GenerateObj();

            //Act 
            var result = await obj.SelectFile(new Hse240.API.gRPC.SelectFileMsg() { FileName=""}, null);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S => S.SelectFile(""), Times.Once());
        }

        [Fact]
        public async Task GetMetaData_ShouldCallExtractMetaDataMaintenanceService()
        {
            //Arrange 
            //Arrange 
            MaintenanceService obj;

            mockMaintenanceService.Setup(S => S.ExtractMetaData(""));
            //Act 
            obj = GenerateObj();

            //Act 
            var result = await obj.GetMetaData(new Hse240.API.gRPC.SelectFileMsg() { FileName = "" }, null);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S => S.ExtractMetaData(""), Times.Once());
        }

        [Fact]
        public async Task Exit_ShouldCallStartCalibrationMaintenanceService()
        {
            //Arrange 
            //Arrange 
            MaintenanceService obj;
            var context = TestServerCallContext.Create("", "", DateTime.Now, null, new CancellationTokenSource().Token, "", null, null, null, null, null);
            mockMaintenanceService.Setup(S => S.CalibrateMachine(It.IsAny<CancellationToken>()));
            //Act 
            obj = GenerateObj();

            //Act 
            var result = await obj.StartCalibration(null, context);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S => S.CalibrateMachine(It.IsAny<CancellationToken>()), Times.Once());
        }

        [Fact]
        public async Task SetChamberTemp_ShouldCallSetChamberTempMaintenanceService()
        {
            //Arrange 
            MaintenanceService obj;

            double temp = 100;
            mockMaintenanceService.Setup(S => S.SetChamberTemperature(temp));
            //Act 
            obj = GenerateObj();

            //Act 
            var result = await obj.SetChamberTemperature(new Hse240.API.gRPC.TemperatureRequest() { Temperature = temp}, null);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S => S.SetChamberTemperature(temp), Times.Once());
        }

        [Fact]
        public async Task SetBedTemp_ShouldCallSetBedTempMaintenanceService()
        {
            //Arrange 
            MaintenanceService obj;

            double temp = 100;
            mockMaintenanceService.Setup(S => S.SetBedTemperature(temp));
            //Act 
            obj = GenerateObj();

            //Act 
            var result = await obj.SetBedTemperature(new Hse240.API.gRPC.TemperatureRequest() { Temperature = temp }, null);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S => S.SetBedTemperature(temp), Times.Once());
        }

        [Fact]
        public async Task SetNozzleTemp_ShouldCallSetNozzleTempMaintenanceService()
        {
            //Arrange 
            MaintenanceService obj;

            double temp = 100;
            int id = 1;
            mockMaintenanceService.Setup(S => S.SetNozzleTemperature(temp, id));
            //Act 
            obj =   GenerateObj();

            //Act 
            var result = await obj.SetNozzleTemperature(new Hse240.API.gRPC.TemperatureRequest() { Temperature = temp , Id = id}, null);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S => S.SetNozzleTemperature(temp, id), Times.Once());
        }
    }
}
