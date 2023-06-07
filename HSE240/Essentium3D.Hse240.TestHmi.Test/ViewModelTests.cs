using AutoMapper;
using Bogus;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.Encapsulate;
using Essentium3D.Hse240.TestHMI.Profiles;
using Essentium3D.Hse240.TestHMI.ViewModels;
using Essentium3D.Internal.Domain.Enums;
using FluentAssertions;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Grpc.Core.Testing;
using MahApps.Metro.Controls.Dialogs;
using Model_gRPC_Event_Bridge;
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
using static Essentium3D.Hse240.API.gRPC.MaintenanceService;
using static Essentium3D.Hse240.API.gRPC.MaterialManagmentService;
using static Essentium3D.Hse240.API.gRPC.PrintService;
using static Essentium3D.Hse240.API.gRPC.StartupPrinterService;

namespace Essentium3D.Hse240.Test.TestHMI
{
    public partial class ViewModelTests
    {


        private readonly ResourceDictionary _resourceDictionary;
        private readonly Faker<ProductVersion> _productVersionFaker;
        private readonly UserControl _dialogPreviousSession;
        private readonly UserControl _dialogPreHeatRunningContent;
        private readonly UserControl _dialogSelectMaterial;
        private readonly UserControl _dialogSSelectSetupParameters;
        private readonly UserControl _dialogSSetupCheckListCalibrate;
        private readonly Mock<StartupPrinterServiceClient>  mockClient = new Mock<StartupPrinterServiceClient>();
        private readonly Mock<GeneralServiceClient>  mockGeneralClient = new Mock<GeneralServiceClient>();
        private readonly Mock<MaintenanceServiceClient>  mockMaintenanceServiceClient = new Mock<MaintenanceServiceClient>();
        private readonly Mock<IDialogHostEncapsulate>  mockDialogCoordinator = new Mock<IDialogHostEncapsulate>();
        private readonly Mock<PrintServiceClient> mockPrintServiceClient = new Mock<PrintServiceClient>();
        private readonly Mock<MaterialManagmentServiceClient> mockMaterialManagmentServiceClient = new Mock<MaterialManagmentServiceClient>();
        private readonly Mock<gRPCEventBridge> mockgRPCEventBridge = new Mock<gRPCEventBridge>();
        private readonly IMapper _mapper;
        public ViewModelTests()
        {
            _resourceDictionary = new ResourceDictionary();
            _dialogPreviousSession = new UserControl();
            _dialogPreHeatRunningContent = new UserControl();
            _dialogSelectMaterial= new UserControl();
            _dialogSSelectSetupParameters = new UserControl();
            _dialogSSetupCheckListCalibrate = new UserControl();
            _resourceDictionary.Add("Dialog_ContinueConnectingOrMaintenance", _dialogPreviousSession);
            _resourceDictionary.Add("Dialog_PreHeatRunning", _dialogPreHeatRunningContent);
            _resourceDictionary.Add("Dialog_SelectMaterial", _dialogSelectMaterial);
            _resourceDictionary.Add("Dialog_SelectSetupParameters", _dialogSSelectSetupParameters);
            _resourceDictionary.Add("Dialog_SetupCheckListCalibrate", _dialogSSetupCheckListCalibrate);

            _productVersionFaker = new Faker<ProductVersion>()
                                           .StrictMode(false)
                                           .RuleFor(o=>o.IOBoard , f=>f.Random.String2(9))
                                           .RuleFor(o => o.Controller, f => f.Random.String2(9))
                                           .RuleFor(o => o.EssentiumFunction, f => f.Random.String2(9))
                                           .RuleFor(o => o.FilamentFeed, f => f.Random.String2(9))
                                           .RuleFor(o => o.InterfaceBoard, f => f.Random.String2(9))
                                           .RuleFor(o => o.MaterialMaster, f => f.Random.String2(9))
                                           .RuleFor(o => o.UserPrograms, f => f.Random.String2(9));

            var configuration = new MapperConfiguration(cfg => {
                cfg.AddProfile<PrinterConfigurationProfile>();
            });
            _mapper = configuration.CreateMapper();

        }

        private MainViewModel createModel()
        {
            return new MainViewModel(mockMaintenanceServiceClient.Object, mockGeneralClient.Object, mockClient.Object, mockPrintServiceClient.Object, mockMaterialManagmentServiceClient.Object, mockDialogCoordinator.Object, _resourceDictionary, null, _mapper);
        }

