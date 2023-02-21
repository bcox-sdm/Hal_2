using Bogus;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.ViewModels;
using FluentAssertions;
using Grpc.Core;
using Grpc.Core.Testing;
using MahApps.Metro.Controls.Dialogs;
using Moq;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Xunit;
using static Essentium3D.Hse240.API.gRPC.GeneralService;
using static Essentium3D.Hse240.API.gRPC.StartupPrinterService;

namespace Essentium3D.Hse240.Test.TestHMI
{
    public class ViewModelTests
    {


        private readonly ResourceDictionary _resourceDictionary;
        private readonly Faker<ProductVersion> _productVersionFaker;
        private readonly UserControl _dialogPreviousSession; 
        public ViewModelTests()
        {
            _resourceDictionary = new ResourceDictionary();
            _dialogPreviousSession = new UserControl();
            _resourceDictionary.Add("Dialog_ContinueConnectingOrMaintenance", _dialogPreviousSession);

            _productVersionFaker= new Faker<ProductVersion>()
                                           .StrictMode(false)
                                           .RuleFor(o=>o.IOBoard , f=>f.Random.String2(9))
                                           .RuleFor(o => o.Controller, f => f.Random.String2(9))
                                           .RuleFor(o => o.EssentiumFunction, f => f.Random.String2(9))
                                           .RuleFor(o => o.FilamentFeed, f => f.Random.String2(9))
                                           .RuleFor(o => o.InterfaceBoard, f => f.Random.String2(9))
                                           .RuleFor(o => o.MaterialMaster, f => f.Random.String2(9))
                                           .RuleFor(o => o.UserPrograms, f => f.Random.String2(9));

        }


        private void ConfigureGenericStream(Mock<StartupPrinterServiceClient> client) {
            var asyncStreamReader = new Mock<IAsyncStreamReader<StatusTransicion>>();


            var l = new List<StatusTransicion>
            {
                new StatusTransicion{ CurrentStatus=1},
                new StatusTransicion{ CurrentStatus=3}
            };

            var enumerator = l.GetEnumerator();

            asyncStreamReader.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).ReturnsAsync(() => enumerator.MoveNext());
            asyncStreamReader.Setup(x => x.Current).Returns(() => enumerator.Current);

            var fakeCall = TestCalls.AsyncServerStreamingCall<StatusTransicion>(asyncStreamReader.Object, Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            client.Setup(m => m.StateChange(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

        }

        [StaFact]
        public void ShouldCreateMainViewModel()
        {
            //Arrange 
            var mockDialogCoordinatort = new Mock<IDialogCoordinator>();

            //var mockRepository =  new Mock<IRepository<LastExecutedStatus>>();

            //Act 
            object obj1 = new MainViewModel(mockDialogCoordinatort.Object, _resourceDictionary);

            //Assert
            obj1.Should().NotBeNull();

        }

        [StaFact]
        public void ShouldCreateMenuItem()
        {
            //Arrange 

            //var mockRepository =  new Mock<IRepository<LastExecutedStatus>>();

            //Act 
            object obj1 = new System.Windows.Controls.MenuItem();

            //Assert
            obj1.Should().NotBeNull();

        }



        [StaFact]
        public async Task ShouldConnectToStateStreamAsync()
        {
            //Arrange 
            var mockClient = new Mock<StartupPrinterServiceClient>();
            var mockGeneralClient = new Mock<GeneralServiceClient>();
            var mockDialogCoordinatort = new Mock<IDialogCoordinator>();

            ConfigureGenericStream(mockClient);

              MainViewModel mainViewModel = new MainViewModel(mockGeneralClient.Object,mockClient.Object,mockDialogCoordinatort.Object, _resourceDictionary);
            //Act 
            await mainViewModel.ProcessStatus();

            //Assert
            mainViewModel.Status.Should().Be("Connecting ...");
        }


        [StaFact]
        public async Task ShouldConnectCallMethodFine()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            var mockClient = new Mock<StartupPrinterServiceClient>();
            var mockGeneralClient = new Mock<GeneralServiceClient>();
            var mockDialogCoordinatort = new Mock<IDialogCoordinator>();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);

            MainViewModel mainViewModel = new MainViewModel(mockGeneralClient.Object,mockClient.Object, mockDialogCoordinatort.Object, _resourceDictionary);
            //Act 
            await mainViewModel.ConncetAsync();

            //Assert
            mockClient.Verify(S => S.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
            mockGeneralClient.Verify(S => S.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
            mainViewModel.Versions.Should().Be(JsonSerializer.Serialize(productVersion));
            
        }


        [StaFact]
        public async Task ShouldConnectCallDisplayDialogError()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            var mockClient = new Mock<StartupPrinterServiceClient>();
            var mockGeneralClient = new Mock<GeneralServiceClient>();
            var mockDialogCoordinatort = new Mock<IDialogCoordinator>();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Callback(()=> {
                Metadata data = new Metadata();
                data.Add("EssentiumCode", 99999.ToString());
                throw new RpcException(new Status(StatusCode.FailedPrecondition, string.Empty), data, string.Empty);
                
            });

            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);

            MainViewModel mainViewModel = new MainViewModel(mockGeneralClient.Object, mockClient.Object, mockDialogCoordinatort.Object, _resourceDictionary);


            mockDialogCoordinatort.Setup(m => m.ShowMessageAsync(mainViewModel, "Error", "Please contact Essentium Support",MessageDialogStyle.Affirmative,null));



            
            //Act 
            await mainViewModel.ConncetAsync();

            //Assert
            mockDialogCoordinatort.Verify(S => S.ShowMessageAsync(mainViewModel, "Error", "Please contact Essentium Support", MessageDialogStyle.Affirmative, null), Times.Once());
            mockClient.Verify(S => S.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
            mockGeneralClient.Verify(S => S.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Never());
        }

        [StaFact]
        public async Task ShouldConnectCallDisplayDialogError70001()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            var mockClient = new Mock<StartupPrinterServiceClient>();
            var mockGeneralClient = new Mock<GeneralServiceClient>();
            var mockDialogCoordinatort = new Mock<IDialogCoordinator>();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Callback(() => {
                Metadata data = new Metadata();
                data.Add("EssentiumCode", 70001.ToString());
                throw new RpcException(new Status(StatusCode.FailedPrecondition, string.Empty), data, string.Empty);

            });

            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);

