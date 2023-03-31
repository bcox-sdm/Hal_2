using Bogus;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.Encapsulate;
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
using System.Linq;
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
    public partial class ViewModelTests_Initializing
    {
        private readonly Faker<PrinterMaterialSetupConfiguration> _printerMaterialSetupConfigurationFaker;
        private readonly Mock<StartupPrinterServiceClient> mockClient = new Mock<StartupPrinterServiceClient>();
        private readonly Mock<GeneralServiceClient> mockGeneralClient = new Mock<GeneralServiceClient>();
        private readonly Mock<MaintenanceServiceClient> mockMaintenanceServiceClient = new Mock<MaintenanceServiceClient>();
        private readonly Mock<IDialogHostEncapsulate> mockDialogCoordinator = new Mock<IDialogHostEncapsulate>();
        private readonly Mock<PrintServiceClient> mockPrintServiceClient = new Mock<PrintServiceClient>();
        private readonly Mock<MaterialManagmentServiceClient> mockMaterialManagmentServiceClient = new Mock<MaterialManagmentServiceClient>();
        private readonly ResourceDictionary _resourceDictionary;
        public ViewModelTests_Initializing() {
            _resourceDictionary = new ResourceDictionary();
            _printerMaterialSetupConfigurationFaker = new Faker<PrinterMaterialSetupConfiguration>();
        }

        [StaFact]

        public async Task GetStorePrinterMaterialSetupConfiguration_ShouldUpdatePrinterMaterialSetupConfiguration()
        {
            //Arrange 
            var expectedResult = _printerMaterialSetupConfigurationFaker.Generate();

            var fakeCall = TestCalls.AsyncUnaryCall<PrinterMaterialSetupConfiguration>(Task.FromResult(expectedResult), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            
            mockGeneralClient.Setup(m => m.GetStorePrinterMaterialSetupConfigurationAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            MainViewModel mainViewModel = new MainViewModel(mockMaintenanceServiceClient.Object, mockGeneralClient.Object, mockClient.Object, mockPrintServiceClient.Object, mockMaterialManagmentServiceClient.Object, mockDialogCoordinator.Object, _resourceDictionary, null);

            
            //Act 
            await mainViewModel.GetStorePrinterMaterialSetupConfiguration();

            //Assert
            mainViewModel.PrinterMaterialSetupConfiguration.Should().BeEquivalentTo(expectedResult);
        }

        [StaFact]
        public async Task ShowStorePrinterMaterialSetupConfiguration_ShouldDisplayDialog()
        {
            //Arrange 
            mockDialogCoordinator.Setup(m => m.Show(It.IsAny<UserControl>()));

            MainViewModel mainViewModel = new MainViewModel(mockMaintenanceServiceClient.Object, mockGeneralClient.Object, mockClient.Object, mockPrintServiceClient.Object, mockMaterialManagmentServiceClient.Object, mockDialogCoordinator.Object, _resourceDictionary, null);


            //Act 
            await mainViewModel.ShowStorePrinterMaterialSetupConfiguration();

            //Assert
            mockDialogCoordinator.Verify(S => S.Show(It.IsAny<UserControl>()), Times.Once());

        }


        [StaFact]
        public async Task FillCatalogs_ShouldpopulateCatalogs()
        {
            //Arrange 
            var expectedResultNozzle = new GetAllNozzlesResponse();
            var expectedResultMaterials = new MaterialsList();
            var expectedResulBedTypes = new BedTypeList();


            var fakeCall = TestCalls.AsyncUnaryCall<GetAllNozzlesResponse>(Task.FromResult(expectedResultNozzle), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            mockMaterialManagmentServiceClient.Setup(m => m.GetAllNozzlesAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCall);

            var fakeCallMaterials = TestCalls.AsyncUnaryCall<MaterialsList>(Task.FromResult(expectedResultMaterials), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            mockMaterialManagmentServiceClient.Setup(m => m.GetAllMaterialsAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallMaterials);

            var fakeCallBedTypes = TestCalls.AsyncUnaryCall<BedTypeList>(Task.FromResult(expectedResulBedTypes), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });
            mockMaterialManagmentServiceClient.Setup(m => m.GetAllBedTypesAsync(Moq.It.IsAny<Google.Protobuf.WellKnownTypes.Empty>(), null, null, CancellationToken.None)).Returns(fakeCallBedTypes);

            MainViewModel mainViewModel = new MainViewModel(mockMaintenanceServiceClient.Object, mockGeneralClient.Object, mockClient.Object, mockPrintServiceClient.Object, mockMaterialManagmentServiceClient.Object, mockDialogCoordinator.Object, _resourceDictionary, null);


            //Act 
            await mainViewModel.FillCatalogs();

            //Assert
            mainViewModel.AllNozzleList.Should().BeEquivalentTo(expectedResultNozzle.Nozzles.ToList());
            mainViewModel.AllMaterialsList.Should().BeEquivalentTo(expectedResultMaterials.Materials.ToList());
            mainViewModel.BedTypes.Should().BeEquivalentTo(expectedResulBedTypes.BedTypes.ToList());

        }

        private PrinterMaterialSetupConfiguration generatePrinterMaterialSetupConfiguration(int order) {
            PrinterMaterialSetupConfiguration result = new PrinterMaterialSetupConfiguration();
            
            var toolhead1 = new ToolHeadModel();
            toolhead1.Nozzle = "test Nozzle";
            CanisterModel canister1 = new CanisterModel();
            CanisterModel canister2 = new CanisterModel();
            toolhead1.Canisters.Add(canister1);
            toolhead1.Canisters.Add(canister2);

            var toolhead2 = new ToolHeadModel();
            CanisterModel canister3 = new CanisterModel();
            CanisterModel canister4 = new CanisterModel();
            toolhead1.Canisters.Add(canister3);
            toolhead1.Canisters.Add(canister4);

            result.ToolHeads.Add(toolhead1);
            result.ToolHeads.Add(toolhead2);


            if (order >= 1) {
                result.BedTypeID = "Bed ID";
            }

            if (order >= 2)
            {
                toolhead2.Nozzle = "test Nozzle";
            }

            if (order >= 3)
            {
                canister1.Material = "test material";
            }

            if (order >= 4)
            {
                result.Description = "justToMakeItDistinc";
            }

            return result;
        }


        [StaFact]
        public async Task SavePrinterMaterialSetupConfiguration_ShouldGenerateErrorForBed()
        {
            //Arrange 
          
            MainViewModel mainViewModel = new MainViewModel(mockMaintenanceServiceClient.Object, mockGeneralClient.Object, mockClient.Object, mockPrintServiceClient.Object, mockMaterialManagmentServiceClient.Object, mockDialogCoordinator.Object, _resourceDictionary, null);
            mainViewModel.PrinterMaterialSetupConfiguration=generatePrinterMaterialSetupConfiguration(0);

            //Act 
            await mainViewModel.SavePrinterMaterialSetupConfiguration(null);

            //Assert
            mainViewModel.PrinterMaterialSetupConfigurationErrorMessage.Should().Be("Please select the Bed Type");

        }

        [StaFact]
        public async Task SavePrinterMaterialSetupConfiguration_ShouldGenerateErrorForNozzle()
        {
            //Arrange 

            MainViewModel mainViewModel = new MainViewModel(mockMaintenanceServiceClient.Object, mockGeneralClient.Object, mockClient.Object, mockPrintServiceClient.Object, mockMaterialManagmentServiceClient.Object, mockDialogCoordinator.Object, _resourceDictionary, null);
            mainViewModel.PrinterMaterialSetupConfiguration = generatePrinterMaterialSetupConfiguration(1);

            //Act 
            await mainViewModel.SavePrinterMaterialSetupConfiguration(null);

            //Assert
            mainViewModel.PrinterMaterialSetupConfigurationErrorMessage.Should().Be("Please select All the Nozzle");

        }

        [StaFact]
        public async Task SavePrinterMaterialSetupConfiguration_ShouldGenerateErrorForMaterial()
        {
            //Arrange 

            MainViewModel mainViewModel = new MainViewModel(mockMaintenanceServiceClient.Object, mockGeneralClient.Object, mockClient.Object, mockPrintServiceClient.Object, mockMaterialManagmentServiceClient.Object, mockDialogCoordinator.Object, _resourceDictionary, null);
            mainViewModel.PrinterMaterialSetupConfiguration = generatePrinterMaterialSetupConfiguration(2);

            //Act 
            await mainViewModel.SavePrinterMaterialSetupConfiguration(null);

            //Assert
            mainViewModel.PrinterMaterialSetupConfigurationErrorMessage.Should().Be("Please select at least one material");

        }


        [StaFact]
        public async Task SavePrinterMaterialSetupConfiguration_ShouldCallAPI()
        {
            //Arrange 
            var expectedResult = generatePrinterMaterialSetupConfiguration(4);
            MainViewModel mainViewModel = new MainViewModel(mockMaintenanceServiceClient.Object, mockGeneralClient.Object, mockClient.Object, mockPrintServiceClient.Object, mockMaterialManagmentServiceClient.Object, mockDialogCoordinator.Object, _resourceDictionary, null);
            mainViewModel.PrinterMaterialSetupConfiguration = generatePrinterMaterialSetupConfiguration(3);


            var fakeCall = TestCalls.AsyncUnaryCall<PrinterMaterialSetupConfiguration>(Task.FromResult(expectedResult), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => new Metadata(), () => { });

            mockGeneralClient.Setup(m => m.StorePrinterMaterialSetupConfigurationAsync(It.IsAny<PrinterMaterialSetupConfiguration>(), null, null, CancellationToken.None)).Returns(fakeCall);


            //Act 
            await mainViewModel.SavePrinterMaterialSetupConfiguration(null);

            //Assert
            mockGeneralClient.Verify(S => S.StorePrinterMaterialSetupConfigurationAsync(It.IsAny<PrinterMaterialSetupConfiguration>(), null, null, CancellationToken.None), Times.Once());
            mainViewModel.PrinterMaterialSetupConfiguration.Should().NotBeNull();
            mainViewModel.PrinterMaterialSetupConfiguration.Should().BeEquivalentTo(expectedResult);
        }


    }
}
