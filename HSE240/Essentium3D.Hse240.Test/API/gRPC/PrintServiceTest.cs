using AutoMapper;
using Bogus;
using Essentium3D.Hse240.API.Services;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model;
using FluentAssertions;
using Grpc.Core;
using Grpc.Core.Testing;
using Moq;
using Realms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Test.API.gRPC
{
    public class PrintServiceTest
    {
        private readonly Mock<IPrintService> _MockprintService;
        private readonly Mock<ObserversList> _mockObserversList;


        public PrintServiceTest()
        {
            _MockprintService = new Mock<IPrintService>();
            _mockObserversList = new Mock<ObserversList>();
        }

        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 
            PrintService obj;
            var mockHse240 = new Mock<IHse240>();

            //Act 
            obj = new PrintService(_MockprintService.Object, _mockObserversList.Object);

            //Assert
            obj.Should().NotBeNull();

        }

        [Fact]
        public async Task PreHeat_ShouldCallPrintServicePreHeatMethod()
        {
            //Arrange 
            PrintService obj;
            var mockHse240 = new Mock<IHse240>();
            _MockprintService.Setup(S => S.PreHeat(It.IsAny<double>(), It.IsAny<CancellationToken>()));

            Mock<IObservable<Essentium3D.Internal.Domain.Model.PreHeatStatus>> mockObservable = new Mock<IObservable<Internal.Domain.Model.PreHeatStatus>>();

            Mock<IDisposable> mockDisposed = new Mock<IDisposable>();

            mockObservable.Setup(S => S.Subscribe(It.IsAny<IObserver<Essentium3D.Internal.Domain.Model.PreHeatStatus>>())).Returns(mockDisposed.Object);

            _mockObserversList.Setup(S => S.GetObservable<Essentium3D.Internal.Domain.Model.PreHeatStatus>()).Returns(mockObservable.Object);


            obj = new PrintService(_MockprintService.Object, _mockObserversList.Object);

            CancellationTokenSource source = new CancellationTokenSource();
            CancellationToken token = source.Token;
            source.Cancel();
            var context = TestServerCallContext.Create(
                                                                                                                                       method: nameof(PrintService.PreHeat)
                                                                                                                                       , host: "localhost"
                                                                                                                                       , deadline: DateTime.Now.AddMinutes(30)
                                                                                                                                       , requestHeaders: new Metadata()
                                                                                                                                       , cancellationToken: token
                                                                                                                                       , peer: "10.0.0.25:5001"
                                                                                                                                       , authContext: null
                                                                                                                                       , contextPropagationToken: null
                                                                                                                                       , writeHeadersFunc: (metadata) => Task.CompletedTask
                                                                                                                                       , writeOptionsGetter: () => new WriteOptions()
                                                                                                                                       , writeOptionsSetter: (writeOptions) => { });
            //Act 
            await obj.PreHeat(new Hse240.API.gRPC.PreHeatConfiguration() { TargetTemperature = 30 },null, context);

            //Assert
            _MockprintService.Verify(S => S.PreHeat(It.IsAny<double>(), It.IsAny<CancellationToken>()));

        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task IsBedOk_ShouldCallPrintServiceIsBedOkMethod(bool value)
        {
            //Arrange 
            PrintService obj;
            var mockHse240 = new Mock<IHse240>();
            _MockprintService.Setup(S => S.IsBedOk(It.IsAny<bool>()));
            obj = new PrintService(_MockprintService.Object, _mockObserversList.Object);
           
            //Act 
            await obj.IsBedOk(new Hse240.API.gRPC.TurnOnOFFFlag(){ IsOn= value },null);

            //Assert
            _MockprintService.Verify(S => S.IsBedOk(value), Times.Once());

        }

        [Fact]
        public async Task IsBedOk_ShouldCallPrintServiceIsBedOkMethodWithFalseValueWhenNull()
        {
            //Arrange 
            PrintService obj;
            var mockHse240 = new Mock<IHse240>();
            _MockprintService.Setup(S => S.PreHeat(It.IsAny<double>(), It.IsAny<CancellationToken>()));
            obj = new PrintService(_MockprintService.Object, _mockObserversList.Object);

            //Act 
            await obj.IsBedOk(new Hse240.API.gRPC.TurnOnOFFFlag() { IsOn = null }, null);

            //Assert
            _MockprintService.Verify(S => S.IsBedOk(false), Times.Once());

        }


        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task IsMaterialOk_ShouldCallPrintServiceIsMaterialOkMethod(bool value)
        {
            //Arrange 
            PrintService obj;
            var mockHse240 = new Mock<IHse240>();
            _MockprintService.Setup(S => S.IsMaterialOk(It.IsAny<bool>()));
            obj = new PrintService(_MockprintService.Object, _mockObserversList.Object);

            //Act 
            await obj.IsMaterialOk(new Hse240.API.gRPC.TurnOnOFFFlag() { IsOn = value }, null);

            //Assert
            _MockprintService.Verify(S => S.IsMaterialOk(value), Times.Once());

        }

        [Fact]
        public async Task IsMaterialOk_ShouldCallPrintServiceIsMaterialOkWithFalseValueWhenNull()
        {
            //Arrange 
            PrintService obj;
            var mockHse240 = new Mock<IHse240>();
            _MockprintService.Setup(S => S.IsMaterialOk(It.IsAny<bool>()));
            obj = new PrintService(_MockprintService.Object, _mockObserversList.Object);

            //Act 
            await obj.IsMaterialOk(new Hse240.API.gRPC.TurnOnOFFFlag() { IsOn = null }, null);

            //Assert
            _MockprintService.Verify(S => S.IsMaterialOk(false), Times.Once());

        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task IsNozzlesOk_ShouldCallPrintServiceIsNozzlesOkMethod(bool value)
        {
            //Arrange 
            PrintService obj;
            var mockHse240 = new Mock<IHse240>();
            _MockprintService.Setup(S => S.IsNozzlesOk(It.IsAny<bool>()));
            obj = new PrintService(_MockprintService.Object, _mockObserversList.Object);

            //Act 
            await obj.IsNozzlesOk(new Hse240.API.gRPC.TurnOnOFFFlag() { IsOn = value }, null);

            //Assert
            _MockprintService.Verify(S => S.IsNozzlesOk(value), Times.Once());

        }

        [Fact]
        public async Task IsNozzlesOk_ShouldCallPrintServiceIsNozzlesOkWithFalseValueWhenNull()
        {
            //Arrange 
            PrintService obj;
            var mockHse240 = new Mock<IHse240>();
            _MockprintService.Setup(S => S.IsNozzlesOk(It.IsAny<bool>()));
            obj = new PrintService(_MockprintService.Object, _mockObserversList.Object);

            //Act 
            await obj.IsNozzlesOk(new Hse240.API.gRPC.TurnOnOFFFlag() { IsOn = null }, null);

            //Assert
            _MockprintService.Verify(S => S.IsNozzlesOk(false), Times.Once());

        }

        [Fact]
        public async Task StartPrinting_ShouldCallPrintServiceStartPrintingMethod()
        {
            //Arrange 
            PrintService obj;
            var mockHse240 = new Mock<IHse240>();
            _MockprintService.Setup(S => S.StartPrinting(It.IsAny<string>()));

            Mock<IObservable<Essentium3D.Internal.Domain.Model.PrintStatus>> mockObservable = new Mock<IObservable<Internal.Domain.Model.PrintStatus>>();

            Mock<IDisposable> mockDisposed = new Mock<IDisposable>();

            mockObservable.Setup(S => S.Subscribe(It.IsAny<IObserver<Essentium3D.Internal.Domain.Model.PrintStatus>>())).Returns(mockDisposed.Object);

            _mockObserversList.Setup(S => S.GetObservable<Essentium3D.Internal.Domain.Model.PrintStatus>()).Returns(mockObservable.Object);

            obj = new PrintService(_MockprintService.Object, _mockObserversList.Object);

            CancellationTokenSource source = new CancellationTokenSource();
            CancellationToken token = source.Token;
            source.Cancel();
            var context = TestServerCallContext.Create(
                                                                                                                                       method: nameof(PrintService.PreHeat)
                                                                                                                                       , host: "localhost"
                                                                                                                                       , deadline: DateTime.Now.AddMinutes(30)
                                                                                                                                       , requestHeaders: new Metadata()
                                                                                                                                       , cancellationToken: token
                                                                                                                                       , peer: "10.0.0.25:5001"
                                                                                                                                       , authContext: null
                                                                                                                                       , contextPropagationToken: null
                                                                                                                                       , writeHeadersFunc: (metadata) => Task.CompletedTask
                                                                                                                                       , writeOptionsGetter: () => new WriteOptions()
                                                                                                                                       , writeOptionsSetter: (writeOptions) => { });
            var requestFaker = new Faker<Hse240.API.gRPC.StartPrintingMessage>()
                                       .RuleFor(f => f.File, r => r.Random.String2(15));
            var request = requestFaker.Generate();
            //Act 
            await obj.StartPrinting(request, null, context);

            //Assert
            _MockprintService.Verify(S => S.StartPrinting(request.File));

        }

        [Fact]
        public async Task StartPrinting_ShouldSubscribe()
        {
            //Arrange 
            PrintService obj;
            var mockHse240 = new Mock<IHse240>();
            _MockprintService.Setup(S => S.StartPrinting(It.IsAny<string>()));
            Mock<IObservable<Essentium3D.Internal.Domain.Model.PrintStatus>> mockObservable = new Mock<IObservable<Internal.Domain.Model.PrintStatus>>();

            Mock<IDisposable> mockDisposed = new Mock<IDisposable>();

            mockObservable.Setup(S => S.Subscribe(It.IsAny<IObserver<Essentium3D.Internal.Domain.Model.PrintStatus>>())).Returns(mockDisposed.Object);

            _mockObserversList.Setup(S => S.GetObservable<Essentium3D.Internal.Domain.Model.PrintStatus>()).Returns(mockObservable.Object);
            obj = new PrintService(_MockprintService.Object, _mockObserversList.Object);

            CancellationTokenSource source = new CancellationTokenSource();
            CancellationToken token = source.Token;
            source.Cancel();
            var context = TestServerCallContext.Create(
                                                                                                                                       method: nameof(PrintService.StartPrinting)
                                                                                                                                       , host: "localhost"
                                                                                                                                       , deadline: DateTime.Now.AddMinutes(30)
                                                                                                                                       , requestHeaders: new Metadata()
                                                                                                                                       , cancellationToken: token
                                                                                                                                       , peer: "10.0.0.25:5001"
                                                                                                                                       , authContext: null
                                                                                                                                       , contextPropagationToken: null
                                                                                                                                       , writeHeadersFunc: (metadata) => Task.CompletedTask
                                                                                                                                       , writeOptionsGetter: () => new WriteOptions()
                                                                                                                                       , writeOptionsSetter: (writeOptions) => { });
            var requestFaker = new Faker<Hse240.API.gRPC.StartPrintingMessage>()
                                        .RuleFor(f => f.File, r => r.Random.String2(15));
            var request = requestFaker.Generate();
            //Act 
            await obj.StartPrinting(request, null, context);

            //Assert
            mockObservable.Verify(s=>s.Subscribe(It.IsAny<IObserver<Essentium3D.Internal.Domain.Model.PrintStatus>>()), Times.Once());

        }

    }
}