        private void ConfigureGenericStream(Mock<StartupPrinterServiceClient> client) {
            var asyncStreamReader = new Mock<IAsyncStreamReader<StatusTransicion>>();


            var l = new List<StatusTransicion>
            {
                new StatusTransicion{ CurrentStatus = (int) MainState.INITIALIZING},
                new StatusTransicion{ CurrentStatus = (int) MainState.CONNECTING}
            };

            var enumerator = l.GetEnumerator();

            asyncStreamReader.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).ReturnsAsync(() => enumerator.MoveNext());
            asyncStreamReader.Setup(x => x.Current).Returns(() => enumerator.Current);

            var fakeCall = TestCalls.AsyncServerStreamingCall<StatusTransicion>(asyncStreamReader.Object, Task.FromResult(new Metadata()), () => Grpc.Core.Status.DefaultSuccess, () => new Metadata(), () => { });
            client.Setup(m => m.StateChange(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

        }


        private void ConfigureGenericStreamPreheat(Mock<PrintServiceClient> client)
        {
            var asyncStreamReader = new Mock<IAsyncStreamReader<PreHeatStatus>>();


            var l = new List<PreHeatStatus>
            {
                new PreHeatStatus{ RemaningTimeMinutes=15},
                new PreHeatStatus{ RemaningTimeMinutes=10}
            };

            var enumerator = l.GetEnumerator();

            asyncStreamReader.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).ReturnsAsync(() => enumerator.MoveNext());
            asyncStreamReader.Setup(x => x.Current).Returns(() => enumerator.Current);

            var fakeCall = TestCalls.AsyncServerStreamingCall<PreHeatStatus>(asyncStreamReader.Object, Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            client.Setup(m => m.PreHeat(Moq.It.IsAny<PreHeatConfiguration>(), Moq.It.IsAny<Metadata>(), Moq.It.IsAny <DateTime?>(), Moq.It.IsAny<CancellationToken>())).Returns(fakeCall);

        }

        private void ConfigureSecondGenericStreamPreheat(Mock<PrintServiceClient> client)
        {
            var asyncStreamReader = new Mock<IAsyncStreamReader<PreHeatStatus>>();


            var l = new List<PreHeatStatus>
            {
                new PreHeatStatus{ RemaningTimeMinutes=30},
                new PreHeatStatus{ RemaningTimeMinutes=20}
            };

            var enumerator = l.GetEnumerator();

            asyncStreamReader.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).ReturnsAsync(() => enumerator.MoveNext());
            asyncStreamReader.Setup(x => x.Current).Returns(() => enumerator.Current);

            var fakeCall = TestCalls.AsyncServerStreamingCall<PreHeatStatus>(asyncStreamReader.Object, Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            client.Setup(m => m.PreHeat(Moq.It.IsAny<PreHeatConfiguration>(), Moq.It.IsAny<Metadata>(), Moq.It.IsAny<DateTime?>(), Moq.It.IsAny<CancellationToken>())).Returns(fakeCall);

        }

        [StaFact]
        public void ShouldCreateMainViewModel()
        {
            //Arrange 
            var mockDialogCoordinatort = new Mock<IDialogHostEncapsulate>();

            //var mockRepository =  new Mock<IRepository<LastExecutedStatus>>();

            //Act 
            object obj1 = createModel();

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
        
            ConfigureGenericStream(mockClient);

            MainViewModel mainViewModel = createModel();
            //Act 
            await mainViewModel.ProcessStatus();

            //Assert
            mainViewModel.PrinterStateStr.Should().Be($"{MainState.CONNECTING}");
        }


        [StaFact]
        public async Task ShouldConnectCallMethodFine()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallIOBoardStatus = TestCalls.AsyncUnaryCall<IOBoardStatus>(Task.FromResult(new IOBoardStatus()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);
            mockGeneralClient.Setup(m => m.GetIOBoardStatusAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallIOBoardStatus);

            MainViewModel mainViewModel = createModel();
            //Act 
            await mainViewModel.ConnectAsync();

            //Assert
            mockClient.Verify(S => S.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
            mockGeneralClient.Verify(S => S.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
            mainViewModel.Versions.Should().Be(JsonSerializer.Serialize(productVersion, options: new JsonSerializerOptions() { WriteIndented = true}));
            
        }


        [StaFact]
        public async Task ShouldConnectCallDisplayDialogError()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Callback(()=> {
                Metadata data = new Metadata();
                data.Add("EssentiumCode", 99999.ToString());
                throw new RpcException(new Status(StatusCode.FailedPrecondition, string.Empty), data, string.Empty);
                
            });

            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);

            mockGeneralClient.Setup(m => m.GetIOBoardStatus(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(new IOBoardStatus() { SafetyChecks = SafetyStatus.Normal});
            MainViewModel mainViewModel = createModel();

            mockDialogCoordinator.Setup(m => m.Show(It.IsAny<DialogMessage>()));

            
            //Act 
            await mainViewModel.ConnectAsync();

            //Assert
            mockDialogCoordinator.Verify(S => S.Show(It.Is<DialogMessage>((S)=>S.Title=="Error" && S.Message== "Please contact Essentium Support" ) ), Times.Once()); 
            mockClient.Verify(S => S.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
            mockGeneralClient.Verify(S => S.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Never());
        }

        [StaFact]
        public async Task ShouldConnectCallDisplayDialogError70001()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Callback(() => {
                Metadata data = new Metadata();
                data.Add("EssentiumCode", 70001.ToString());
                throw new RpcException(new Status(StatusCode.FailedPrecondition, string.Empty), data, string.Empty);

            });
            mockGeneralClient.Setup(m => m.GetIOBoardStatus(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(new IOBoardStatus() { SafetyChecks = SafetyStatus.Normal });


            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);
            mockGeneralClient.Setup(m => m.GetIOBoardStatus(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(new IOBoardStatus());

            MainViewModel mainViewModel = createModel();


            mockDialogCoordinator.Setup(m => m.Show(It.IsAny<DialogMessage>()));




            //Act 
            await mainViewModel.ConnectAsync();

            //Assert
            mockDialogCoordinator.Verify(S => S.ShowError("Error", "You already connect to the printer for that reason you cant connect again" ), Times.Once());
            mockClient.Verify(S => S.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
            mockGeneralClient.Verify(S => S.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Never());
        }


        [StaFact]
        public async Task ShouldConnectCallDisplayDialogError70002()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Callback(() => {
                Metadata data = new Metadata();
                data.Add("EssentiumCode", 70002.ToString());
                throw new RpcException(new Status(StatusCode.FailedPrecondition, string.Empty), data, string.Empty);

            });
            mockGeneralClient.Setup(m => m.GetIOBoardStatus(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(new IOBoardStatus() { SafetyChecks = SafetyStatus.Normal });


            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);
            mockGeneralClient.Setup(m => m.GetIOBoardStatus(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(new IOBoardStatus());
            MainViewModel mainViewModel = createModel();

            mockDialogCoordinator.Setup(m => m.Show( It.IsAny<UserControl>()));

            //Act 
            await mainViewModel.ConnectAsync();

            //Assert
            mockDialogCoordinator.Verify(S => S.Show( It.IsAny<UserControl>()), Times.Once());
            mockClient.Verify(S => S.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
            mockGeneralClient.Verify(S => S.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Never());
        }


        [StaFact]
        public async Task ContinueConnecting_ShouldHideDialogAndCallTheAPI()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ContinueConnectingAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);

            MainViewModel mainViewModel = createModel();

            mockDialogCoordinator.Setup(m => m.Close(null));

            //Act 
             mainViewModel.ContinueConnectingCommand.Execute(null);

            //Assert
            mockDialogCoordinator.Verify(S => S.Close( null), Times.Once());
            mockClient.Verify(S => S.ContinueConnectingAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
            
        }

        [StaFact]
        public async Task GoToMaintenance_ShouldHideDialogAndCallTheAPI()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ContinueConnectingAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);

            mockMaintenanceServiceClient.Setup(m => m.EnterAsync(Moq.It.IsAny<EnterMode>(), null, null, CancellationToken.None)).Returns(fakeCall);

            MainViewModel mainViewModel = createModel();

            mockDialogCoordinator.Setup(m => m.Close( null));

            var mockNavigation = new Mock<Frame>();
            mainViewModel.navigationServiceEx = mockNavigation.Object;


            //Act 
            mainViewModel.GoToMaintenanceCommand.Execute(null);

            //Assert
            mockDialogCoordinator.Verify(S => S.Close( null), Times.Once());
            mockMaintenanceServiceClient.Verify(S => S.EnterAsync(Moq.It.Is<EnterMode>(s=>s.Mode== MaintenanceModesEnum.General), null, null, CancellationToken.None));
            mockMaintenanceServiceClient.Verify(S => S.EnterAsync(Moq.It.IsAny<EnterMode>(), null, null, CancellationToken.None), Times.Once());


        }

        
        [StaFact(Skip = "Deprecated now we dont display a dialog")]
        public async Task CancelPreheat_ShouldHideDialog()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            ConfigureGenericStream(mockClient);
            ConfigureGenericStreamPreheat(mockPrintServiceClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ContinueConnectingAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);

            mockMaintenanceServiceClient.Setup(m => m.EnterAsync(Moq.It.IsAny<EnterMode>(), null, null, CancellationToken.None)).Returns(fakeCall);

            MainViewModel mainViewModel = createModel();

            mockDialogCoordinator.Setup(m => m.Close(null));

            var mockNavigation = new Mock<Frame>();
            mainViewModel.SelectedsetupParameters = new Internal.Domain.Model.SetupParameters();
            mainViewModel.SelectedsetupParameters.Chamber.Add("PreHeatTemp", 15);
            mainViewModel.navigationServiceEx = mockNavigation.Object;
            await mainViewModel.StartPreheat(null);

            //Act 
            mainViewModel.CancelPreheat();

            //Assert
            mockDialogCoordinator.Verify(S => S.Close( null), Times.Exactly(1));

        }


        [StaFact]
        public async Task StartPreheat_ShouldShowDialogAndCallTheAPIWithLastValue()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            ConfigureGenericStream(mockClient);
            ConfigureGenericStreamPreheat(mockPrintServiceClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ContinueConnectingAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);

            mockMaintenanceServiceClient.Setup(m => m.EnterAsync(Moq.It.IsAny<EnterMode>(), null, null, CancellationToken.None)).Returns(fakeCall);

            MainViewModel mainViewModel = createModel();

            mockDialogCoordinator.Setup(m => m.Close( null));
            mockDialogCoordinator.Setup(m => m.Show( It.IsAny<UserControl>()));

            var mockNavigation = new Mock<Frame>();
            mainViewModel.navigationServiceEx = mockNavigation.Object;
            mainViewModel.SelectedsetupParameters = new Internal.Domain.Model.SetupParameters();
            mainViewModel.SelectedsetupParameters.Chamber.Add("PreHeatTemp", 15);

            //Act 
            await mainViewModel.StartPreheat(null);

            //Assert
            mockPrintServiceClient.Verify(S => S.PreHeat(Moq.It.IsAny<PreHeatConfiguration>(), null, null, Moq.It.IsAny<CancellationToken>()), Times.Once());
            mainViewModel.RemainingTime.Should().Be(10);
            mainViewModel.MessageQueue.QueuedMessages.Count.Should().Be(2);
        }


        [StaFact]
        public async Task StartPreheat_ShouldCancelPreviousPreHeat()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            ConfigureGenericStream(mockClient);
            ConfigureGenericStreamPreheat(mockPrintServiceClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ContinueConnectingAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);

            mockMaintenanceServiceClient.Setup(m => m.EnterAsync(Moq.It.IsAny<EnterMode>(), null, null, CancellationToken.None)).Returns(fakeCall);

            MainViewModel mainViewModel = createModel();

            mockDialogCoordinator.Setup(m => m.Close(null));
            mockDialogCoordinator.Setup(m => m.Show(It.IsAny<UserControl>()));

            var mockNavigation = new Mock<Frame>();
            mainViewModel.navigationServiceEx = mockNavigation.Object;
            mainViewModel.SelectedsetupParameters = new Internal.Domain.Model.SetupParameters();
            mainViewModel.SelectedsetupParameters.Chamber.Add("PreHeatTemp", 15);
            await mainViewModel.StartPreheat(null);

            ConfigureSecondGenericStreamPreheat(mockPrintServiceClient);

            mainViewModel.SelectedsetupParameters = new Internal.Domain.Model.SetupParameters();
            mainViewModel.SelectedsetupParameters.Chamber.Add("PreHeatTemp", 90);
            //Act 
            await mainViewModel.StartPreheat(null);

            //Assert
            mockPrintServiceClient.Verify(S => S.PreHeat(Moq.It.IsAny<PreHeatConfiguration>(), null, null, Moq.It.IsAny<CancellationToken>()), Times.Exactly(2));
            mainViewModel.RemainingTime.Should().Be(20);
            mainViewModel.MessageQueue.QueuedMessages.Count.Should().Be(4);
        }


        [StaFact]
        public async Task ContinueConnectingOnError_ShouldCallMethodFine()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallVersion = TestCalls.AsyncUnaryCall<ProductVersion>(Task.FromResult(productVersion), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            var fakeCallIOBoardStatus = TestCalls.AsyncUnaryCall<IOBoardStatus>(Task.FromResult(new IOBoardStatus()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            

            mockClient.Setup(m => m.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            mockGeneralClient.Setup(m => m.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallVersion);
            mockGeneralClient.Setup(m => m.GetIOBoardStatusAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallIOBoardStatus);

            MainViewModel mainViewModel = createModel();

            mainViewModel.PrinterState = MainState.DISCONNECTED;
            //Act 
            await mainViewModel.ContinueConnectingOnError();

            //Assert
            mockClient.Verify(S => S.ConnectAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
            mockGeneralClient.Verify(S => S.GetVersionAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
            mainViewModel.Versions.Should().Be(JsonSerializer.Serialize(productVersion, options: new JsonSerializerOptions() { WriteIndented = true}));

        }

        [StaFact]
        public async Task ContinueConnectingOnError_ShouldCallContinueConnectingAsync()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.ContinueConnectingAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            MainViewModel mainViewModel = createModel();

            mainViewModel.PrinterState = MainState.ENABLING;
            //Act 
            await mainViewModel.ContinueConnectingOnError();

            //Assert
            mockClient.Verify(S => S.ContinueConnectingAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
        }

        [StaFact]
        public async Task ContinueConnectingOnError_ShouldCallCommuteAsync()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.CommuteAsync(Moq.It.IsAny<API.gRPC.AutomaticProcessDecisions>(), null, null, CancellationToken.None)).Returns(fakeCall);

            MainViewModel mainViewModel = createModel();

            mainViewModel.PrinterState = MainState.COMMUTATING;
            //Act 
            await mainViewModel.ContinueConnectingOnError();

            //Assert
            mockClient.Verify(S => S.CommuteAsync(Moq.It.IsAny<API.gRPC.AutomaticProcessDecisions>(), null, null, CancellationToken.None), Times.Once());
        }

        [StaFact]
        public async Task ContinueConnectingOnError_ShouldCallHomeAsync()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();

            ConfigureGenericStream(mockClient);

            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockClient.Setup(m => m.HomeAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            MainViewModel mainViewModel = createModel();

            mainViewModel.PrinterState = MainState.HOMING;
            //Act 
            await mainViewModel.ContinueConnectingOnError();

            //Assert
            mockClient.Verify(S => S.HomeAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
        }



        [StaTheory(Skip = "Now we Can run the calibration without preheat")]
        [InlineData(true, false,true)]
        [InlineData(false, true, true)]
        [InlineData(false, false,false)]
        [InlineData(false, false, true)]
        [InlineData(true, true, false)]
        public async Task OnStartCalibration_ShouldGenerateErrrorAsync(bool isBedSetupCalibration,bool isNozzleSetupCalibration, bool isMaterialSetupCalibration)
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();
            
            MainViewModel mainViewModel = createModel();
            mockDialogCoordinator.Setup(m => m.ShowWarning(It.IsAny<string>(), It.IsAny<string>()));
            mainViewModel.isBedSetupCalibration = isBedSetupCalibration;
            mainViewModel.isNozzleSetupCalibration = isNozzleSetupCalibration;
            mainViewModel.isMaterialSetupCalibration= isMaterialSetupCalibration;
            //Act 
            await mainViewModel.OnStartCalibration(null);

            //Assert
            mockDialogCoordinator.Verify(S => S.ShowWarning("End Setup", It.IsAny<string>()), Times.Once());
        }

        [StaFact]

        public async Task OnStartCalibration_ShouldCalltheMethodStartCalibration()
        {
            //Arrange 
            ProductVersion productVersion = _productVersionFaker.Generate();
            
            var fakeCall = TestCalls.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty>(Task.FromResult(new Google.Protobuf.WellKnownTypes.Empty()), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            mockMaintenanceServiceClient.Setup(m => m.StartCalibrationAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            MainViewModel mainViewModel = createModel();

            mainViewModel.isBedSetupCalibration = true;
            mainViewModel.isNozzleSetupCalibration = true;
            mainViewModel.isMaterialSetupCalibration = true;
            //Act 
            await mainViewModel.OnStartCalibration(null);

            //Assert
            mockMaintenanceServiceClient.Verify(S => S.StartCalibrationAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None), Times.Once());
        }

    }
}
