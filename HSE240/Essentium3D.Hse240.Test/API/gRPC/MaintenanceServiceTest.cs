using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.API.Services;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using FluentAssertions;
using Google.Protobuf.WellKnownTypes;
using Moq;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Test.API.gRPC
{
    public class MaintenanceServiceTest
    {
        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 
            MaintenanceService obj;
            var mockMaintenanceService = new Mock<IMaintenanceService>();

            //Act 
            obj = new MaintenanceService(mockMaintenanceService.Object) ;

            //Assert
            obj.Should().NotBeNull();

        }


        [Fact]
        public async Task Enter_ShouldCallOnEnterMaintenanceService()
        {
            //Arrange 
            //Arrange 
            MaintenanceService obj;
            var mockMaintenanceService = new Mock<IMaintenanceService>();

            mockMaintenanceService.Setup(S => S.Enter(MaintenanceModes.General));
            //Act 
            obj = new MaintenanceService(mockMaintenanceService.Object);

            //Act 
            var mode = new Hse240.API.gRPC.EnterMode() { Mode = Hse240.API.gRPC.MaintenanceModesEnum.General };
            var result = await obj.Enter(mode,null);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S=>S.Enter(MaintenanceModes.General), Times.Once());
        }



        [Fact]
        public async Task Exit_ShouldCallOnExitMaintenanceService()
        {
            //Arrange 
            //Arrange 
            MaintenanceService obj;
            var mockMaintenanceService = new Mock<IMaintenanceService>();

            mockMaintenanceService.Setup(S => S.Exit());
            //Act 
            obj = new MaintenanceService(mockMaintenanceService.Object);

            //Act 
            var result = await obj.Exit(null, null);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S => S.Exit(), Times.Once());
        }


        [Fact]
        public async Task Cancel_ShouldCallOnCancelMaintenanceService()
        {
            //Arrange 
            //Arrange 
            MaintenanceService obj;
            var mockMaintenanceService = new Mock<IMaintenanceService>();

            mockMaintenanceService.Setup(S => S.Cancel());
            //Act 
            obj = new MaintenanceService(mockMaintenanceService.Object);

            //Act 
            var result = await obj.Cancel(null, null);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S => S.Cancel(), Times.Once());
        }



        [Fact]
        public async Task OpenDoor_ShouldCallOnOpenDoorMaintenanceService()
        {
            //Arrange 
            //Arrange 
            MaintenanceService obj;
            var mockMaintenanceService = new Mock<IMaintenanceService>();

            mockMaintenanceService.Setup(S => S.OpenDoor());
            //Act 
            obj = new MaintenanceService(mockMaintenanceService.Object);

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
            var mockMaintenanceService = new Mock<IMaintenanceService>();

            mockMaintenanceService.Setup(S => S.CloseDoor());
            //Act 
            obj = new MaintenanceService(mockMaintenanceService.Object);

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
            var mockMaintenanceService = new Mock<IMaintenanceService>();

            mockMaintenanceService.Setup(S => S.SelectFile(""));
            //Act 
            obj = new MaintenanceService(mockMaintenanceService.Object);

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
            var mockMaintenanceService = new Mock<IMaintenanceService>();

            mockMaintenanceService.Setup(S => S.ExtractMetaData(""));
            //Act 
            obj = new MaintenanceService(mockMaintenanceService.Object);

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
            var mockMaintenanceService = new Mock<IMaintenanceService>();

            mockMaintenanceService.Setup(S => S.CalibrateMachine());
            //Act 
            obj = new MaintenanceService(mockMaintenanceService.Object);

            //Act 
            var result = await obj.StartCalibration(null, null);

            //Assert
            result.Should().NotBeNull();
            mockMaintenanceService.Verify(S => S.CalibrateMachine(), Times.Once());
        }

    }
}