            MainViewModel mainViewModel = new MainViewModel(mockGeneralClient.Object, mockClient.Object, mockDialogCoordinatort.Object, _resourceDictionary);


            mockDialogCoordinatort.Setup(m => m.ShowMessageAsync(mainViewModel, "Error", "You already connect to the printer for that reason you cant connect again", MessageDialogStyle.Affirmative, null));




            //Act 
            await mainViewModel.ConncetAsync();

            //Assert
            mockDialogCoordinatort.Verify(S => S.ShowMessageAsync(mainViewModel, "Error", "You already connect to the printer for that reason you cant connect again", MessageDialogStyle.Affirmative, null), Times.Once());
            mockClient.Verify(S => S.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
            mockGeneralClient.Verify(S => S.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Never());
        }


        [StaFact]
        public async Task ShouldConnectCallDisplayDialogError70002()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            var mockClient = new Mock<StartupPrinterServiceClient>();
            var mockGeneralClient = new Mock<GeneralServiceClient>();
            var mockDialogCoordinatort = new Mock<IDialogCoordinator>();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Callback(() => {
                Metadata data = new Metadata();
                data.Add("EssentiumCode", 70002.ToString());
                throw new RpcException(new Status(StatusCode.FailedPrecondition, string.Empty), data, string.Empty);

            });

            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);

            MainViewModel mainViewModel = new MainViewModel(mockGeneralClient.Object, mockClient.Object, mockDialogCoordinatort.Object, _resourceDictionary);

            mockDialogCoordinatort.Setup(m => m.ShowMetroDialogAsync(mainViewModel, It.IsAny<BaseMetroDialog>(),null));

            //Act 
            await mainViewModel.ConncetAsync();

            //Assert
            mockDialogCoordinatort.Verify(S => S.ShowMetroDialogAsync(mainViewModel, It.IsAny<BaseMetroDialog>(), null), Times.Once());
            mockClient.Verify(S => S.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
            mockGeneralClient.Verify(S => S.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Never());
        }


        [StaFact]
        public async Task ContinueConnecting_ShouldHideDialogAndCallTheAPI()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            var mockClient = new Mock<StartupPrinterServiceClient>();
            var mockGeneralClient = new Mock<GeneralServiceClient>();
            var mockDialogCoordinatort = new Mock<IDialogCoordinator>();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ContinueConnectingAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);

            MainViewModel mainViewModel = new MainViewModel(mockGeneralClient.Object, mockClient.Object, mockDialogCoordinatort.Object, _resourceDictionary);

            mockDialogCoordinatort.Setup(m => m.HideMetroDialogAsync(mainViewModel, It.IsAny<BaseMetroDialog>(), null));

            //Act 
             mainViewModel.ContinueConnectingCommand.Execute(null);

            //Assert
            mockDialogCoordinatort.Verify(S => S.HideMetroDialogAsync(mainViewModel, It.IsAny<BaseMetroDialog>(), null), Times.Once());
            mockClient.Verify(S => S.ContinueConnectingAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
            
        }

        [StaFact]
        public async Task GoToMaintenance_ShouldHideDialogAndCallTheAPI()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            var mockClient = new Mock<StartupPrinterServiceClient>();
            var mockGeneralClient = new Mock<GeneralServiceClient>();
            var mockDialogCoordinatort = new Mock<IDialogCoordinator>();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ContinueConnectingAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);

            MainViewModel mainViewModel = new MainViewModel(mockGeneralClient.Object, mockClient.Object, mockDialogCoordinatort.Object, _resourceDictionary);

            mockDialogCoordinatort.Setup(m => m.HideMetroDialogAsync(mainViewModel, It.IsAny<BaseMetroDialog>(), null));

            //Act 
            mainViewModel.GoToMaintenanceCommand.Execute(null);

            //Assert
            mockDialogCoordinatort.Verify(S => S.HideMetroDialogAsync(mainViewModel, It.IsAny<BaseMetroDialog>(), null), Times.Once());
            //mockClient.Verify(S => S.ContinueConnectingAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());

        }

    }
}
