using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.API.Services;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Hse240.Services;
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
    public class StartupServiceTest
    {
        private readonly Mock<ObserversList> _mockObserversList;

        public StartupServiceTest() {
            _mockObserversList = new Mock<ObserversList>();
        }

        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 
            StartupService obj;
            var mockProductBase = new Mock<IPrinterStartupService>();
            var mockObservableStatusUpdate = new Mock<IObservable<StatusUpdate>>();

            //Act 
            obj = new StartupService(mockProductBase.Object, _mockObserversList.Object);

            //Assert
            obj.Should().NotBeNull();

        }


        [Fact]
        public async Task Connect_ShouldCallConnectonIPrinterStartupService()
        {
            //Arrange 
            StartupService obj;
            var mockProductBase = new Mock<IPrinterStartupService>();
            var mockObservableStatusUpdate = new Mock<IObservable<StatusUpdate>>();
            mockProductBase.Setup(S => S.Connect());
            obj = new StartupService(mockProductBase.Object, _mockObserversList.Object);

            //Act 
            var result = await obj.Connect(null,null);

            //Assert
            result.Should().NotBeNull();
            mockProductBase.Verify(S=>S.Connect(), Times.Once());
        }

        [Fact]
        public async Task ContinueConnecting_ShouldCallContinueConnectingIPrinterStartupService()
        {
            //Arrange 
            StartupService obj;
            var mockProductBase = new Mock<IPrinterStartupService>();
            var mockObservableStatusUpdate = new Mock<IObservable<StatusUpdate>>();
            mockProductBase.Setup(S => S.ContinueConnecting());
            obj = new StartupService(mockProductBase.Object, _mockObserversList.Object);

            //Act 
            var result = await obj.ContinueConnecting(null, null);

            //Assert
            result.Should().NotBeNull();
            mockProductBase.Verify(S => S.ContinueConnecting(), Times.Once());
        }


        [Fact]
        public async Task EnableHV_ShouldCallEnableHVIPrinterStartupService()
        {
            //Arrange 
            StartupService obj;
            var mockProductBase = new Mock<IPrinterStartupService>();
            var mockObservableStatusUpdate = new Mock<IObservable<StatusUpdate>>();
            mockProductBase.Setup(S => S.EnableHV( It.IsAny<bool>()));
            obj = new StartupService(mockProductBase.Object, _mockObserversList.Object);

            //Act 
            var result = await obj.EnableHV(new Hse240.API.gRPC.AutomaticProcessDecisions() { GoToStandBy=false }, null);

            //Assert
            result.Should().NotBeNull();
            mockProductBase.Verify(S => S.EnableHV(It.IsAny<bool>()), Times.Once());
        }

        [Fact]
        public async Task EnableHV_ShouldCallEnableHVIPrinterStartupServiceWithFalseParameterOnNull()
        {
            //Arrange 
            StartupService obj;
            var mockProductBase = new Mock<IPrinterStartupService>();
            var mockObservableStatusUpdate = new Mock<IObservable<StatusUpdate>>();
            mockProductBase.Setup(S => S.EnableHV(false));
            obj = new StartupService(mockProductBase.Object, _mockObserversList.Object);

            //Act 
            var result = await obj.EnableHV(new Hse240.API.gRPC.AutomaticProcessDecisions() { }, null);

            //Assert
            result.Should().NotBeNull();
            mockProductBase.Verify(S => S.EnableHV(false), Times.Once());
        }

        [Fact]
        public async Task Commute_ShouldCallCommuteIPrinterStartupService()
        {
            //Arrange 
            StartupService obj;
            var mockProductBase = new Mock<IPrinterStartupService>();
            var mockObservableStatusUpdate = new Mock<IObservable<StatusUpdate>>();
            mockProductBase.Setup(S => S.Commute(It.IsAny<bool>()));
            obj = new StartupService(mockProductBase.Object, _mockObserversList.Object);

            //Act 
            var result = await obj.Commute(new Hse240.API.gRPC.AutomaticProcessDecisions() { GoToStandBy = false }, null);

            //Assert
            result.Should().NotBeNull();
            mockProductBase.Verify(S => S.Commute(It.IsAny<bool>()), Times.Once());
        }

        [Fact]
        public async Task Commute_ShouldCallCommuteIPrinterStartupServiceWithFalseParameterOnNull()
        {
            //Arrange 
            StartupService obj;
            var mockProductBase = new Mock<IPrinterStartupService>();
            var mockObservableStatusUpdate = new Mock<IObservable<StatusUpdate>>();
            mockProductBase.Setup(S => S.Commute(false));
            obj = new StartupService(mockProductBase.Object, _mockObserversList.Object);

            //Act 
            var result = await obj.Commute(new Hse240.API.gRPC.AutomaticProcessDecisions() { }, null);

            //Assert
            result.Should().NotBeNull();
            mockProductBase.Verify(S => S.Commute(false), Times.Once());
        }

        [Fact]
        public async Task Home_ShouldCallHomeIPrinterStartupService()
        {
            //Arrange 
            StartupService obj;
            var mockProductBase = new Mock<IPrinterStartupService>();
            var mockObservableStatusUpdate = new Mock<IObservable<StatusUpdate>>();
            mockProductBase.Setup(S => S.Home());
            obj = new StartupService(mockProductBase.Object, _mockObserversList.Object);

            //Act 
            var result = await obj.Home(null, null);

            //Assert
            result.Should().NotBeNull();
            mockProductBase.Verify(S => S.Home(), Times.Once());
        }
    }
}
