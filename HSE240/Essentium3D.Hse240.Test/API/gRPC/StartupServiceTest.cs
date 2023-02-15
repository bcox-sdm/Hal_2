using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.API.Services;
using Essentium3D.Hse240.Services;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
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
    public class StartupServiceTest
    {
        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 
            StartupService obj;
            var mockProductBase = new Mock<IPrinterStartupService>();
            var mockObservableStatus = new Mock<IObservable<Internal.Domain.Model.StatusUpdate>>();

            //Act 
            obj = new StartupService(mockProductBase.Object, mockObservableStatus.Object);

            //Assert
            obj.Should().NotBeNull();

        }


        [Fact]
        public async Task Connect_ShouldCallConnectonIPrinterStartupService()
        {
            //Arrange 
            StartupService obj;
            var mockProductBase = new Mock<IPrinterStartupService>();

            var mockObservableStatus = new Mock<IObservable<Internal.Domain.Model.StatusUpdate>>();
            mockProductBase.Setup(S => S.Connect());
            obj = new StartupService(mockProductBase.Object, mockObservableStatus.Object);


            //Act 
            var result = await obj.Connect(null,null);

            //Assert
            result.Should().NotBeNull();
            mockProductBase.Verify(S=>S.Connect(), Times.Once());
        }
    }
}
